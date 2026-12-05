using Avalonia.Controls;
using Avalonia.Media.Imaging;

namespace MaxCube.UI.Desktop;

/// <summary>
/// Lädt das App-Icon für Fenster und Tray aus den eingebetteten Exporten in assets/icon.
/// Windows erhält das Multi-Size-ICO, aus dem Avalonia die Größe für Titelleiste und Tray wählt.
/// Andere Systeme erhalten das PNG der angeforderten Größe.
/// </summary>
internal static class AppIcon
{
    public static WindowIcon Load(int size)
    {
        if (OperatingSystem.IsWindows())
        {
            using var icon = Open("app-icon.ico");
            return new WindowIcon(icon);
        }

        using var png = Open($"app-icon-{size}.png");
        return new WindowIcon(new Bitmap(png));
    }

    private static Stream Open(string resourceName) =>
        typeof(AppIcon).Assembly.GetManifestResourceStream(resourceName)
        ?? throw new InvalidOperationException($"Eingebettetes App-Icon {resourceName} fehlt.");
}
