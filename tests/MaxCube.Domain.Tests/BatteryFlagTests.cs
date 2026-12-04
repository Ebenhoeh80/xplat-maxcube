using FluentAssertions;
using MaxCube.Domain.Aggregates;
using MaxCube.Domain.Enums;
using MaxCube.Domain.ValueObjects;
using Xunit;

namespace MaxCube.Domain.Tests;

public class BatteryFlagTests
{
    private static readonly RadioAddress Address = new(0x0A0B0C);

    private static Cube BuildCube()
    {
        var cube = new Cube(new SerialNumber("JEQ0001234"), 275, new RadioAddress(0x1D2A3C), true);
        cube.AddRoom(new Room(1, "Wohnen", new RadioAddress(0x1D2A3C)));
        cube.AddDevice(new Device(Address, DeviceType.HeatingThermostat, 1, new SerialNumber("JEQ0001234"), "Thermostat", 1));
        return cube;
    }

    [Fact]
    public void The_battery_flag_is_set_and_cleared_by_the_next_state_update()
    {
        var cube = BuildCube();

        cube.UpdateDeviceState(Address, DeviceStateInfo.Valid, RadioState.Ok, batteryLow: true);
        cube.GetDevice(Address)!.BatteryLow.Should().BeTrue();

        cube.UpdateDeviceState(Address, DeviceStateInfo.Valid, RadioState.Ok);
        cube.GetDevice(Address)!.BatteryLow.Should().BeFalse();
    }

    [Fact]
    public void Telemetry_applies_the_battery_flag_it_is_given()
    {
        var cube = BuildCube();

        cube.ApplyDeviceTelemetry(Address, DeviceStateInfo.Valid, RadioState.Ok, batteryLow: true);

        cube.GetDevice(Address)!.BatteryLow.Should().BeTrue();
    }
}
