using FluentAssertions;
using Xunit;

namespace MaxCube.UI.Tests;

/// <summary>
/// start.cmd muss die eigene Windows-exe (mit eingebettetem App-Icon) starten, nicht den dotnet-Host mit der DLL.
/// </summary>
public class StartScriptTests
{
    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "MaxCube.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("MaxCube.slnx nicht gefunden.");
    }

    [Fact]
    public void Start_script_launches_the_app_exe_instead_of_the_dll()
    {
        var script = File.ReadAllText(Path.Combine(RepositoryRoot(), "start.cmd"));

        script.Should().Contain("MaxCube.UI.Desktop.exe");
        script.Should().NotContain("MaxCube.UI.Desktop.dll");
        script.Should().Contain("\"!APP!\" %*");
    }

    [Fact]
    public void Start_script_shows_the_version_source_and_warns_without_blocking_when_behind_origin_main()
    {
        var script = File.ReadAllText(Path.Combine(RepositoryRoot(), "start.cmd"));

        script.Should().Contain("findstr /c:\"<Version>\" Directory.Build.props");
        script.Should().Contain("git rev-list --count HEAD..origin/main");

        var warningLine = script.Split('\n').Single(line => line.Contains("hinter origin/main"));
        warningLine.Should().Contain("Checkout liegt hinter origin/main. Bitte git pull ausfuehren.");
        warningLine.Should().NotContain("goto");
        warningLine.Should().NotContain("exit");
    }
}
