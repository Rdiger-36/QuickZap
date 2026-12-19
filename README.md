<h1 align="center">QuickZap</h1>

<p align="center">
  Faster live TV channel switching for Jellyfin.<br/>
  Short HLS segments for live TV, so every client starts a channel sooner.
</p>

<p align="center">
  <a href="https://github.com/Rdiger-36/QuickZap/releases/latest"><img src="https://img.shields.io/github/v/release/Rdiger-36/QuickZap?style=flat-square&label=latest&color=blue" alt="latest release" /></a>
  <img src="https://img.shields.io/badge/Jellyfin-12.x-AA5CC3?style=flat-square&logo=jellyfin&logoColor=white" alt="Jellyfin 12.x" />
  <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10" />
  <a href="LICENSE"><img src="https://img.shields.io/github/license/Rdiger-36/QuickZap?style=flat-square&color=green" alt="license" /></a>
  <img src="https://img.shields.io/badge/maintained-yes-brightgreen?style=flat-square" alt="maintained" />
</p>

---

## What it does

Jellyfin delivers live TV as HLS and cuts the stream into segments of 3 seconds. A player only starts once it has a few segments, usually three, so a channel takes 10 seconds or more before the picture appears, on every client: the web UI, phones, TV apps.

QuickZap sets the segment length of live TV streams to 1 second. The player has its segments much sooner, and the channel starts about twice as fast. Movies, episodes and everything else that is not live TV is left exactly as it was.

Measured on a server with DVB-S channels from TVheadend, the video copied (no transcoding), time from opening the channel until three segments were ready:

| | First segment | Three segments | Segment length |
| :---- | :---- | :---- | :---- |
| Jellyfin default | 6.8 to 7.1 s | 12.5 to 13.3 s | 1.9 to 3.2 s |
| With QuickZap | 5.3 to 5.7 s | 6.4 to 7.4 s | 0.3 to 1.4 s |

Times are measured on the server. What the player buffers on top of that depends on the client.

## How it works

Jellyfin's HLS endpoints already accept a `segmentLength` parameter; the official clients just never send it. QuickZap adds a small middleware at the very start of Jellyfin's request pipeline. For requests to `/videos/{id}/master.m3u8`, `live.m3u8` and `main.m3u8` that carry a `LiveStreamId`, i.e. live TV, it sets `segmentLength` to the configured value before Jellyfin handles the request. Jellyfin then starts ffmpeg with `-hls_time 1` instead of `-hls_time 3`.

No client changes, no reverse proxy, no patched Jellyfin. If anything goes wrong in the middleware, the request is passed on unchanged.

## Installation

### From the plugin repository

1. In Jellyfin open **Dashboard → Plugins → Repositories** (on older versions **Catalog**, then the gear icon) and add a repository:
   * Name: `QuickZap`
   * URL: `https://github.com/Rdiger-36/QuickZap/releases/latest/download/manifest.json`
2. Install **QuickZap** from the catalog, category Live TV.
3. Restart Jellyfin.

New versions then show up as updates in the dashboard.

### By hand

1. Download `QuickZap_<version>.zip` from the [latest release](https://github.com/Rdiger-36/QuickZap/releases/latest).
2. Unpack it into a folder `QuickZap_<version>` inside Jellyfin's plugin directory, e.g. `/config/plugins/QuickZap_1.0.0.0/` in the official Docker image.
3. Restart Jellyfin.

Either way, **Dashboard → Plugins** then lists QuickZap as active.

## Settings

**Dashboard → Plugins → QuickZap**

| Setting | Default | Meaning |
| :---- | :---- | :---- |
| Enabled | on | Switches the plugin on or off without uninstalling it |
| Segment length | 1 | HLS segment length in seconds for live TV |
| Override a segment length sent by the client | on | Replaces a `segmentLength` the client sent itself |

Changes apply to the next channel that is started.

## Good to know

- **Keyframes decide.** When Jellyfin copies the video (remux, direct stream), ffmpeg can only cut at a keyframe. A channel with a keyframe every 0.5 to 1 second, as most DVB channels have, gets segments of about 1 second. A channel with long GOPs, as some IPTV streams have, still gets longer segments.
- **Transcoding.** When Jellyfin transcodes, it places a keyframe at every segment boundary. With 1 second segments that is one keyframe per second, which costs a little bitrate.
- **The rest of the start time** is mostly ffmpeg analysing the stream (`-analyzeduration`, 3 seconds for live TV) and opening the tuner. QuickZap does not change either.
- Every log line of the plugin starts with `QuickZap:`.

## Building

Needs Docker, no local .NET:

```sh
./build.sh
```

The DLL, `meta.json` and the zip end up in `dist/`. With the .NET 10 SDK installed:

```sh
dotnet publish Jellyfin.Plugin.QuickZap/Jellyfin.Plugin.QuickZap.csproj -c Release -o dist/publish
```

Pushing a tag `v*` builds the zip on GitHub Actions and attaches it to a release, together with the plugin repository manifest.

## Compatibility

Built against Jellyfin 12.4 (`targetAbi` 12.0.0.0, .NET 10). A major Jellyfin update can need a rebuild against the new packages.

## License

[GPL-3.0](LICENSE)
