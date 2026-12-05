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
}
