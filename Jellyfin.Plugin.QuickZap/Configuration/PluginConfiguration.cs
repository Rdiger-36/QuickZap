using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.QuickZap.Configuration;

/// <summary>
/// Settings of the plugin, edited on its dashboard page and stored by Jellyfin as XML.
/// </summary>
public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Gets or sets a value indicating whether live TV requests are rewritten at all.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets the HLS segment length in seconds for live TV. Jellyfin's own default is 3.</summary>
    public int SegmentLength { get; set; } = 1;

    /// <summary>Gets or sets a value indicating whether a segment length the client sent itself is replaced as well.</summary>
    public bool OverrideClientValue { get; set; } = true;
}
