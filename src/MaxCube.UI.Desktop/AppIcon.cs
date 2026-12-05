using Avalonia.Controls;
using Avalonia.Media.Imaging;

namespace MaxCube.UI.Desktop;

/// <summary>
/// Lädt das App-Icon für Fenster und Tray aus derselben Exportreihe (assets/icon/png, eingebettet).
/// </summary>
internal static class AppIcon
{
    public static WindowIcon Load(int size)
    {
        using var stream = typeof(AppIcon).Assembly.GetManifestResourceStream($"app-icon-{size}.png")
            ?? throw new InvalidOperationException($"Eingebettetes App-Icon {size} px fehlt.");
        return new WindowIcon(new Bitmap(stream));
    }
}
