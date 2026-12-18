using System.Globalization;
using System.Text.Json;
using MaxCube.Domain.Aggregates;
using MaxCube.Domain.Enums;
using MaxCube.Domain.Exceptions;
using MaxCube.Domain.Schedules;
using MaxCube.Domain.ValueObjects;
using DayOfWeek = MaxCube.Domain.Enums.DayOfWeek;

namespace MaxCube.Application.Models;

/// <summary>
/// Abbild des Aggregats für den SQLite-Cache. Bewusst flach und ohne Domänenverhalten;
/// der Cube ist Source of Truth, der Snapshot dient nur der Offline-Anzeige.
/// </summary>
public sealed record CubeSnapshot(
    string SerialNumber,
    int FirmwareVersion,
    string RfAddress,
    bool DaylightSaving,
    DateTimeOffset CapturedAt,
    IReadOnlyList<RoomSnapshot> Rooms,
    IReadOnlyList<DeviceSnapshot> Devices)
{
    public static CubeSnapshot From(Cube cube, DateTimeOffset capturedAt) => new(
        cube.SerialNumber.Value,
        cube.FirmwareVersion,
        cube.RfAddress.Value.ToString("X6"),
        cube.DaylightSaving,
        capturedAt,
        cube.Rooms.Select(RoomSnapshot.From).ToArray(),
        cube.Devices.Select(DeviceSnapshot.From).ToArray());

    /// <summary>
    /// Rekonstruiert einen schreibbaren Cube aus dem Cache. Die Reihenfolge entspricht
    /// CubeStateAssembler: Räume, Geräte, Konfiguration, anschließend Telemetrie.
    /// </summary>
    public Cube ToCube()
    {
        var cube = new Cube(
            new SerialNumber(SerialNumber),
            FirmwareVersion,
            new RadioAddress(Convert.ToInt32(RfAddress, 16)),
            DaylightSaving);
        ApplyTo(cube);
        return cube;
    }

    /// <summary>
    /// Übernimmt Räume, Geräte und Konfiguration in ein bestehendes, leeres Aggregat.
    /// Wird beim Verbinden genutzt, wenn der Cube keine Metadaten meldet: die Identität
    /// stammt aus der frischen H:-Antwort, die Struktur aus dem letzten gültigen Cache.
    /// Sobald der Cube wieder M:-Blöcke liefert, ist er erneut Source of Truth.
    /// </summary>
    public void ApplyTo(Cube cube)
    {
        ArgumentNullException.ThrowIfNull(cube);
        if (cube.Rooms.Count > 0 || cube.Devices.Count > 0)
        {
            throw new InvalidOperationException("ApplyTo requires an empty Cube aggregate.");
        }
        if (!string.Equals(SerialNumber, cube.SerialNumber.Value, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The remembered cube layout belongs to a different serial number.");
        }

        // Alle Cachewerte werden vor der ersten Aggregatmutation konstruiert. Damit kann ein
        // korruptes oder fremdes Cache-Snapshot nicht zu einem teilweise wiederhergestellten Cube führen.
        var parsedRooms = Rooms.Select(room =>
        {
            if (!int.TryParse(room.MasterAddress, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var address))
            {
                throw new DomainValidationException(
                    DomainValidationCodes.InvalidDeviceRadioAddress,
                    "A remembered room has an invalid radio address.");
            }

            return (Snapshot: room, Address: address);
        }).ToArray();
        var parsedDevices = Devices.Select(device =>
        {
            if (!int.TryParse(device.Address, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var address))
            {
                throw new DomainValidationException(
                    DomainValidationCodes.InvalidDeviceRadioAddress,
                    "A remembered device has an invalid radio address.");
            }

            return (Snapshot: device, Address: address);
        }).ToArray();

        if (parsedRooms.Length > DomainLimits.MaxRoomCount)
        {
            throw new InvalidOperationException("The remembered layout exceeds the Cube room limit.");
        }
        if (parsedRooms.Select(item => item.Snapshot.Id).Distinct().Count() != parsedRooms.Length)
        {
            throw new InvalidOperationException("The remembered layout contains duplicate room ids.");
        }
        if (parsedDevices.Select(item => item.Address).Distinct().Count() != parsedDevices.Length)
        {
            throw new InvalidOperationException("The remembered layout contains duplicate device addresses.");
        }

        var rooms = parsedRooms.Select(item =>
            new Room(item.Snapshot.Id, item.Snapshot.Name, new RadioAddress(item.Address))).ToArray();
        var devices = parsedDevices.Select(item =>
            new Device(
                new RadioAddress(item.Address),
                item.Snapshot.Type,
                item.Snapshot.NumericType,
                new SerialNumber(item.Snapshot.SerialNumber),
                item.Snapshot.Name,
                item.Snapshot.RoomId)).ToArray();

        var roomConfigurations = Rooms.Select(source => new
        {
            Id = source.Id,
            Comfort = new Temperature(source.Comfort),
            Eco = new Temperature(source.Eco),
            Maximum = new Temperature(source.Maximum),
            Minimum = new Temperature(source.Minimum),
            Offset = source.Offset,
            WindowOpen = new Temperature(source.WindowOpen),
            WindowOpenMinutes = source.WindowOpenMinutes,
            BoostMinutes = source.BoostMinutes,
            BoostValve = source.BoostValve,
            DecalcificationDay = (DayOfWeek)source.DecalcificationDay,
            DecalcificationHour = source.DecalcificationHour,
        }).ToArray();
        var roomTelemetry = Rooms.Select(source =>
        {
            WeekTemperatureProfile? weekProfile = null;
            if (!string.IsNullOrWhiteSpace(source.WeekProfile))
            {
                try
                {
                    var profile = JsonSerializer.Deserialize<WeekProfileSnapshot>(source.WeekProfile);
                    weekProfile = profile?.ToProfile();
                }
                catch (Exception exception) when (exception is JsonException or DomainValidationException)
                {
                    // Ein korruptes Cache-Profil bleibt ungeladen; der Editor sperrt das
                    // Senden dann, statt einen Defaultplan zum Cube zu schicken.
                }
            }

            return new
            {
                Id = source.Id,
                SetPoint = new Temperature(source.SetPoint),
                Actual = new MeasuredTemperature(Math.Clamp(source.Actual, 0, 40)),
                ControlMode = source.ControlMode,
                TemperatureMode = source.TemperatureMode,
                WeekProfile = weekProfile,
            };
        }).ToArray();

        cube.SetDaylightSaving(DaylightSaving);
        foreach (var room in rooms)
        {
            cube.AddRoom(room);
        }
        foreach (var device in devices)
        {
            cube.AddDevice(device);
        }

        foreach (var source in roomConfigurations)
        {
            cube.ApplyRoomConfiguration(
                source.Id,
                source.Comfort,
                source.Eco,
                source.Maximum,
                source.Minimum,
                source.Offset,
                source.WindowOpen,
                source.WindowOpenMinutes,
                source.BoostMinutes,
                source.BoostValve,
                source.DecalcificationDay,
                source.DecalcificationHour);
        }

        foreach (var source in Devices)
        {
            cube.UpdateDeviceState(
                new RadioAddress(Convert.ToInt32(source.Address, 16)), source.StateInfo, source.RadioState,
                source.BatteryLow);
        }

        // Die Telemetrie gehört zum Raum, nicht zum Gerät. Auch ein Raum ohne Geräte
        // muss seine Werte zurückbekommen, sonst verliert der Offline-Cache Soll/Ist.
        foreach (var source in roomTelemetry)
        {
            cube.SetRoomTemperature(source.Id, source.SetPoint);
            cube.SetRoomActualTemperature(source.Id, source.Actual);
            cube.SetControlMode(source.Id, source.ControlMode);
            cube.SetTemperatureMode(source.Id, source.TemperatureMode);

            if (source.WeekProfile is not null)
            {
                cube.ApplyWeekProfile(source.Id, source.WeekProfile);
            }
        }
    }
}

public sealed record RoomSnapshot(
    int Id,
    string Name,
    string MasterAddress,
    double SetPoint,
    double Actual,
    RoomControlMode ControlMode,
    RoomTemperatureMode TemperatureMode,
    double Comfort,
    double Eco,
    double Maximum,
    double Minimum,
    double WindowOpen,
    int WindowOpenMinutes,
    double Offset,
    int BoostMinutes,
    int BoostValve,
    int DecalcificationDay,
    int DecalcificationHour,
    string? WeekProfile = null)
{
    public static RoomSnapshot From(Room room) => new(
        room.Id,
        room.Name,
        room.MasterRadioAddress.Value.ToString("X6"),
        room.SetPointTemperature.Value,
        room.ActualTemperature.Value,
        room.ControlMode,
        room.TemperatureMode,
        room.ComfortTemperature.Value,
        room.EcoTemperature.Value,
        room.MaximumTemperature.Value,
        room.MinimumTemperature.Value,
        room.WindowOpenTemperature.Value,
        room.WindowOpenDurationMinutes,
        room.TemperatureOffset,
        room.BoostDurationMinutes,
        room.BoostValveAngle,
        (int)room.DecalcificationDay,
        room.DecalcificationHour,
        WeekProfileSnapshot.From(room.WeekProfile) is { } profile
            ? JsonSerializer.Serialize(profile)
            : null);
}

/// <summary>Flaches, versionsstabiles Cache-Format für das Wochenprofil (Minuten ab 0:00,
/// 1440 = 24:00, Temperatur als Drahtwert in 0,5 °C). Der Cube bleibt Source of Truth.</summary>
public sealed record WeekProfileSnapshot(Dictionary<int, List<SwitchPointSnapshot>> Days)
{
    public static WeekProfileSnapshot? From(WeekTemperatureProfile? profile)
    {
        if (profile is null)
        {
            return null;
        }

        return new WeekProfileSnapshot(profile.Days.ToDictionary(
            day => (int)day.Day,
            day => day.Points.Select(point => new SwitchPointSnapshot(
                point.Until == TimeOnly.MinValue
                    ? 1440
                    : (point.Until.Hour * 60) + point.Until.Minute,
                point.Temperature.ToWire())).ToList()));
    }

    public WeekTemperatureProfile ToProfile()
    {
        var result = new WeekTemperatureProfile();
        foreach (var (day, points) in Days)
        {
            result.SetDay(new DayProfile((DayOfWeek)day, points.Select(point => new SwitchPoint(
                point.MinuteOfDay == 1440
                    ? TimeOnly.MinValue
                    : new TimeOnly(point.MinuteOfDay / 60, point.MinuteOfDay % 60),
                Temperature.FromWire(point.HalfDegrees))).ToArray()));
        }

        return result;
    }
}

public sealed record SwitchPointSnapshot(int MinuteOfDay, int HalfDegrees);

public sealed record DeviceSnapshot(
    string Address,
    DeviceType Type,
    int NumericType,
    string SerialNumber,
    string Name,
    int RoomId,
    DeviceStateInfo StateInfo,
    RadioState RadioState,
    bool BatteryLow = false)
{
    public static DeviceSnapshot From(Device device) => new(
        device.RadioAddress.Value.ToString("X6"),
        device.DeviceType,
        device.NumericDeviceType,
        device.SerialNumber.Value,
        device.Name,
        device.RoomId,
        device.StateInfo,
        device.RadioState,
        device.BatteryLow);
}
