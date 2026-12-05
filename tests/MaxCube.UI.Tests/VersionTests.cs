using System.Reflection;
using System.Xml.Linq;
using FluentAssertions;
using Xunit;

namespace MaxCube.UI.Tests;

/// <summary>
/// Die Version steht genau einmal in Directory.Build.props. Fenstertitel und Assembly-Informationsversion
/// müssen dieselbe Version zeigen.
/// </summary>
public class VersionTests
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
    public void Window_title_and_assembly_version_match_the_project_version()
    {
        var props = XDocument.Load(Path.Combine(RepositoryRoot(), "Directory.Build.props"));
        var projectVersion = props.Descendants("Version").Single().Value;

        var provider = new AppVersionProvider();
        provider.Version.Should().Be(projectVersion);

        var informational = typeof(AppVersionProvider).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        informational.Should().StartWith(projectVersion);
    }
}
