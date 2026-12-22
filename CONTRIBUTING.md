# 🤝 Contributing

Thanks for helping with AtcSoft Keep Awake. This page covers how to build and test a change, how to write the
commit, and how a release is made.

## 🛠️ Build and test

```powershell
dotnet build AtcSoft.Keep.Awake.slnx -c Release
dotnet test --solution AtcSoft.Keep.Awake.slnx -c Release --no-build
```

- ⚠️ **Build in Release before you push.** The analyzers (StyleCop, Sonar, Meziantou, ATC rules) are errors in
  Release, and CI builds Release.
- 🧪 **A bug fix starts with a test that fails.** The core logic (`KeepAwakeController`, `WorkHours`,
  `SettingsStore`) is tested without Windows through the `ISystemPower` interface.
- 🖱️ **Interactive tests** in `AtcSoft.Keep.Awake.Windows.Tests` send real mouse input, so they need an unlocked
  desktop. CI leaves them out with `--filter-not-trait "Category=Interactive"`; run them locally before you
  change `Win32SystemPower`.
- 📦 **The installer:** `pwsh -File setup/build-msi.ps1` builds the MSI locally. CI builds it in every pull
  request.

## ✍️ Commits

Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/). The type decides where the
change shows in the changelog and how the version moves:

| Type | Changelog section | Version |
|---|---|---|
| `feat:` | New features | minor (0.**1**.0) |
| `fix:` | Bug fixes | patch (0.1.**1**) |
| `fix(deps):` | Upgrades | patch |
| `perf:` | Performance improvements | patch |
| `refactor:` | Refactorings | patch |
| `docs:` | Documentation | patch |
| `revert:` | Reverts | patch |
| `chore:`, `ci:`, `test:`, `build:`, `style:` | not shown | none |

A `!` after the type (`feat!:`) or a `BREAKING CHANGE:` footer moves the major version. Describe what changed for
the user, in plain words. The **Commit messages** workflow checks every commit in a pull request.

## 🚀 Releases

Releases are made by [release-please](https://github.com/googleapis/release-please)
(`.github/workflows/release-please.yml`):

1. 📝 Every push to `main` updates an open pull request named **chore: release version x.y.z**. It holds the
   changelog and the new version in `Directory.Build.props` and `setup/Directory.Build.props`.
2. ✅ To release, merge that pull request.
3. 🏷️ release-please then tags `vx.y.z` and creates the GitHub release with the changelog.
4. 📦 The **Build MSI** job publishes the app self-contained for `win-x64`, builds
   `AtcSoft.Keep.Awake.Installer.msi` with WiX, and the **Upload release assets** job attaches the MSI and its
   `.msi.sha256` checksum to the release.

The workflow uses the `RELEASE_PLEASE_PAT` secret when it's there, so the release pull request triggers the
build. Without it, it falls back to `GITHUB_TOKEN` and the release pull request gets no build check.
