# Open points

Known gaps and paths that are not verified yet. Read this before assuming something is finished.

## Not verified

- **Time to picture on real clients.** The measured times are server side: when the first three segments are ready. How much sooner each player shows the picture (Jellyfin Web, Android, Android TV, iOS, tvOS, third party apps) has not been measured.
- **Transcoded live TV.** Tested with the video copied. With transcoding Jellyfin places a keyframe at every segment boundary; quality and bitrate at 1 second segments have not been compared.
- **Other tuner types.** Tested with TVheadend through an M3U tuner. HDHomeRun and plain IPTV playlists go through the same HLS endpoints and should behave the same, but are untested.
- **Base URL.** The path match allows a base URL in front of `/videos/`, but a server with a base URL has not been tested.

## Gaps

- **Stream analysis.** About 3 seconds of every channel start are ffmpeg analysing the input (`-analyzeduration`, from `AnalyzeDurationMs` of the media source). The plugin does not touch it. Shortening it would need a patch of Jellyfin internals and risks failed starts on channels whose first keyframe comes late.
- **Plugin repository manifest on the next release.** The manifest of v1.0.0 was attached by hand. From the next tag on the workflow writes it; that path has not run on GitHub yet.
