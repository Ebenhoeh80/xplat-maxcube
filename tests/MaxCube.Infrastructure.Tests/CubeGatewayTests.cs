using System.Text;
using FluentAssertions;
using MaxCube.Application.Abstractions;
using MaxCube.Application.Models;
using MaxCube.Domain.Aggregates;
using MaxCube.Domain.Enums;
using MaxCube.Domain.ValueObjects;
using MaxCube.Infrastructure.Connectivity;
using MaxCube.Protocol;
using MaxCube.Protocol.Exceptions;
using Xunit;

namespace MaxCube.Infrastructure.Tests;

/// <summary>
/// Sonnet, Runde 3 N1: M-B und M-G waren im Code behoben, aber nicht getestet.
/// Der Transport wird über die Factory ersetzt; es gibt echten TCP- und Cube-Zugriff nicht.
/// </summary>
public class CubeGatewayTests
{
    [Fact]
    public async Task A_non_transport_command_failure_faults_the_session()
    {
        // EOF vor der Antwort ist eine CubeCommunicationFailedException, keine CubeTransportException.
        // Parse-Fehler faulten bewusst nicht; der Worker-EOF dagegen schon.
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:");
        await using var gateway = new CubeGateway(transportFactory: (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        gateway.State.Should().Be(CubeConnectionState.Connected);

        var act = () => gateway.SetRoomTemperatureAsync(
            1, new RadioAddress(0x1D2A3C), new Temperature(21.0));

        await act.Should().ThrowAsync<CubeCommunicationFailedException>();
        gateway.State.Should().Be(CubeConnectionState.Faulted);
        transport.SentLines.Should().Contain(line => line.StartsWith("s:", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Disposal_sends_q_and_is_idempotent()
    {
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:");
        var gateway = new CubeGateway(transportFactory: (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        await gateway.DisposeAsync();
        await gateway.DisposeAsync();

        transport.SentLines.Should().ContainSingle().Which.Should().Be("q:");
        gateway.State.Should().Be(CubeConnectionState.Disconnected);
    }

    [Fact]
    public async Task Disposal_waits_for_the_cube_eof_after_q()
    {
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:");
        var gateway = new CubeGateway(transportFactory: (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        var readsBeforeDispose = transport.ReadCount;

        await gateway.DisposeAsync();

        // Der Hersteller wartet nach q: auf EOF, bevor er die Session freigibt.
        transport.ReadCount.Should().Be(readsBeforeDispose + 1);
        transport.SentLines.Should().ContainSingle().Which.Should().Be("q:");
    }

    [Fact]
    public async Task Disposal_drains_the_final_cube_line_before_eof()
    {
        // Der echte Cube antwortet auf q: mit einer M:-Zeile und erst danach mit EOF.
        // Wird nur die M-Zeile gelesen, schließt die App zu früh und die einzige
        // TCP-Session bleibt am Cube hängen (26.11.2026).
        var transport = new ScriptedTransport(
            "H:JEQTEST001,1d2a3c,0113", "L:", "M:00,01,VgIGAQlFc3N6aW1tZXI.");
        var gateway = new CubeGateway(transportFactory: (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        var readsBeforeDispose = transport.ReadCount;

        await gateway.DisposeAsync();

        transport.ReadCount.Should().Be(readsBeforeDispose + 2);
        transport.SentLines.Should().ContainSingle().Which.Should().Be("q:");
        gateway.State.Should().Be(CubeConnectionState.Disconnected);
    }

    [Fact]
    public async Task A_reconnect_after_dispose_cannot_open_a_new_socket()
    {
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:");
        var gateway = new CubeGateway(transportFactory: (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await gateway.DisposeAsync();

        Func<Task> reconnect = () => gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        await reconnect.Should().ThrowAsync<ObjectDisposedException>();
    }

    [Fact]
    public async Task Hardware_disconnect_releases_the_only_cube_session()
    {
        // Opt-in: nur mit MAXCUBE_HARDWARE_ENDPOINT=<host>:<port> ausfuehren.
        // Rein lesend: H:-Handshake, L:/C:/M:-Zustand, q: zum Trennen. Keine Schreibbefehle.
        var endpointText = Environment.GetEnvironmentVariable("MAXCUBE_HARDWARE_ENDPOINT");
        if (string.IsNullOrWhiteSpace(endpointText))
        {
            return;
        }

        var separator = endpointText.LastIndexOf(':');
        if (separator <= 0 || !int.TryParse(endpointText[(separator + 1)..], out var port))
        {
            throw new InvalidOperationException("MAXCUBE_HARDWARE_ENDPOINT must be <host>:<port>.");
        }

        var endpoint = new CubeEndpoint(endpointText[..separator], port);
        await using var first = new CubeGateway();
        await first.ConnectAsync(endpoint);
        first.State.Should().Be(CubeConnectionState.Connected);
        await first.DisconnectAsync();
        first.State.Should().Be(CubeConnectionState.Disconnected);

        // Genau hier haengte der Cube vor dem EOF-Fix (26.11.2026, 17:20 Uhr).
        await using var second = new CubeGateway();
        await second.ConnectAsync(endpoint);
        second.State.Should().Be(CubeConnectionState.Connected);
        await second.DisconnectAsync();
        second.State.Should().Be(CubeConnectionState.Disconnected);
    }

    [Fact]
    public async Task A_transport_that_ignores_cancellation_cannot_block_disconnect()
    {
        var transport = new HangingTransport();
        var gateway = new CubeGateway(transportFactory: (_, _) => transport);
        var connect = gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await transport.Started.Task.WaitAsync(TimeSpan.FromSeconds(2));

        var watch = System.Diagnostics.Stopwatch.StartNew();
        await gateway.DisconnectAsync();
        watch.Stop();

        watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(2));
        transport.Release.TrySetResult();
        try
        {
            await connect;
        }
        catch
        {
            // Der Connect läuft nach dem erzwungenen Trennen ins Leere; das ist erwartet.
        }

        gateway.State.Should().Be(CubeConnectionState.Faulted);
    }

    [Fact]
    public async Task An_idle_session_refreshes_device_states_with_l()
    {
        var options = new CubeConnectionOptions
        {
            WatchdogInterval = TimeSpan.FromMilliseconds(10),
            IdleTimeout = TimeSpan.FromMilliseconds(20),
            KeepAliveInterval = TimeSpan.FromMilliseconds(60),
        };
        var transport = new RefreshTransport();
        await using var gateway = new CubeGateway(options, (_, _) => transport);
        var refreshed = new TaskCompletionSource<MaxCube.Domain.Aggregates.Cube>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        gateway.CubeRefreshed += (_, cube) => refreshed.TrySetResult(cube);

        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        try
        {
            await refreshed.Task.WaitAsync(TimeSpan.FromSeconds(2));
        }
        catch (TimeoutException)
        {
            throw new TimeoutException($"Kein l:-Refresh. Gesendet: {string.Join(", ", transport.SentLines)}; State: {gateway.State}; Fehler: {gateway.LastRefreshError}");
        }

        transport.SentLines.Should().Contain(line => line == "l:");
        gateway.State.Should().Be(CubeConnectionState.Connected);
    }

    [Fact]
    public async Task An_unreachable_session_can_reconnect_without_an_explicit_disconnect()
    {
        var options = new CubeConnectionOptions
        {
            WatchdogInterval = TimeSpan.FromMilliseconds(10),
            IdleTimeout = TimeSpan.FromMilliseconds(20),
            KeepAliveInterval = TimeSpan.FromMilliseconds(60),
        };
        var factory = new ReconnectTransportFactory();
        await using var gateway = new CubeGateway(options, factory.Create);
        var unreachable = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        gateway.SessionUnreachable += (_, _) => unreachable.TrySetResult();

        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await unreachable.Task.WaitAsync(TimeSpan.FromSeconds(5));
        gateway.State.Should().Be(CubeConnectionState.Faulted);

        // Die Anwendung ruft beim Reconnect direkt ConnectAsync - ohne vorheriges Disconnect.
        Func<Task> reconnect = () => gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await reconnect.Should().NotThrowAsync();
        gateway.State.Should().Be(CubeConnectionState.Connected);
    }

    [Fact]
    public async Task An_idle_session_is_closed_after_the_idle_timeout()
    {
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:");
        var options = new CubeConnectionOptions { IdleDisconnectTimeout = TimeSpan.FromMilliseconds(100) };
        await using var gateway = new CubeGateway(options, (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        await WaitUntilAsync(() => gateway.State == CubeConnectionState.Disconnected);

        transport.SentLines.Should().ContainSingle().Which.Should().Be("q:");
    }

    [Fact]
    public async Task A_command_on_a_closed_session_connects_on_demand_and_restarts_the_idle_timer()
    {
        var factory = new RecordingTransportFactory();
        var options = new CubeConnectionOptions { IdleDisconnectTimeout = TimeSpan.FromMilliseconds(100) };
        await using var gateway = new CubeGateway(options, factory.Create);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await WaitUntilAsync(() => gateway.State == CubeConnectionState.Disconnected);

        await gateway.ResetGatewayAsync();

        gateway.State.Should().Be(CubeConnectionState.Connected);
        factory.Transports.Should().HaveCount(2);
        factory.Transports[1].SentLines.Should().Contain(line => line == "a:");
        await WaitUntilAsync(() => gateway.State == CubeConnectionState.Disconnected);
        factory.Transports[1].SentLines.Should().Contain(line => line == "q:");
    }

    [Fact]
    public async Task The_watchdog_stops_when_the_idle_session_is_closed()
    {
        var transport = new RefreshTransport();
        var options = new CubeConnectionOptions
        {
            WatchdogInterval = TimeSpan.FromMilliseconds(10),
            IdleTimeout = TimeSpan.FromMilliseconds(20),
            KeepAliveInterval = TimeSpan.FromMilliseconds(60),
            IdleDisconnectTimeout = TimeSpan.FromMilliseconds(200),
        };
        await using var gateway = new CubeGateway(options, (_, _) => transport);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        await WaitUntilAsync(() => transport.SentLines.Contains("l:"));
        await WaitUntilAsync(() => gateway.State == CubeConnectionState.Disconnected);
        var sentAtClose = transport.SentLines.Count;
        await Task.Delay(100);

        transport.SentLines.Should().Contain(line => line == "l:");
        transport.SentLines.Count.Should().Be(sentAtClose);
    }

    [Fact]
    public async Task A_failing_on_demand_connect_reports_the_error_and_faults_the_session()
    {
        var factory = new FailingReconnectFactory();
        var options = new CubeConnectionOptions { IdleDisconnectTimeout = TimeSpan.FromMilliseconds(100) };
        await using var gateway = new CubeGateway(options, factory.Create);
        await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await WaitUntilAsync(() => gateway.State == CubeConnectionState.Disconnected);

        Func<Task> command = () => gateway.ResetGatewayAsync();

        await command.Should().ThrowAsync<System.IO.IOException>().WithMessage("Cube nicht erreichbar");
        gateway.State.Should().Be(CubeConnectionState.Faulted);
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTimeOffset.UtcNow + TimeSpan.FromSeconds(5);
        while (!condition())
        {
            if (DateTimeOffset.UtcNow > deadline)
            {
                throw new TimeoutException("Die erwartete Zustandsänderung blieb aus.");
            }

            await Task.Delay(10);
        }
    }

    private sealed class RecordingTransportFactory
    {
        public List<ScriptedTransport> Transports { get; } = new();

        public ICubeTransport Create(CubeEndpoint _, CubeConnectionOptions __)
        {
            var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:");
            Transports.Add(transport);
            return transport;
        }
    }

    private sealed class FailingReconnectFactory
    {
        private int _created;

        public ICubeTransport Create(CubeEndpoint _, CubeConnectionOptions __)
            => Interlocked.Increment(ref _created) == 1
                ? new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "L:")
                : new UnreachableTransport();
    }

    private sealed class UnreachableTransport : ICubeTransport
    {
        public bool IsConnected { get; private set; }

        public ValueTask ConnectAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromException(new System.IO.IOException("Cube nicht erreichbar"));

        public ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult<string?>(null);

        public ValueTask WriteLineAsync(string line, CancellationToken cancellationToken = default)
            => ValueTask.CompletedTask;

        public ValueTask DisposeAsync()
        {
            IsConnected = false;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class ReconnectTransportFactory
    {
        private int _created;

        public ICubeTransport Create(CubeEndpoint _, CubeConnectionOptions __)
            => Interlocked.Increment(ref _created) == 1 ? new FaultingRefreshTransport() : new RefreshTransport();
    }

    private sealed class FaultingRefreshTransport : ICubeTransport
    {
        private int _reads;

        public bool IsConnected { get; private set; }

        public ValueTask ConnectAsync(CancellationToken cancellationToken = default)
        {
            IsConnected = true;
            return ValueTask.CompletedTask;
        }

        public ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken = default)
        {
            var index = Interlocked.Increment(ref _reads);
            return ValueTask.FromResult<string?>(index switch
            {
                1 => "H:JEQTEST001,1d2a3c,0113",
                2 => "L:",
                _ => "r:refresh-failed",
            });
        }

        public ValueTask WriteLineAsync(string line, CancellationToken cancellationToken = default)
            => ValueTask.CompletedTask;

        public ValueTask DisposeAsync()
        {
            IsConnected = false;
            return ValueTask.CompletedTask;
        }
    }

    [Fact]
    public async Task An_empty_metadata_line_keeps_the_remembered_layout_for_the_session()
    {
        var snapshot = CubeSnapshot.From(RememberedCube(), DateTimeOffset.UnixEpoch);
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "M:", "L:");
        await using var gateway = new CubeGateway(
            transportFactory: (_, _) => transport,
            rememberedSnapshotLoader: (_, _) => Task.FromResult<CubeSnapshot?>(snapshot));

        var cube = await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        // Identität aus der frischen H:-Antwort, Struktur aus dem letzten gültigen Cache.
        cube.SerialNumber.Value.Should().Be("JEQTEST001");
        gateway.LayoutSource.Should().Be(CubeLayoutSource.RememberedLayout);
        gateway.CanWriteStructure.Should().BeFalse();
        cube.Rooms.Should().ContainSingle().Which.Name.Should().Be("Wohnen");
        cube.Devices.Should().ContainSingle().Which.Name.Should().Be("Thermostat");
        cube.GetRoom(1)!.SetPointTemperature.Value.Should().Be(21.0);
    }

    [Fact]
    public async Task A_serial_bound_remembered_layout_can_restore_missing_metadata_once()
    {
        var snapshot = CubeSnapshot.From(RememberedCube(), DateTimeOffset.UnixEpoch);
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "M:", "L:", "A:");
        await using var gateway = new CubeGateway(
            transportFactory: (_, _) => transport,
            rememberedSnapshotLoader: (_, _) => Task.FromResult<CubeSnapshot?>(snapshot));

        var cube = await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        gateway.CanRestoreRememberedMetadata.Should().BeTrue();

        await gateway.RestoreRememberedMetadataAsync(cube);

        gateway.CanRestoreRememberedMetadata.Should().BeFalse();
        gateway.LayoutSource.Should().Be(CubeLayoutSource.LiveMetadata);
        transport.SentLines.Should().Contain(line => line.StartsWith("m:", StringComparison.Ordinal));
    }

    [Fact]
    public async Task An_l_refresh_keeps_the_remembered_layout()
    {
        var snapshot = CubeSnapshot.From(RememberedCube(), DateTimeOffset.UnixEpoch);
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "M:", "L:");
        var options = new CubeConnectionOptions
        {
            WatchdogInterval = TimeSpan.FromMilliseconds(10),
            IdleTimeout = TimeSpan.FromMilliseconds(20),
            KeepAliveInterval = TimeSpan.FromMilliseconds(60),
        };
        await using var gateway = new CubeGateway(
            options,
            (_, _) => transport,
            (_, _) => Task.FromResult<CubeSnapshot?>(snapshot));

        var cube = await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));
        await WaitUntilAsync(() => transport.SentLines.Contains("l:"));

        cube.Rooms.Should().ContainSingle().Which.Name.Should().Be("Wohnen");
        cube.Devices.Should().ContainSingle().Which.Name.Should().Be("Thermostat");
        gateway.LayoutSource.Should().Be(CubeLayoutSource.RememberedLayout);
    }

    [Fact]
    public async Task A_failing_cache_read_does_not_break_the_live_connect()
    {
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "M:", "L:");
        await using var gateway = new CubeGateway(
            transportFactory: (_, _) => transport,
            rememberedSnapshotLoader: (_, _) => throw new IOException("cache unavailable"));

        var cube = await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        gateway.State.Should().Be(CubeConnectionState.Connected);
        gateway.LayoutSource.Should().Be(CubeLayoutSource.CacheUnavailable);
        gateway.CanWriteStructure.Should().BeFalse();
        cube.Rooms.Should().BeEmpty();
        cube.Devices.Should().BeEmpty();
    }

    [Fact]
    public async Task A_remembered_layout_for_another_serial_is_not_applied()
    {
        var snapshot = CubeSnapshot.From(RememberedCube(), DateTimeOffset.UnixEpoch) with
        {
            SerialNumber = "OTHERCUBE"
        };
        var transport = new ScriptedTransport("H:JEQTEST001,1d2a3c,0113", "M:", "L:");
        await using var gateway = new CubeGateway(
            transportFactory: (_, _) => transport,
            rememberedSnapshotLoader: (_, _) => Task.FromResult<CubeSnapshot?>(snapshot));

        var cube = await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        gateway.LayoutSource.Should().Be(CubeLayoutSource.NoLayout);
        cube.Rooms.Should().BeEmpty();
        cube.Devices.Should().BeEmpty();
    }

    [Fact]
    public async Task A_cube_with_metadata_does_not_consult_the_remembered_layout()
    {
        var loads = 0;
        var transport = new ScriptedTransport(
            "H:JEQTEST001,1d2a3c,0113",
            "M:00,01," + Convert.ToBase64String(Metadata()),
            "L:");
        await using var gateway = new CubeGateway(
            transportFactory: (_, _) => transport,
            rememberedSnapshotLoader: (_, _) =>
            {
                loads++;
                return Task.FromResult<CubeSnapshot?>(null);
            });

        var cube = await gateway.ConnectAsync(new CubeEndpoint("fake", 62910));

        loads.Should().Be(0);
        cube.Rooms.Should().ContainSingle().Which.Name.Should().Be("Wohnen");
    }

    private static Cube RememberedCube()
    {
        var cube = new Cube(new SerialNumber("JEQTEST001"), 275, new RadioAddress(0x1D2A3C), true);
        cube.AddRoom(new Room(1, "Wohnen", new RadioAddress(0x1D2A3C)));
        cube.AddDevice(new Device(
            new RadioAddress(0x0A0B0C), DeviceType.HeatingThermostat, 1,
            new SerialNumber("JEQTEST001"), "Thermostat", 1));
        cube.SetRoomTemperature(1, new Temperature(21.0));
        return cube;
    }

    private static byte[] Metadata()
    {
        var bytes = new List<byte> { 86, 2, 1, 1 };
        bytes.Add(6);
        bytes.AddRange(Encoding.UTF8.GetBytes("Wohnen"));
        bytes.AddRange([0x1D, 0x2A, 0x3C]);
        bytes.Add(1); // deviceCount
        bytes.Add(1); // HeatingThermostat
        bytes.AddRange([0x0A, 0x0B, 0x0C]);
        bytes.AddRange(Encoding.UTF8.GetBytes("JEQTEST001".PadRight(10)));
        bytes.Add(10);
        bytes.AddRange(Encoding.UTF8.GetBytes("Thermostat"));
        bytes.Add(1); // Raum 1
        bytes.Add(1); // DaylightSaving
        return bytes.ToArray();
    }

    private sealed class RefreshTransport : ICubeTransport
    {
        private int _reads;

        public List<string> SentLines { get; } = new();

        public bool IsConnected { get; private set; }

        public ValueTask ConnectAsync(CancellationToken cancellationToken = default)
        {
            IsConnected = true;
            return ValueTask.CompletedTask;
        }

        public ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken = default)
        {
            var index = Interlocked.Increment(ref _reads);
            return ValueTask.FromResult<string?>(
                index == 1 ? "H:JEQTEST001,1d2a3c,0113" : "L:");
        }

        public ValueTask WriteLineAsync(string line, CancellationToken cancellationToken = default)
        {
            SentLines.Add(line);
            return ValueTask.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            IsConnected = false;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class HangingTransport : ICubeTransport
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool IsConnected { get; private set; }

        public ValueTask ConnectAsync(CancellationToken cancellationToken = default)
        {
            IsConnected = true;
            Started.TrySetResult();
            // Bewusst ohne CancellationToken: ein defekter Transport darf Shutdown nicht blockieren.
            return new ValueTask(Release.Task);
        }

        public ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult<string?>(null);

        public ValueTask WriteLineAsync(string line, CancellationToken cancellationToken = default)
            => ValueTask.CompletedTask;

        public ValueTask DisposeAsync()
        {
            IsConnected = false;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class ScriptedTransport : ICubeTransport
    {
        private readonly Queue<string> _lines;

        public ScriptedTransport(params string[] lines) => _lines = new Queue<string>(lines);

        public List<string> SentLines { get; } = new();

        public int ReadCount { get; private set; }

        public bool IsConnected { get; private set; }

        public ValueTask ConnectAsync(CancellationToken cancellationToken = default)
        {
            IsConnected = true;
            return ValueTask.CompletedTask;
        }

        public ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken = default)
        {
            ReadCount++;
            return ValueTask.FromResult(_lines.Count > 0 ? _lines.Dequeue() : null);
        }

        public ValueTask WriteLineAsync(string line, CancellationToken cancellationToken = default)
        {
            SentLines.Add(line);
            return ValueTask.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            IsConnected = false;
            return ValueTask.CompletedTask;
        }
    }
}
