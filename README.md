# ☕ AtcSoft Keep Awake

[![Build and test](https://img.shields.io/github/actions/workflow/status/atc-net-apps/atc-soft-keep-awake/build.yml?branch=main&label=build&logo=github&style=for-the-badge)](https://github.com/atc-net-apps/atc-soft-keep-awake/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg?style=for-the-badge)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4.svg?logo=dotnet&style=for-the-badge)](https://dotnet.microsoft.com/)
![Windows](https://img.shields.io/badge/platform-Windows-0078D4.svg?style=for-the-badge)

AtcSoft Keep Awake (`AtcSoft.Keep.Awake`) is a small Windows tray app. While it is on, your PC does not
sleep, turn off the display or lock itself. This lets agents build software and run UI tests all night.
One click turns it off again.

## 🤔 Why

Many company PCs lock after a few minutes without keyboard or mouse input. The policy is called
"Interactive logon: Machine inactivity limit". A locked session breaks UI tests.

Windows' own "stay awake" call, the one PowerToys Awake uses, stops sleep and display-off. Microsoft's
documentation says it "does not stop the screen saver from executing", so on its own it cannot stop the
lock.

Keep Awake does two things:

- It asks Windows to keep the PC and the display awake.
- Every 30 seconds, if nobody has touched the keyboard or mouse for over a minute, it sends a mouse move of
  zero distance. That resets the idle timer, so the lock never starts. The cursor does not move, and no
  key is pressed, so it does not disturb running UI tests.

> ⚠️ This works around a security setting on your PC. Whether that is allowed on a company PC is between
> you and your IT department.

## 📥 Install

Download `AtcSoft.Keep.Awake.Installer.msi` from the
[latest release](https://github.com/atc-net-apps/atc-soft-keep-awake/releases/latest) and run it. Until the
first release is out, [build the MSI](#-build-the-msi) yourself, or take the `msi-installer` artifact from a
run of the **Build and test** workflow.

- 📁 It installs to `C:\Program Files\AtcSoft\Keep Awake`, with a Start menu and a desktop shortcut. It
  needs admin rights.
- 🧩 It is self-contained, so the PC needs no .NET runtime.
- 🔒 The MSI isn't signed yet, so Windows may warn about an unknown publisher. To check the download, also get
  `AtcSoft.Keep.Awake.Installer.msi.sha256` from the same release and run this in PowerShell in the download
  folder; it prints `True` when the file is intact:
  `(Get-FileHash .\AtcSoft.Keep.Awake.Installer.msi).Hash -eq (Get-Content .\AtcSoft.Keep.Awake.Installer.msi.sha256).Split(' ')[0]`
- ⬆️ A newer MSI upgrades the installed version. Keep Awake closes itself when the installer asks running
  apps to close; this is tested with Windows Restart Manager, not yet with a real upgrade. Start it again
  afterwards.

## 🖱️ How to use

Start **AtcSoft Keep Awake**. It starts **Off**, as an icon in the notification area, and shows a short
notification. Windows 11 puts new tray icons under the **^** arrow: drag the icon onto the taskbar to keep
it in sight. Starting it again while it runs only shows an "already running" notification.

| Action | What it does |
|--------|--------------|
| Left-click the icon | Turns it on or off |
| Right-click → **On** / **Off** | The same, from the menu |
| Right-click → **At Home** | While on, keeps the PC awake at any hour |
| Right-click → **At Office** | While on, pauses during work hours, so the normal lock works at your desk |
| Right-click → **Exit** | Turns it off and closes the app |

| Icon | Meaning |
|------|---------|
| 🟢 Green | On: the PC is kept awake |
| 🟡 Amber | On, but paused for office hours (At Office, Monday to Friday 07:00-17:00) |
| ⚪ Grey | Off: Windows behaves as normal |

The tooltip shows the same state, for example `Keep Awake: On, paused (office hours until 17:00)`.

With **At Office** checked:

- the app pauses at 07:00 and resumes at 17:00, Monday to Friday;
- weekends count as outside work hours, so agents can run from Friday evening to Monday morning;
- when it pauses, it does not lock the PC itself: the normal lock takes over after the usual idle time.

## 💾 Where the app keeps its data

The At Home / At Office choice is saved in `%LOCALAPPDATA%\AtcSoft\AtcSoft.Keep.Awake\settings.json`. On the
first run, or if the file cannot be read or holds an unknown value, the app uses **At Office**, the safer
choice. On/Off is not
saved: the app always starts Off.

## 🚧 Limits

- 🔌 Keep the PC plugged in. On battery, closing the lid puts it to sleep, and no app can stop that.
- 💻 Keep the lid open, or use an external monitor. UI tests need a display.
- 🔒 If you lock the PC yourself (`Win+L`), it stays locked. Keep Awake only prevents the automatic lock.
- 🛡️ Windows may block the mouse nudge while a window that runs as administrator has the focus (not tested
  yet). If the PC locks in that case, start Keep Awake as administrator too.

## ✅ Acceptance test

1. Check **At Home**, then turn Keep Awake **On** (green icon).
2. Do not touch the keyboard or mouse for 15 minutes, which is longer than the 10-minute policy.
3. Expected: the PC is still unlocked and the display is on.
4. Turn it **Off** and wait again. Expected: the normal lock comes back.

## 🛠️ Build and run

```powershell
dotnet build -c Release
dotnet run --project src/AtcSoft.Keep.Awake.Tray.App
```

A Release build treats every analyzer warning as an error, the same as the other atc-net-apps products.

## 🧪 Tests

```powershell
dotnet test
```

`AtcSoft.Keep.Awake.Windows.Tests` calls the real Win32 API. The tests marked `Category=Interactive` send
input, so they need an unlocked, interactive desktop. Leave them out on a build agent:

```powershell
dotnet test --filter-not-trait "Category=Interactive"
```

## 📦 Build the MSI

```powershell
pwsh -File setup/build-msi.ps1
```

The script:

1. publishes the tray app self-contained for `win-x64` into `publish/`;
2. builds `setup/AtcSoft.Keep.Awake.Installer` (WiX 5) from that folder;
3. prints the path of the MSI.

The MSI version comes from `ProductVersion` in `setup/Directory.Build.props`.

## 🏗️ Project layout

| Path | What it is |
|------|------------|
| `src/AtcSoft.Keep.Awake` | Core logic: on/off, At Home / At Office, work hours, settings (`net11.0`) |
| `src/AtcSoft.Keep.Awake.Windows` | Win32 calls: keep-awake request, idle time, zero-distance mouse move |
| `src/AtcSoft.Keep.Awake.Tray.App` | The WinForms tray app |
| `test/AtcSoft.Keep.Awake.Tests` | Unit tests for the core logic |
| `test/AtcSoft.Keep.Awake.Windows.Tests` | Integration tests for the Win32 calls |
| `setup/AtcSoft.Keep.Awake.Installer` | The WiX MSI project |
| `docs/design.md` | The design and the decisions behind it |

The icons are generated by `src/AtcSoft.Keep.Awake.Tray.App/Resources/make-icon.ps1`.

## 🤝 Contributing

See [how to contribute](CONTRIBUTING.md): building, tests, commit messages and how a release is made. Report
security problems privately, as the [security policy](SECURITY.md) describes.
