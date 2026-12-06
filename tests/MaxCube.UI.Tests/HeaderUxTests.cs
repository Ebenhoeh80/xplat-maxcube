using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using FluentAssertions;
using MaxCube.UI.Localization;
using MaxCube.UI.ViewModels;
using MaxCube.UI.Views;
using Xunit;

namespace MaxCube.UI.Tests;

/// <summary>Kopfzeile 1.1.1: Port-Feld, Enter-Bedienung, Kontrast, Screenreader-Namen, Hilfetexte.</summary>
public class HeaderUxTests
{
    private static MainWindow Show(MainWindowViewModel viewModel)
    {
        var window = new MainWindow { DataContext = viewModel };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static Button ButtonWithContent(Window window, string content)
        => window.GetVisualDescendants().OfType<Button>().Single(button => button.Content as string == content);

    [AvaloniaTheory]
    [InlineData("de")]
    [InlineData("es")]
    [InlineData("fr")]
    public void Port_field_fits_the_widest_port_number_in_every_language(string code)
    {
        // Skalierung: Headless rendert mit 100 %. Text und Feld sind in DIP gemessen; 125 % und 150 %
        // skalieren beide Seiten gleich, daher bleibt der Vergleich relativ gültig.
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);
        viewModel.SelectedLanguage = viewModel.Languages.Single(language => language.Code == code);
        Dispatcher.UIThread.RunJobs();

        var port = window.FindControl<NumericUpDown>("PortInput");
        port.Should().NotBeNull();
        var box = port!.GetVisualDescendants().OfType<TextBox>().First();
        var probe = new TextBlock
        {
            Text = "65535",
            FontFamily = box.FontFamily,
            FontSize = box.FontSize,
            FontWeight = box.FontWeight,
        };
        probe.Measure(Size.Infinity);
        var textSpace = box.Bounds.Width - box.Padding.Left - box.Padding.Right;

        port.Bounds.Width.Should().BeGreaterThanOrEqualTo(130, "MinWidth 130 statt Width 110");
        textSpace.Should().BeGreaterThanOrEqualTo(probe.DesiredSize.Width,
            $"das innere TextBox-Feld muss „65535“ ({probe.DesiredSize.Width:F1} DIP) fassen");
        window.Close();
    }

    [AvaloniaFact]
    public void Port_field_has_no_spinner_and_arrow_keys_still_step_the_value()
    {
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);
        var port = window.FindControl<NumericUpDown>("PortInput")!;
        port.ShowButtonSpinner.Should().BeFalse();
        port.FormatString.Should().Be("0");

        var box = port.GetVisualDescendants().OfType<TextBox>().First();
        box.Focus();
        Dispatcher.UIThread.RunJobs();
        var start = viewModel.Port;

        box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Up, Source = box });
        viewModel.Port.Should().Be(start + 1, "Pfeil nach oben erhöht den Port");

        box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Down, Source = box });
        viewModel.Port.Should().Be(start, "Pfeil nach unten verringert ihn wieder");
        window.Close();
    }

    [Fact]
    public void Port_outside_1_to_65535_shows_a_localized_hint_and_blocks_connect()
    {
        using var viewModel = new MainWindowViewModel();
        viewModel.HasPortHint.Should().BeFalse();

        viewModel.Port = 0;

        viewModel.HasPortHint.Should().BeTrue();
        viewModel.PortHint.Should().Be(Localizer.TextsFor("PortInvalid")[0]);
        viewModel.ConnectCommand.CanExecute(null).Should().BeFalse("die vorhandene Portprüfung sperrt Verbinden");

        viewModel.SelectedLanguage = viewModel.Languages.Single(language => language.Code == "en");
        viewModel.PortHint.Should().Be(Localizer.TextsFor("PortInvalid")[1]);

        viewModel.Port = 65535;
        viewModel.HasPortHint.Should().BeFalse();
        viewModel.ConnectCommand.CanExecute(null).Should().BeTrue();
    }

    [AvaloniaFact]
    public void Connect_is_the_default_button_so_enter_in_host_or_port_runs_it()
    {
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);

        ButtonWithContent(window, Localizer.TextsFor("Connect")[0]).IsDefault.Should().BeTrue();
        window.GetVisualDescendants().OfType<Button>().Count(button => button.IsDefault).Should().Be(1);
        window.Close();
    }

    [AvaloniaFact]
    public void Host_and_port_fields_are_labelled_for_screen_readers()
    {
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);

        var host = window.GetVisualDescendants().OfType<TextBox>().First(box => box.Text == viewModel.Host);
        AutomationProperties.GetLabeledBy(host).Should().BeOfType<TextBlock>()
            .Which.Text.Should().Be(Localizer.TextsFor("Host")[0]);

        var port = window.FindControl<NumericUpDown>("PortInput")!;
        AutomationProperties.GetLabeledBy(port).Should().BeOfType<TextBlock>()
            .Which.Text.Should().Be(Localizer.TextsFor("Port")[0]);
        window.Close();
    }

    [AvaloniaFact]
    public void Symbol_buttons_carry_accessible_names_in_every_tab()
    {
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);
        string[] symbols = ["?", "↑", "↓", "−5", "+5", "−", "+", "✕"];

        foreach (var tab in new[] { TabIndex.Rooms, TabIndex.Week, TabIndex.Configuration, TabIndex.Devices, TabIndex.Cube })
        {
            viewModel.SelectedTabIndex = tab;
            Dispatcher.UIThread.RunJobs();

            window.GetVisualDescendants().OfType<Button>()
                .Where(button => button.Content is string text && symbols.Contains(text))
                .Where(button => string.IsNullOrWhiteSpace(AutomationProperties.GetName(button)))
                .Should().BeEmpty($"Symbolbuttons im Reiter {tab} brauchen einen Namen");
        }

        viewModel.SelectedTabIndex = TabIndex.Week;
        Dispatcher.UIThread.RunJobs();
        var handle = window.GetVisualDescendants().OfType<Border>().Where(border => border.Name == "SwitchPointDragHandle").ToList();
        handle.Should().NotBeEmpty("der Ziehgriff ist im Wochenprofil sichtbar");
        handle.Should().OnlyContain(border => !string.IsNullOrWhiteSpace(AutomationProperties.GetName(border)));
        window.Close();
    }

    [AvaloniaFact]
    public void Cache_and_last_endpoint_buttons_explain_without_connecting()
    {
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);

        ToolTip.GetTip(ButtonWithContent(window, Localizer.TextsFor("LoadCache")[0]))
            .Should().Be(Localizer.TextsFor("LoadCacheTip")[0]);
        ToolTip.GetTip(ButtonWithContent(window, Localizer.TextsFor("LastEndpoint")[0]))
            .Should().Be(Localizer.TextsFor("LastEndpointTip")[0]);
        ToolTip.GetTip(ButtonWithContent(window, Localizer.TextsFor("UseCube")[0]))
            .Should().Be(Localizer.TextsFor("UseCubeTip")[0]);
        window.Close();
    }

    [AvaloniaFact]
    public void Discovery_text_wraps_and_start_texts_follow_the_language()
    {
        using var viewModel = new MainWindowViewModel();
        var window = Show(viewModel);

        var discovery = window.GetVisualDescendants().OfType<TextBlock>()
            .Single(text => text.Text == Localizer.TextsFor("DiscoveryNone")[0]);
        discovery.TextWrapping.Should().Be(TextWrapping.Wrap);

        viewModel.DiscoveryText.Should().Be(Localizer.TextsFor("DiscoveryNone")[0]);

        viewModel.SelectedLanguage = viewModel.Languages.Single(language => language.Code == "en");
        Dispatcher.UIThread.RunJobs();
        viewModel.DiscoveryText.Should().Be(Localizer.TextsFor("DiscoveryNone")[1]);
        window.Close();
    }

    [Fact]
    public void Connect_help_says_that_last_endpoint_does_not_connect_in_every_language()
    {
        for (var index = 0; index < 7; index++)
        {
            Localizer.TextsFor("HelpConnectBody")[index].Should().Contain(
                Localizer.TextsFor("LastEndpoint")[index], $"Sprache {index}");
        }
    }

    [Fact]
    public void Header_colours_reach_wcag_contrast_on_both_theme_backgrounds()
    {
        var xaml = File.ReadAllText(Path.Combine(RepositoryRoot(), "src", "MaxCube.UI", "Views", "MainWindow.axaml"));
        var backgrounds = new Dictionary<string, string[]>
        {
            ["Light"] = ["FFFFFF", "F3F3F3"],
            ["Dark"] = ["202020", "2B2B2B"],
        };

        var themes = Regex.Matches(xaml, "<ResourceDictionary x:Key=\"(Light|Dark)\">(.*?)</ResourceDictionary>", RegexOptions.Singleline);
        themes.Should().HaveCount(2);
        foreach (Match theme in themes)
        {
            var name = theme.Groups[1].Value;
            var brushes = Regex.Matches(theme.Groups[2].Value, "x:Key=\"(\\w+)\">#([0-9A-Fa-f]{6})<");
            brushes.Should().HaveCount(3, name);
            foreach (Match brush in brushes)
            {
                foreach (var background in backgrounds[name])
                {
                    Contrast(brush.Groups[2].Value, background).Should().BeGreaterThanOrEqualTo(
                        4.5, $"{name}: {brush.Groups[1].Value} auf {background}");
                }
            }
        }

        xaml.Should().NotContain("Foreground=\"Gray\"");
        xaml.Should().NotContain("Foreground=\"#B0712A\"");
    }

    private static double Contrast(string foreground, string background)
    {
        var first = Luminance(foreground);
        var second = Luminance(background);
        return (Math.Max(first, second) + 0.05) / (Math.Min(first, second) + 0.05);
    }

    private static double Luminance(string hex)
    {
        static double Channel(string value)
        {
            var scaled = Convert.ToInt32(value, 16) / 255.0;
            return scaled <= 0.03928 ? scaled / 12.92 : Math.Pow((scaled + 0.055) / 1.055, 2.4);
        }

        return (0.2126 * Channel(hex.Substring(0, 2))) + (0.7152 * Channel(hex.Substring(2, 2))) + (0.0722 * Channel(hex.Substring(4, 2)));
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
