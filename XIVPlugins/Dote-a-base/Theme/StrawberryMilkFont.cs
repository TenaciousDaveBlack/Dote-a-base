using Dalamud.Interface.ManagedFontAtlas;
using DoteTracker.Utils;
using System;
using System.IO;

namespace DoteTracker.Theme;

/// <summary>
/// Loads the rounded font shipped with the plugin. Characters it lacks come from Dalamud's
/// own font, and if loading fails the window simply keeps the user's default font.
/// </summary>
public sealed class StrawberryMilkFont : IDisposable
{
    public const float SizePx = 15f;

    private readonly IFontHandle handle;

    public StrawberryMilkFont()
    {
        var path = Path.Combine(PluginServices.PluginInterface.AssemblyLocation.DirectoryName!, "Assets", "MPLUSRounded1c-Bold-subset.ttf");
        handle = PluginServices.PluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(e => e.OnPreBuild(tk =>
        {
            var font = tk.AddFontFromFile(path, new SafeFontConfig { SizePx = SizePx });
            tk.AddDalamudAssetFont(Dalamud.DalamudAsset.NotoSansCjkMedium, new SafeFontConfig { SizePx = SizePx, MergeFont = font });
            tk.Font = font;
        }));
    }

    /// <summary>Returns null while the font is still building.</summary>
    public IDisposable? Push() => handle.Available ? handle.Push() : null;

    public void Dispose() => handle.Dispose();
}
