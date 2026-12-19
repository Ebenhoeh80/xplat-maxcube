using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using MaxCube.Domain.Aggregates;
using MaxCube.UI.Localization;

namespace MaxCube.UI.ViewModels;

/// <summary>
/// Getrennte Geräteansichten: Die Räume-Übersicht folgt immer dem dort gewählten Raum,
/// der Status-Reiter zeigt alle erkannten Geräte mit Raumkontext. Die Strukturansicht
/// behält ihre eigene Raumauswahl und ihre eigene Liste.
/// </summary>
public partial class MainWindowViewModel
{
    /// <summary>Geräte des im Räume-Reiter gewählten Raums.</summary>
    public ObservableCollection<DeviceViewModel> RoomDevices { get; } = new();

    /// <summary>Alle aus Cube-Metadaten bekannten Geräte, unabhängig von Raumauswahl und Reiter.</summary>
    public ObservableCollection<DeviceViewModel> StatusDevices { get; } = new();

    [ObservableProperty]
    private string statusDevicesSummary = string.Empty;

    private static IEnumerable<Device> DevicesOf(Cube cube, RoomViewModel? room)
        => cube.Devices.Where(device => room is null || device.RoomId == room.Id);

    private LocalizedValue RoomNameOf(Cube cube, int roomId)
    {
        if (roomId == House.Id)
        {
            return L("HouseNoRoom");
        }

        var name = cube.Rooms.FirstOrDefault(room => room.Id == roomId)?.Name;
        return name is not null
            ? new LocalizedValue(name)
            : L("RoomWithId", roomId.ToString(CultureInfo.InvariantCulture));
    }

    private DeviceViewModel CreateDeviceView(Device device, Cube cube)
        => new(device, _loc, RoomNameOf(cube, device.RoomId));

    private void ReplaceDeviceViews(
        ObservableCollection<DeviceViewModel> target, IEnumerable<Device> devices, Cube cube)
    {
        foreach (var previous in target)
        {
            previous.Dispose();
        }

        target.Clear();
        foreach (var device in devices)
        {
            target.Add(CreateDeviceView(device, cube));
        }
    }

    private void RefreshDevices(Cube cube, RoomViewModel? room)
        => ReplaceDeviceViews(Devices, DevicesOf(cube, room), cube);

    private void RefreshRoomDevices(Cube cube, RoomViewModel? room)
        => ReplaceDeviceViews(RoomDevices, DevicesOf(cube, room), cube);

    private void RefreshStatusDevices(Cube cube)
    {
        var all = cube.Devices
            .OrderBy(device => device.RoomId)
            .ThenBy(device => device.DeviceType)
            .ThenBy(device => device.Name, StringComparer.CurrentCultureIgnoreCase);
        ReplaceDeviceViews(StatusDevices, all, cube);
        SetLocalized(
            nameof(StatusDevicesSummary),
            L("DeviceStatusCount", StatusDevices.Count),
            value => StatusDevicesSummary = value);
    }

    /// <summary>Beim Trennen dürfen keine Geräteansichten mit alten Cube-Daten übrig bleiben.</summary>
    private void ClearDeviceViews()
    {
        foreach (var device in Devices)
        {
            device.Dispose();
        }

        Devices.Clear();
        foreach (var device in RoomDevices)
        {
            device.Dispose();
        }

        RoomDevices.Clear();
        foreach (var device in StatusDevices)
        {
            device.Dispose();
        }

        StatusDevices.Clear();
        SetLocalized(nameof(StatusDevicesSummary), L("DeviceStatusCount", 0), value => StatusDevicesSummary = value);
    }
}
