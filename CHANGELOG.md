-----------------------------------------------------------------------------------------------
Version 1.0.1
   - New Features:
      - QuickZap can be installed and updated from a plugin repository in Jellyfin. Add https://github.com/Rdiger-36/QuickZap/releases/latest/download/manifest.json under Dashboard, Plugins, Repositories, and new versions show up as updates in the dashboard. Every release now carries the manifest.json Jellyfin reads, listing all versions with their checksum
   - Maintenance:
      - The release notes are written by the workflow itself: the pull requests grouped by label, the contributors, how to install, and the section of this changelog for the version
      - The workflow actions are updated (checkout 7, setup-dotnet 6, upload-artifact 7)
      - The plugin itself is unchanged from 1.0.0

-----------------------------------------------------------------------------------------------
Version 1.0.0
   - New Features:
      - Live TV streams get HLS segments of 1 second instead of Jellyfin's 3 seconds. Clients wait for a few segments before they start playing, so a channel starts about twice as fast: on a test server with DVB-S channels and the video copied, the first three segments were ready after 6.4 to 7.4 s instead of 12.5 to 13.3 s
      - The segment length, whether the plugin is active and whether a value sent by the client is replaced are set on the plugin page in the dashboard
