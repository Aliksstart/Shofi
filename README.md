# Shofi

Shofi is a keyboard-driven application launcher for Windows, inspired by `dmenu` and `rofi`.
I built it because I liked the simplicity of `Win + R` and wanted a list to search when I couldn't remember an executable's name.

Press `Win + Alt + C` and type `exp`. Use `↓` to select `explorer`, then press `Enter` to open File Explorer. 
Shofi hides until you need it again. If you already know the full name, type `explorer` and press `Enter` directly.

## Getting started

Check the [releases page](../../releases) for a Windows build, or build from source. 
If you download a ZIP, extract the whole archive to a folder you want to keep and run `Shofi.exe`. 
After the startup scan, Shofi waits in the system tray.

To start it automatically when you sign in, right-click the tray icon and choose **Launch at Windows startup**.

## What shows up in search?

- `.exe` files directly inside `C:\Windows`, listed without the extension.
- Shortcuts to applications on your desktop and in the Start menus for your account and all users. Shofi also looks inside their subfolders.

Shofi keeps the catalog in memory. 
As you type, names that start with your query appear first, followed by names that contain it elsewhere. 
Installed something new? Choose **Rescan** from the tray menu or type `shofi_rescan` and press `Enter`.

## Keyboard controls

| Key | Action |
| :--- | :--- |
| `Win + Alt + C` | Show or hide Shofi |
| `↓` in the search box | Select the first result |
| `↑` / `↓` in the list | Move through the results |
| `Enter` | Launch the selected result, or an exact name typed in the search box |
| `Esc` | Hide Shofi and keep it running in the tray |

## Build from source

To build and run Shofi on Windows, install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and run these commands in PowerShell:
```powershell
git clone https://github.com/Aliksstart/Shofi.git
cd Shofi
dotnet run --project Shofi.csproj -c Release
```

## Roadmap and contributions

Folder shortcuts, configurable scan directories and search across Russian and English keyboard layouts are on the [issue tracker](../../issues). 
Bug reports and feature ideas are welcome. For a first contribution, browse the [`good first issue`](../../issues?q=is%3Aissue+is%3Aopen+label%3A%22good+first+issue%22) label.

## License

Shofi is licensed under the [Apache License, Version 2.0](LICENSE).
