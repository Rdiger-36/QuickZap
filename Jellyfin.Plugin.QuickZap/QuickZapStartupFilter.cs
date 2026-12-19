using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace Jellyfin.Plugin.QuickZap;

/// <summary>
/// Puts <see cref="QuickZapMiddleware"/> at the very start of the request pipeline.
/// </summary>
public class QuickZapStartupFilter : IStartupFilter
{
    /// <summary>
    /// Adds the middleware before everything Jellyfin configures itself. It has to run before routing,
    /// because the HLS controllers bind their parameters from the query string routing hands them.
    /// </summary>
    /// <param name="next">Jellyfin's own pipeline configuration.</param>
    /// <returns>The pipeline configuration with the middleware in front.</returns>
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            app.UseMiddleware<QuickZapMiddleware>();
            next(app);
        };
    }
}
