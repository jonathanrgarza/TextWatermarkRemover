using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace TextWatermarkRemover.ViewModels;

public class AboutWindowViewModel
{
    public AboutWindowViewModel()
    {
        var assembly = Assembly.GetExecutingAssembly();
        string? attrTitle = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ??
                            assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title;
        Title = !string.IsNullOrEmpty(attrTitle) ? attrTitle : "Text Watermark Remover";

        Description = assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description
                      ?? "A tool to detect and remove hidden watermarks from text.";

        Author = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company
                 ?? "Unknown Author / Company";

        var version = assembly.GetName().Version;
        string? copyrightAttr = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;

        VersionInfo = $"Version {version?.ToString() ?? "1.0.0.0"}"
                      + (string.IsNullOrEmpty(copyrightAttr) ? "" : $" - © {copyrightAttr}");

        // Try to load application icon
        try
        {
            string? exePath = Process.GetCurrentProcess().MainModule?.FileName;
            if (exePath == null)
            {
                AppIcon = null;
                return;
            }

            var ico = Icon.ExtractAssociatedIcon(exePath);
            if (ico != null)
            {
                AppIcon = Imaging.CreateBitmapSourceFromHIcon(
                    ico.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromWidthAndHeight(64, 64)
                );
            }
        }
        catch
        {
            AppIcon = null;
        }
    }

    public string Title { get; }

    public string Description { get; }

    public string Author { get; }

    public string VersionInfo { get; }

    public ImageSource? AppIcon { get; }
}