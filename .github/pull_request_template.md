## Description

<!-- What changes and why, if the linked issues don't say it. -->

## Checklist

- [ ] The PR targets `main` and links the related issues, if any.
- [ ] A test covers the change, and it failed before the fix.
- [ ] `dotnet build AtcSoft.Keep.Awake.slnx -c Release` is clean (the analyzers are errors in Release).
- [ ] All tests pass, including the `Category=Interactive` ones when `Win32SystemPower` changed (run them locally on an unlocked desktop).
- [ ] The README and `docs/design.md` are updated where the behavior changed.
- [ ] Commit messages follow Conventional Commits (`fix:`, `feat:`, `feat!:` for a breaking change), see `CONTRIBUTING.md`.
