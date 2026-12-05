using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;
using Xunit;

namespace MaxCube.UI.Tests;

/// <summary>
/// Aktuelle Versionsangaben in Doku und Start-Skript müssen der Quelle Directory.Build.props entsprechen.
/// Eine Zeile gilt als aktuell, wenn sie eine Markierung trägt (Stand, Aktuell, Current, Expected, Erwartet).
/// Historische Abschnitte ohne Markierung werden nicht geprüft.
/// </summary>
public class VersionConsistencyTests
{
    private static readonly string[] CurrentDocuments =
    [
        "README.md",
        "README.de.md",
        Path.Combine("docs", "RUNBOOK.md"),
        Path.Combine("docs", "en", "RUNBOOK.md"),
        Path.Combine("docs", "DEVELOPMENT.md"),
        Path.Combine("docs", "en", "DEVELOPMENT.md"),
    ];

    private static readonly Regex CurrentMarker = new(@"\b(Stand|Aktuell|Current|Expected|Erwartet)\b", RegexOptions.Compiled);

    // Datumsangaben wie 25.11.2026 haben eine vierstellige letzte Gruppe und passen daher nicht.
    private static readonly Regex VersionToken = new(@"(?<![\d.])\d{1,2}\.\d{1,2}\.\d{1,2}(?:-[0-9A-Za-z]+)?(?!\.?\d)", RegexOptions.Compiled);

    [Fact]
    public void Current_version_references_match_directory_build_props()
    {
        var root = RepositoryRoot();
        var expected = ReadProjectVersion(root);

        var stale = CurrentDocuments
            .SelectMany(relative => FindStaleReferences(relative, File.ReadAllText(Path.Combine(root, relative)), expected))
            .ToList();

        stale.Should().BeEmpty();
    }

    [Fact]
    public void Stale_current_reference_is_reported()
    {
        const string text = "# Titel\n\nStand 0.8.3: Fenstertitel.\n\n## Historie\n\nVersion 0.8.3 war damals aktuell.\n";

        var stale = FindStaleReferences("synthetic.md", text, "1.0.0");

        stale.Should().ContainSingle().Which.Should().Contain("synthetic.md:3").And.Contain("0.8.3");
    }

    [Fact]
    public void Matching_and_dated_current_references_are_not_reported()
    {
        const string text = "> Stand 25.11.2026. Version 1.0.0.\nErwartet: `1.0.0` (Directory.Build.props:3-5)\n";

        FindStaleReferences("synthetic.md", text, "1.0.0").Should().BeEmpty();
    }

    private static IEnumerable<string> FindStaleReferences(string name, string text, string expected)
    {
        var lines = text.Split('\n');
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            if (!CurrentMarker.IsMatch(line))
            {
                continue;
            }

            foreach (Match match in VersionToken.Matches(line))
            {
                if (match.Value != expected)
                {
                    yield return $"{name}:{index + 1}: {match.Value} statt {expected}";
                }
            }
        }
    }

    private static string ReadProjectVersion(string root)
    {
        var props = XDocument.Load(Path.Combine(root, "Directory.Build.props"));
        return props.Descendants("Version").Single().Value;
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "MaxCube.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("MaxCube.slnx nicht gefunden.");
    }
}
