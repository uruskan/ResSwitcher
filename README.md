# ResSwitcher

System tray app to instantly switch between two display resolutions on Windows. Built for quick-switching between a stretched gaming resolution and your native desktop resolution without opening NVIDIA Control Panel.

## Usage

1. Download `ResSwitcher.exe` from [Releases](../../releases)
2. Run it — an icon appears in the system tray (bottom right)
3. **Left-click** the icon to toggle between resolutions
4. **Right-click** for a menu to pick a specific resolution or exit

## Default Resolutions

| Profile | Resolution |
|---------|-----------|
| Rust | 1600x1080 |
| Native | 2560x1440 |

To change these, edit the constants at the top of `TrayApp.cs` and rebuild.

## NVIDIA Scaling Setup (one-time)

For stretched resolutions to actually stretch (not black bars):

1. Open NVIDIA Control Panel
2. Go to **Adjust desktop size and position**
3. Set scaling mode to **Full-screen**
4. Set **Perform scaling on: GPU**
5. Never touch it again — ResSwitcher handles the rest

## Build

Requires [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

```
dotnet publish -c Release
```

Output: `bin/Release/net9.0-windows/win-x64/publish/ResSwitcher.exe`
