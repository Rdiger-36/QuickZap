-----------------------------------------------------------------------------------------------
Version 1.0.0
   - New Features:
      - Live TV streams get HLS segments of 1 second instead of Jellyfin's 3 seconds. Clients wait for a few segments before they start playing, so a channel starts about twice as fast: on a test server with DVB-S channels and the video copied, the first three segments were ready after 6.4 to 7.4 s instead of 12.5 to 13.3 s
      - The segment length, whether the plugin is active and whether a value sent by the client is replaced are set on the plugin page in the dashboard
