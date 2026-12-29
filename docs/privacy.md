# Privacy

## Network Requests

- **Lyrics.** The island sends the track title and artist name to selected catalogues. LRCLIB, Deezer, NetEase, QQ Music, and Kugou are enabled by default. For Paxsenix, the island first searches for the song via Apple, then requests lyrics by ID. The cache is stored in memory until exit. Disabling lyrics cancels the current search.
- **Weather.** Approximately every 15 minutes, the island sends the coordinates of the selected city or Windows location to Open-Meteo, accurate to hundredths of a degree. When searching for a city, the entered text is sent to `geocoding-api.open-meteo.com`.
- **Updates.** When opening settings or the update page, the island requests the latest release from GitHub and sends the current application version. A successful check result is cached for 30 minutes. Downloading and installation only begin when clicking the "Update and Restart" button.

## On the Computer

- **QR Codes.** Upon request, the island takes a screenshot of the screen or selected area and recognizes the code in memory. The image is not saved or sent to the network. The result is placed in the clipboard.
- **Current Operations.** This feature is disabled by default. If enabled, the island checks the window titles of operations and the metadata of temporary files in "Downloads". File contents are not read. Process names in the mixer, window titles, and download names remain on the computer.
- **OBS.** While OBS is running, the island connects to its WebSocket server at `127.0.0.1`. The port and password are taken from `%APPDATA%\obs-studio\plugin_config\obs-websocket\config.json`.
- **Settings.** The island stores parameters, the selected city, and paths to files on the shelf in `HKCU\Software\DynamicIsland`. The autostart toggle adds or removes an entry in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.
