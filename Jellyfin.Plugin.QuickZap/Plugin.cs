using System;
using System.Collections.Generic;
using Jellyfin.Plugin.QuickZap.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.QuickZap;

/// <summary>
/// Plugin entry point. Shortens the HLS segments of live TV streams so clients start a channel sooner.
/// The work itself happens in <see cref="QuickZapMiddleware"/>; this class only carries the identity
/// and the configuration page.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    /// <summary>Creates the plugin and keeps the instance for the middleware, which reads its configuration on every request.</summary>
    /// <param name="applicationPaths">Jellyfin's application paths, used to locate the configuration file.</param>
    /// <param name="xmlSerializer">Serializer for the configuration file.</param>
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    /// <summary>Gets the running plugin instance, or null before Jellyfin has created it.</summary>
    public static Plugin? Instance { get; private set; }

    /// <summary>Gets the name shown in the dashboard.</summary>
    public override string Name => "QuickZap";

    /// <summary>Gets the plugin id. It never changes: Jellyfin identifies the plugin and its configuration by it.</summary>
    public override Guid Id => Guid.Parse("5f0c2a8e-7b1d-4c3e-9a64-1d2e3f4a5b6c");

    /// <summary>Gets the description shown in the dashboard.</summary>
    public override string Description => "Faster live TV channel switching: short HLS segments for live TV streams.";

    /// <summary>Returns the embedded configuration page for the dashboard.</summary>
    /// <returns>The single configuration page of the plugin.</returns>
    public IEnumerable<PluginPageInfo> GetPages()
    {
        return new[]
        {
            new PluginPageInfo
            {
                Name = Name,
                EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.html"
            }
        };
    }
}
