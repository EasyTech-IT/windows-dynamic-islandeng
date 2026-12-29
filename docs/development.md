# Building from Source

Requires [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/EasyTech-IT/windows-dynamic-islandeng.git
cd windows-dynamic-islandeng
dotnet run -c Release
```

## Building a single EXE with embedded .NET

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o publish
```

## Tests

```powershell
dotnet run --project Tests/DynamicIsland.Tests.csproj -c Release
```

Tests cover the timer and alarm priority, monitor selection, update rollback, activity tracking, lyrics search with HTTP simulation, karaoke, mixer, and WPF layout. Arguments `-- --render --devices` additionally save PNGs in the test build folder and verify device detection and volume subscription without changing actual sound.

## Releasing a New Version

Releases are built by GitHub Actions in [release-from-my-repo.yml](../.github/workflows/release-from-my-repo.yml), which publishes only from this repository. Replace X.Y.Z with the new version number, then either push the tag or run the workflow manually with the version filled in.

```bash
git tag -a vX.Y.Z -m "- Update page
- Download ring in pill"
git push origin vX.Y.Z
```

The tag message becomes the release description, and lines starting with `- ` are shown on the update page under "What's New" (up to six). For tags without a message, GitHub writes the description, and no list will be shown on the update page.

The workflow also accepts a manual `workflow_dispatch` run with an optional version input; when it is empty the ref name is used as the tag. It builds a self-contained single-file `DynamicIsland.exe` and uploads it together with `DynamicIsland.exe.sha256`.

After the sync pull request is merged, bump the version, push the new tag (or dispatch the release workflow with that version) so the app's update check and this build produce the same tag. The app looks up `https://api.github.com/repos/EasyTech-IT/windows-dynamic-islandeng/releases/latest` and downloads the asset named `DynamicIsland.exe`, so the asset name must not change.

## Fonts

Text and some system icons use SF Pro and SF Symbols. Files are located in [Fonts](../Fonts/) and embedded in the exe during build. The fonts and symbols belong to Apple and are distributed under its license terms. Without these files, text renders with Segoe UI and font icons are unavailable. Menu and settings icons are vector-based and independent of the font.

## Headset Models

The headphones and speaker in the charge notification are rotation frames of 3D models from [Sketchfab](https://sketchfab.com), rendered in Blender: 81 frames every 2° in [Gadgets](../Gadgets/), also embedded in the exe. Models are distributed under the [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) license:

- Earbuds — [«AirPods (3ᵉ génération)»](https://sketchfab.com/3d-models/airpods-3e-generation-ed331e742ab944e683dcddd59ab0713e) by [polyman](https://sketchfab.com/Polyman_3D); case removed;
- Over-ear — [«Airpods max sky blue»](https://sketchfab.com/3d-models/airpods-max-sky-blue-3d0643db08fc4ef89bda55a74077ece4) by [polyman](https://sketchfab.com/ely.haddad); repainted silver;
- Speaker — [«JBL Charge 3 speaker»](https://sketchfab.com/3d-models/jbl-charge-3-speaker-661f85fe3e4048f59785b2a75ffa52f8) by [Aleksei Rozumnyi](https://sketchfab.com/Aleksei.Rozumnyi).

To re-render frames, download the model in glTF, extract, and run Blender 5 (frames were made in 5.2):

```bash
blender --background --factory-startup --python Gadgets/render.py -- path/to/scene.gltf earbuds Gadgets/Earbuds.png
```

Replace `earbuds` with `headphones` or `speaker`; rest pose, light, and exposure for each model are defined at the beginning of the script.

## Debugging

```bash
DynamicIsland.exe --view MediaBig
DynamicIsland.exe --timer 90
DynamicIsland.exe --headset 70 --view Headset
```

`--view` fixes the island in a specific state (`Idle`, `Mixer`, `Modes`, `Activities`, `Activity`, `Karaoke`, `Media`, `Timer`, `Record`, `Volume`, `Charge`, `Headset`, `Focus`, `Toast`, `Notice`, `MediaBig`, `IdleBig`, `TimerBig`, `TimerSet`, `RecordBig`, `RecordSet`, `Menu`, `Settings`, `Lyrics`, `Look`, `Shelf`, `Weather`, `Place`, `Qr`, `Update`, `Loading`), `--timer` immediately starts a countdown for the specified seconds, and `--headset` shows a charge notification with the specified percentage (`--gadget Headphones` or `Speaker` changes the model).

Unhandled errors are logged to `%TEMP%\DynamicIsland.log`.

## How it works

<details>
<summary>File responsibilities</summary>

| File | Responsibility |
| --- | --- |
| `MainWindow.xaml`, `MainWindow.xaml.cs` | Layout of all island states; window management, state selection, and transitions |
| `MainWindow.Shape.cs`, `MainWindow.Transitions.cs` | Island and bubble shapes; transitions between states (menu pages slide sideways, rows enter sequentially) |
| `MainWindow.Pointer.cs` | Pointer handling and gestures |
| `MainWindow.Media.cs`, `MainWindow.Seek.cs`, `MainWindow.Lyrics.cs` | Player: track info, album art and bars, seeking, lyrics |
| `MainWindow.Timer.cs`, `MainWindow.Shelf.cs`, `MainWindow.Menu.cs` | Timer and bubble, shelf, menu with settings pages, appearance, and updates |
| `MainWindow.Bass.cs`, `BassMotion.cs`, `BassMascot.cs` | Bass the cat position and animation, rhythm reaction, ear and face rendering |
| `MainWindow.Status.cs`, `MainWindow.Notices.cs` | Clock, volume, charging, headset, "Do Not Disturb"; notifications |
| `MainWindow.Headset.cs` | Headset charge notifications on connection and low battery |
| `Spring.cs` | Spring-based motion physics used for every movement |
| `FrameLoop.cs`, `DelayedAction.cs`, `Motion.cs`, `Visuals.cs` | Frame-by-frame loop, delayed actions, and general animation/drawing helpers |
| `Goo.cs` | Black island body: pill, bubble, and the connecting bridge that stretches and breaks; border and flashes during timer alarm |
| `Squircle.cs` | Smooth-cornered contour: rounding transitions smoothly from straight lines, like Apple's |
| `Icon.cs`, `MenuArt.cs` | Vector menu icons that animate on open and hover. They respect Windows animation settings. SF Symbols with transitions are used for system indicators (volume, Wi-Fi, VPN) |
| `MediaService.cs`, `CoverPalette.cs` | Current track via System Media Transport Controls (GSMTC), app selection; colors extracted from album art |
| `Cover.cs` | Album art: new art pushes the old one in the direction of playlist navigation |
| `Skip.cs` | Back and forward button triangles that shift position when clicked |
| `SourceApp.cs` | The application playing music: window focus, name, and processes |
| `LyricsService.cs`, `LyricsCatalogues.cs`, `KaraokeView.xaml` | Lyrics search, cache, and sync; full-text view with seeking |
| `MixerView.xaml`, `AudioService.cs` | Master volume, process volume, and volume events |
| `ModesView.xaml`, `Native.Displays.cs`, `MainWindow.Display.cs` | Display selection, modes, edge hiding |
| `ActivitiesView.xaml`, `ActivityService.cs`, `MainWindow.Activities.cs` | File operation and download progress |
| `IslandStyles.xaml` | Common styles, colors, and control templates |
| `Lyric.cs` | A single line of text in the player that lights up while being sung; dots during instrumentals |
| `MainWindow.PointerLyric.cs`, `PointerLyric.cs` | Cursor-following lyrics: flies near the pointer in perspective; rendered in a small transparent WPF window using fragments of the main lyric image |
| `DesktopComposition.cs` | System compositor layer for glass background |
| `SpectrumService.cs`, `SpectrumAnalyzer.cs` | Audio output capture and frequency decomposition |
| `Equalizer.cs`, `Aura.cs` | Player bars and glow |
| `AudioService.cs`, `CoreAudio.cs` | Master and per-app volume, output device switching; Core Audio interface declarations |
| `Headset.cs` | Bluetooth headset battery level |
| `Gadget.cs` | Headphones and speaker in charge notifications: rotation frame selection by angle from `Gadgets` sheets, with interpolation for smoothness |
| `NetworkService.cs` | Network and VPN state |
| `MainWindow.Record.cs`, `ObsService.cs` | OBS recording in island and bubble; WebSocket communication: connection with password from OBS settings, recording state, scene, commands |
| `MainWindow.Weather.cs`, `WeatherService.cs` | Weather in expanded clock and its own page; location from Windows, forecast from Open-Meteo |
| `MainWindow.Qr.cs`, `QrReader.cs`, `AreaPicker.cs` | Screen QR code: snapshot of all monitors or selected area, parsing with ZXing.Net; result to clipboard and notification |
| `Countdown.cs`, `Alarm.cs`, `Ring.cs`, `Digits.cs` | Countdown, alarm, ring, and digit flipping animations |
| `Settings.cs`, `Autostart.cs`, `Toggle.cs` | Menu settings and appearance, autostart, toggle switch |
| `Updater.cs` | GitHub release checking, executable download and replacement |
| `RowList.cs` | Menu rows and highlight that flows between them with the cursor |
| `Native.cs` | Win32: Topmost window, full-screen mode, battery, volume and track keys |

</details>
