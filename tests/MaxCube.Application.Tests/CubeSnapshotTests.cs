using FluentAssertions;
using MaxCube.Application.Models;
using MaxCube.Domain.Aggregates;
using MaxCube.Domain.Enums;
using MaxCube.Domain.ValueObjects;
using Xunit;
using DayOfWeek = MaxCube.Domain.Enums.DayOfWeek;

namespace MaxCube.Application.Tests;

public class CubeSnapshotTests
{
    [Fact]
    public void Roundtrip_preserves_room_telemetry_even_without_devices()
    {
        var cube = new Cube(new SerialNumber("JEQTEST001"), 275, new RadioAddress(0x1D2A3C), true);
        cube.AddRoom(new Room(1, "Wohnen", new RadioAddress(0x1D2A3C)));
        cube.SetRoomTemperature(1, new Temperature(21.5));
        cube.SetRoomActualTemperature(1, new MeasuredTemperature(19.0));
        cube.SetControlMode(1, RoomControlMode.Permanently);
        cube.SetTemperatureMode(1, RoomTemperatureMode.Comfort);

        var restored = CubeSnapshot.From(cube, new DateTimeOffset(2026, 11, 24, 12, 0, 0, TimeSpan.Zero)).ToCube();

        var room = restored.GetRoom(1)!;
        room.SetPointTemperature.Should().Be(new Temperature(21.5));
        room.ActualTemperature.Should().Be(new MeasuredTemperature(19.0));
        room.ControlMode.Should().Be(RoomControlMode.Permanently);
        room.TemperatureMode.Should().Be(RoomTemperatureMode.Comfort);
    }

    [Fact]
    public void ApplyTo_seeds_a_fresh_cube_with_the_remembered_layout_and_configuration()
    {
        var remembered = new Cube(new SerialNumber("JEQTEST001"), 275, new RadioAddress(0x1D2A3C), true);
        remembered.AddRoom(new Room(1, "Wohnen", new RadioAddress(0x1D2A3C)));
        remembered.AddDevice(new Device(
            new RadioAddress(0x0A0B0C), DeviceType.HeatingThermostat, 1,
            new SerialNumber("JEQTEST001"), "Thermostat", 1));
        remembered.ApplyRoomConfiguration(1, new Temperature(21.0), new Temperature(16.0),
            new Temperature(30.0), new Temperature(5.0), 0.0, new Temperature(12.0),
            15, 15, 80, DayOfWeek.Saturday, 12);
        remembered.SetRoomTemperature(1, new Temperature(20.5));

        var snapshot = CubeSnapshot.From(remembered, DateTimeOffset.UnixEpoch);
        var fresh = new Cube(new SerialNumber("JEQTEST001"), 275, new RadioAddress(0x1D2A3C), true);

        snapshot.ApplyTo(fresh);

        fresh.Rooms.Should().ContainSingle().Which.Name.Should().Be("Wohnen");
        fresh.Devices.Should().ContainSingle().Which.Name.Should().Be("Thermostat");
        var room = fresh.GetRoom(1)!;
        room.ComfortTemperature.Should().Be(new Temperature(21.0));
        room.SetPointTemperature.Should().Be(new Temperature(20.5));
    }

    [Fact]
    public void ApplyTo_rejects_another_serial_and_a_non_empty_cube()
    {
        var source = new Cube(new SerialNumber("JEQTEST001"), 275, new RadioAddress(0x1D2A3C), true);
        source.AddRoom(new Room(1, "Wohnen", new RadioAddress(0x1D2A3C)));
        var snapshot = CubeSnapshot.From(source, DateTimeOffset.UnixEpoch);

        var wrongSerial = new Cube(new SerialNumber("OTHER001"), 275, new RadioAddress(0x1D2A3C), true);
        var wrongSerialAct = () => snapshot.ApplyTo(wrongSerial);
        awaitSerializable(wrongSerialAct, "different serial number");

        var target = new Cube(new SerialNumber("JEQTEST001"), 275, new RadioAddress(0x1D2A3C), true);
        target.AddRoom(new Room(2, "Küche", new RadioAddress(0x1D2A3D)));
        var nonEmptyAct = () => snapshot.ApplyTo(target);
        awaitSerializable(nonEmptyAct, "empty Cube aggregate");

        static void awaitSerializable(Action act, string expected)
        {
            var exception = act.Should().Throw<InvalidOperationException>().Which;
            exception.Message.Should().Contain(expected);
        }
    }
}
