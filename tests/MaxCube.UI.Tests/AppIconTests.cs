using System.Buffers.Binary;
using FluentAssertions;
using Xunit;

namespace MaxCube.UI.Tests;

/// <summary>
/// Das App-Icon liegt als SVG-Quelle vor; ICO und PNG-Exporte müssen die erwarteten Größen tragen
/// und in der Desktop-App eingebunden sein.
/// </summary>
public class AppIconTests
{
    private static readonly int[] Sizes = { 16, 24, 32, 48, 64, 128, 256 };

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "MaxCube.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("MaxCube.slnx nicht gefunden.");
    }

    private static string IconDirectory() => Path.Combine(RepositoryRoot(), "assets", "icon");

    [Fact]
    public void Source_svg_and_png_exports_exist()
    {
        var directory = IconDirectory();
        File.Exists(Path.Combine(directory, "app-icon.svg")).Should().BeTrue();
        foreach (var size in Sizes)
        {
            File.Exists(Path.Combine(directory, "png", $"app-icon-{size}.png")).Should().BeTrue($"PNG {size} px fehlt");
        }
    }

    [Fact]
    public void Ico_contains_every_required_size()
    {
        var bytes = File.ReadAllBytes(Path.Combine(IconDirectory(), "app-icon.ico"));
        BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(0)).Should().Be(0, "ICO-Reserved muss 0 sein");
        BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(2)).Should().Be(1, "Typ muss ICO sein");

        var count = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(4));
        var sizes = Enumerable.Range(0, count)
            .Select(index => bytes[6 + (index * 16)] is 0 ? 256 : bytes[6 + (index * 16)])
            .ToArray();

        sizes.Order().Should().BeEquivalentTo(Sizes);
    }

    [Fact]
    public void Png_exports_have_their_declared_size()
    {
        foreach (var size in Sizes)
        {
            var bytes = File.ReadAllBytes(Path.Combine(IconDirectory(), "png", $"app-icon-{size}.png"));
            BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16)).Should().Be((uint)size);
            BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20)).Should().Be((uint)size);
        }
    }

    [Fact]
    public void Desktop_project_embeds_the_icon_for_windows_and_window_identity()
    {
        var project = File.ReadAllText(Path.Combine(RepositoryRoot(), "src", "MaxCube.UI.Desktop", "MaxCube.UI.Desktop.csproj"));
        project.Should().Contain(@"..\..\assets\icon\app-icon.ico");
        project.Should().Contain(@"..\..\assets\icon\png\app-icon-32.png");
        project.Should().Contain(@"..\..\assets\icon\png\app-icon-256.png");
        project.Should().Contain("LogicalName=\"app-icon.ico\"");
        project.Should().Contain("LogicalName=\"app-icon-32.png\"");
        project.Should().Contain("LogicalName=\"app-icon-256.png\"");
    }

    [Fact]
    public void Tray_and_window_load_the_same_icon_source()
    {
        var source = Path.Combine(RepositoryRoot(), "src", "MaxCube.UI.Desktop");
        var app = File.ReadAllText(Path.Combine(source, "App.axaml.cs"));
        var loader = File.ReadAllText(Path.Combine(source, "AppIcon.cs"));

        File.Exists(Path.Combine(source, "TrayIconFactory.cs")).Should().BeFalse("das Tray-Symbol wird nicht mehr gezeichnet");
        loader.Should().Contain("\"app-icon.ico\"");
        loader.Should().Contain("$\"app-icon-{size}.png\"");
        app.Should().Contain("Icon = AppIcon.Load(TrayIconSize),");
        app.Should().Contain("TrayIconSize = 32;");
        app.Should().Contain("main.Icon = AppIcon.Load(256);");
        app.Should().NotContain("TrayIconFactory");
    }
}
