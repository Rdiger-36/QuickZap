using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.QuickZap;

/// <summary>
/// Hooks the plugin into Jellyfin's dependency injection container at startup.
/// </summary>
public class PluginServiceRegistrator : IPluginServiceRegistrator
{
    /// <summary>
    /// Registers <see cref="QuickZapStartupFilter"/>. ASP.NET Core applies every registered
    /// <see cref="IStartupFilter"/> when it builds the request pipeline, which is the only way a
    /// plugin can place a middleware in front of Jellyfin's routing.
    /// </summary>
    /// <param name="serviceCollection">Jellyfin's service collection.</param>
    /// <param name="applicationHost">The server application host, not needed here.</param>
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        serviceCollection.AddTransient<IStartupFilter, QuickZapStartupFilter>();
    }
}
