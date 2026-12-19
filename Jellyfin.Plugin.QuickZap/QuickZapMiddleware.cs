using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.QuickZap;

/// <summary>
/// Adds <c>segmentLength</c> to the HLS playlist requests of live TV streams.
/// Jellyfin's HLS endpoints accept the parameter, but no official client sends it, so live TV
/// runs with Jellyfin's default of 3 seconds. A live TV request is recognised by a non empty
/// <c>LiveStreamId</c> query parameter; every other request passes through untouched.
/// </summary>
public partial class QuickZapMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<QuickZapMiddleware> _logger;

    /// <summary>Creates the middleware. ASP.NET Core calls this once when it builds the pipeline.</summary>
    /// <param name="next">The rest of the pipeline.</param>
    /// <param name="logger">Logger for the plugin's log lines.</param>
    public QuickZapMiddleware(RequestDelegate next, ILogger<QuickZapMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>Matches <c>/videos/{id}/master.m3u8</c>, <c>live.m3u8</c> and <c>main.m3u8</c>, with or without a base URL in front.</summary>
    [GeneratedRegex(@"/videos/[^/]+/(master|live|main)\.m3u8$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex PlaylistPath();

    /// <summary>Rewrites the request if it is a live TV playlist, then hands it on.</summary>
    /// <param name="context">The current request.</param>
    /// <returns>The task of the rest of the pipeline.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        try
        {
            Rewrite(context);
        }
        catch (Exception ex)
        {
            // A failure here must never cost playback: the request simply goes on as it came in.
            _logger.LogWarning(ex, "QuickZap: rewrite failed, request passed through unchanged");
        }

        return _next(context);
    }

    /// <summary>
    /// Sets <c>segmentLength</c> on a live TV playlist request. The master playlist copies its query
    /// string into the variant URL, so <c>main.m3u8</c> normally arrives with the value already set;
    /// it is matched as well for clients that request the variant directly.
    /// </summary>
    /// <param name="context">The current request.</param>
    private void Rewrite(HttpContext context)
    {
        var config = Plugin.Instance?.Configuration;
        if (config is null || !config.Enabled || config.SegmentLength < 1)
        {
            return;
        }

        var request = context.Request;
        if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
        {
            return;
        }

        var path = request.Path.Value;
        if (string.IsNullOrEmpty(path) || !PlaylistPath().IsMatch(path))
        {
            return;
        }

        var query = request.Query;
        if (!TryGetKey(query, "LiveStreamId", out var liveStreamKey) || string.IsNullOrWhiteSpace(query[liveStreamKey]))
        {
            return;
        }

        var wanted = config.SegmentLength.ToString(CultureInfo.InvariantCulture);
        var hasValue = TryGetKey(query, "segmentLength", out var existingKey);
        if (hasValue && (!config.OverrideClientValue || query[existingKey] == wanted))
        {
            return;
        }

        var builder = new QueryBuilder();
        foreach (var pair in query)
        {
            if (hasValue && string.Equals(pair.Key, existingKey, StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var value in pair.Value)
            {
                builder.Add(pair.Key, value ?? string.Empty);
            }
        }

        builder.Add("segmentLength", wanted);
        request.QueryString = builder.ToQueryString();

        // One line per channel start is enough; the variant requests that follow would only repeat it.
        if (path.EndsWith("master.m3u8", StringComparison.OrdinalIgnoreCase) || path.EndsWith("live.m3u8", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("QuickZap: segmentLength={SegmentLength} set for live stream {LiveStreamId}", wanted, query[liveStreamKey].ToString());
        }
    }

    /// <summary>
    /// Finds a query parameter regardless of case. Clients differ in how they spell the names
    /// (<c>LiveStreamId</c>, <c>liveStreamId</c>), and Jellyfin's model binding ignores case too.
    /// </summary>
    /// <param name="query">The query string of the request.</param>
    /// <param name="name">The parameter name to look for.</param>
    /// <param name="key">The key as the client spelled it, or an empty string.</param>
    /// <returns>True if the parameter is present.</returns>
    private static bool TryGetKey(IQueryCollection query, string name, out string key)
    {
        foreach (var k in query.Keys)
        {
            if (string.Equals(k, name, StringComparison.OrdinalIgnoreCase))
            {
                key = k;
                return true;
            }
        }

        key = string.Empty;
        return false;
    }
}
