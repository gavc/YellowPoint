<div align="center">

<img src="docs/images/icon.png" alt="YellowPoint icon" width="88">

# YellowPoint

**Make your mouse pointer easy to follow.**

A lightweight Windows tray app that puts a soft, translucent circle around your cursor.<br>
Handy for presentations, screen sharing, recordings, or just finding the pointer on a big display.

[![Latest release](https://img.shields.io/github/v/release/gavc/YellowPoint?label=release&color=FFD700)](https://github.com/gavc/YellowPoint/releases/latest)
[![Build and Release](https://github.com/gavc/YellowPoint/actions/workflows/release.yml/badge.svg)](https://github.com/gavc/YellowPoint/actions/workflows/release.yml)
![Windows x64](https://img.shields.io/badge/Windows-x64-0078D4)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
[![MIT license](https://img.shields.io/badge/license-MIT-green)](LICENSE)

<img src="docs/images/highlight.png" alt="A translucent yellow circle highlighting the mouse pointer over a chart" width="760">

</div>

## Features

- **One hotkey:** press <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Y</kbd> anywhere to show or hide the highlight.
- **Stays out of the way:** clicks pass straight through the circle, and it never takes focus.
- **Your style:** choose the diameter, opacity and color.
- **Fits in with Windows:** follows the light or dark app theme and scales on high-DPI displays.
- **Lives in the tray:** no main window and no taskbar button.

## Install

Download a zip from the [latest release](https://github.com/gavc/YellowPoint/releases/latest), extract it, and run `YellowPoint.exe`. There is no installer.

| Download | Choose this if | Size |
| --- | --- | --- |
| [Self-contained](https://github.com/gavc/YellowPoint/releases/latest/download/yellowpoint-win-x64-self-contained.zip) | You want it to just work, with nothing else to install | About 50 MB |
| [Framework-dependent](https://github.com/gavc/YellowPoint/releases/latest/download/yellowpoint-win-x64-framework-dependent.zip) | You already have the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) | Under 1 MB |

> [!NOTE]
> The app is not code-signed, so Windows SmartScreen may show a warning the first time you run it.

## Use

| Action | How |
| --- | --- |
| Show or hide the highlight | <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Y</kbd>, or double-click the tray icon |
| Open the menu | Click the tray icon |
| Change size, opacity or color | Tray menu > **Settings...** |
| Quit | Tray menu > **Exit** |

<p align="center">
  <img src="docs/images/tray-menu.png" alt="Tray menu with Toggle Highlight, Settings and Exit" width="380">
</p>

### Settings

<p align="center">
  <img src="docs/images/settings-light.png" alt="Settings window in the light theme" width="49%">
  <img src="docs/images/settings-dark.png" alt="Settings window in the dark theme" width="49%">
</p>

| Setting | Range | Default |
| --- | --- | --- |
| Diameter | 10-200 px | 40 px |
| Opacity | 10-100% | 50% |
| Color | Any | Gold |

## Troubleshooting

- **The hotkey does nothing:** another app may already be using <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Y</kbd>. YellowPoint shows a notification at startup if it can't register the hotkey. You can still toggle the highlight from the tray.
- **Reset the settings:** exit the app and delete `%AppData%\YellowPoint\settings.json`.
- **Something went wrong:** check the logs in `%AppData%\YellowPoint\logs`.

## Development

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/gavc/YellowPoint.git
cd YellowPoint

dotnet run --project YellowPoint.csproj   # run the app
dotnet test yellowpoint.sln               # run the tests
.\scripts\release.ps1                     # build both zips into artifacts\local
```

### Publishing a release

1. Update `<Version>` in `YellowPoint.csproj` and commit it.
2. Tag the commit and push both:

   ```powershell
   git tag -a v1.2.3 -m "Release 1.2.3"
   git push origin main v1.2.3
   ```

The [release workflow](.github/workflows/release.yml) then tests, builds and publishes both zips to GitHub Releases.

## License

YellowPoint is released under the [MIT License](LICENSE).

The app icon is not covered by that license and is used under Flaticon's own terms: <a href="https://www.flaticon.com/free-icons/pointer" title="pointer icons">Pointer icons created by Ivan Abirawa - Flaticon</a> ([original icon](https://www.flaticon.com/free-icon/cursor_5340828)).
