# PixRead

Lightweight Windows tray app for screen OCR. Press a hotkey, the screen freezes, drag a box, and the text appears in a popup next to it, copied to your clipboard. Uses the built-in Windows OCR, runs fully offline.

## Download

Get **PixRead.exe** from the [latest release](https://github.com/mario2894/PixRead/releases/latest). It's a single file with everything built in, so there's nothing to install. Just run it.

Because the exe isn't code-signed, Windows SmartScreen may warn you the first time. Click **More info**, then **Run anyway**.

## Features

- **One hotkey to capture.** The default is `Ctrl + Alt + Shift + O`, a combination popular apps don't use. You can change it in Settings.
- **Frozen screen with a light shadow.** The whole screen (all monitors) freezes under a light shadow. The area you drag stays at full brightness, so you can see exactly what will be read.
- **Popup next to the selection.** The recognized text shows in a small window beside your box. You can edit it there and press **Copy**.
- **Copied to the clipboard automatically.** You can turn this off in Settings.
- **Any language Windows supports.** Pick the OCR language in Settings, for example Croatian (`hr-HR`) for č, ć, š, ž and đ, or English.
- **Accurate on small text.** The selection is enlarged before OCR, which helps a lot with small screen fonts and numbers.
- **Start with Windows.** An on/off option in Settings.
- **Offline and private.** It uses the OCR engine built into Windows 10/11. Nothing is sent anywhere.

## How to use

1. Start `PixRead.exe`. A blue **T** icon appears in the system tray.
2. Press **Ctrl + Alt + Shift + O**, or left-click the tray icon.
3. Drag a box over the text or numbers you want to read.
4. The text appears in a popup next to the box and is already on your clipboard.
5. Drag another box to read something else. Press **Esc**, right-click, or close the popup to finish.

<img src="docs/demo.gif" alt="PixRead demo: drag a box over a number and it appears in a popup, copied to the clipboard" width="480">

Right-click the tray icon for **Capture text**, **Settings…** and **Exit**.

### Settings

| Option | What it does |
| --- | --- |
| Capture hotkey | Click the box, press the new key combination, then Save. If another app already uses it, PixRead tells you and keeps the old one. |
| Text language | The OCR language. "Windows default" uses your Windows language settings. |
| Copy the text to the clipboard automatically | On by default. |
| Start PixRead when Windows starts | Adds or removes PixRead from your Windows startup apps. |

Settings are saved in `%AppData%\PixRead\settings.json`.

### Adding an OCR language

The Text language list shows the OCR languages installed in Windows. To add one, go to **Settings > Time & language > Language & region**, add the language, and make sure its optional "Optical character recognition" feature is installed. You can also run this in PowerShell as administrator (Croatian shown here):

```powershell
Add-WindowsCapability -Online -Name "Language.OCR~~~hr-HR~0.0.1.0"
```

## Requirements

- Windows 10 version 2004 (build 19041) or newer, or Windows 11
- To build: the [.NET SDK](https://dotnet.microsoft.com/download) 8 or newer

## Build and run

```powershell
git clone https://github.com/mario2894/PixRead.git
cd PixRead
dotnet run
```

### Make a standalone exe

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

This creates `publish\PixRead.exe`, a single file (about 180 MB) with .NET built in. It runs on any 64-bit Windows 10/11 PC without installing anything. If you move the exe after turning on "Start PixRead when Windows starts", turn that option off and on again so Windows uses the new location.

## Project layout

| File | Purpose |
| --- | --- |
| `Program.cs` | Entry point. Allows only one copy of PixRead to run. |
| `TrayContext.cs` | Tray icon, menu and hotkey handling |
| `Hotkey.cs` | System-wide hotkey registration and key names |
| `CaptureForm.cs` | Frozen screen, shadow, drag-to-select, popup placement |
| `OcrService.cs` | Image preparation and Windows OCR (`Windows.Media.Ocr`) |
| `ResultPopup.cs` | The popup with the recognized text and the Copy button |
| `SettingsForm.cs` | Settings window |
| `AppSettings.cs` | Loads and saves `settings.json` |
| `AppIcon.cs` | Draws the tray icon |

## License

[MIT](LICENSE)
