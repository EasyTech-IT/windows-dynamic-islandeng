<div align="center">

# Dynamic Island for Windows

Music, timer, and system notifications at the top edge of your screen.

**[Download DynamicIsland.exe](https://github.com/EasyTech-IT/windows-dynamic-islandeng/releases/latest/download/DynamicIsland.exe)** · [All Releases](https://github.com/EasyTech-IT/windows-dynamic-islandeng/releases)

Windows 10 (2004 and newer) and Windows 11 · x64 · Portable (No installation required)

<img src="docs/player-demo.gif" alt="Island expands into a player with album art, equalizer, and synchronized lyrics">

</div>

## Music

The island works with players and browsers that support media control through Windows. Clicking the album art opens the playing application.

Click the text in the player to open **karaoke**. Clicking a line jumps the song to that timestamp if the player supports seeking. To see lyrics near your cursor, open **Settings → Lyrics → Near Cursor**.

## Controls

| Action | Result |
| --- | --- |
| Click or drag down | Expand player, timer, record panel, or clock |
| Right-click | Open menu |
| Drag left / right | Next / previous track |
| Scroll wheel over collapsed island | Master volume |
| Scroll wheel over expanded player | App volume |
| Ctrl + scroll wheel | Switch between music sources |
| Middle-click | Hide island for 5 seconds |

<p align="center"><img src="docs/drag-demo.gif" alt="Drag the clock down to see date, weather, volume, and headset battery"></p>

The island displays Bluetooth headset battery levels when available in Windows. Wi-Fi and VPN notifications can be turned off in settings.

## Menu

<table>
<tr>
<td width="46%"><img src="docs/menu-demo.gif" alt="Opening the mixer from the menu and adjusting music volume"></td>
<td>

**Sound Mixer.** Adjust volume for each application or click its icon to mute.

**Shelf.** Drag a file onto the island, then from the shelf into a folder or chat. The original file remains in place.

**Screen QR Code.** Select an area or scan the entire screen. The island copies the result to the clipboard.

**Weather.** Five-hour forecast for the selected city or current location.

</td>
</tr>
</table>

## Timer and OBS Recording

While music is playing, countdown timers and recording status are visible next to the track. Click the indicator to open controls.

<p align="center"><img src="docs/timer-bubble.gif" alt="Timer next to the track expands into a panel with pause and cancel controls"></p>

- **Timer.** Choose 1 to 99 minutes with the mouse scroll wheel. Click the island to stop the alarm.
- **OBS Recording.** In OBS 28+, enable the server via **Tools → WebSocket Server Settings**. Start, pause, and stop recording from the island menu. Clicking the "Recording saved" notification opens the video folder.

## Settings

- **Display and Modes** — monitor selection, screen edge hiding, game mode, and power saving.
- **Current Operations** — file copy and extraction progress, browser download sizes. Disabled by default.
- **Update** — new versions install via the "Update and Restart" button.

In the **Appearance** menu, you can change the island size and margins, color, player background, and equalizer style.

### Bass the Cat

Enable **Appearance → Bass the Cat**. Bass nods to the music and falls asleep when paused. When no music is playing, hover over Bass to see the clock.

<p align="center"><img src="docs/bass.gif" alt="Bass the cat shows the clock, moves to music, and falls asleep"></p>

## Automation and Repository Setup

This English version is hosted at [EasyTech-IT/windows-dynamic-islandeng](https://github.com/EasyTech-IT/windows-dynamic-islandeng).

### Required Secrets
To enable automated workflows (upstream syncing and releases), configure the following in your GitHub Repository Settings (Settings > Secrets and variables > Actions):
- `GH_TOKEN`: Personal Access Token with repo and workflow permissions.
- `LLM_API_KEY`: API key for automated translation of upstream changes (if using a custom translation script).

### Workflows
- **Sync Upstream (`sync-upstream-en.yml`)**: Runs monthly to fetch changes from `mihailkotovski/DynamicIsland`.
- **Build & Release (`release-from-my-repo.yml`)**: Automatically compiles and publishes releases when a version tag (`v*`) is pushed.

---

[Building and Tests](docs/development.md) · [Privacy](docs/privacy.md)
