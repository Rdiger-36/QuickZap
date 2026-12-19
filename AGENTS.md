# QuickZap

Jellyfin plugin (.NET 10, Jellyfin 12.x) that sets a short HLS segment length for live TV streams, so clients start a channel sooner.

## Layout

| Path | Role |
|---|---|
| `Jellyfin.Plugin.QuickZap/Plugin.cs` | Plugin entry point, name, GUID and the configuration page. The GUID never changes: Jellyfin identifies the plugin by it. |
| `Jellyfin.Plugin.QuickZap/PluginServiceRegistrator.cs` | Registers `QuickZapStartupFilter` as an `IStartupFilter` in Jellyfin's DI container. |
| `Jellyfin.Plugin.QuickZap/QuickZapStartupFilter.cs` | Puts the middleware in front of the whole pipeline, before routing. |
| `Jellyfin.Plugin.QuickZap/QuickZapMiddleware.cs` | The actual work: adds `segmentLength` to HLS playlist requests of live TV. |
| `Jellyfin.Plugin.QuickZap/Configuration/` | `PluginConfiguration` and the embedded `configPage.html` for the dashboard. |
| `meta.json` | Plugin manifest shipped next to the DLL. `version` matches `AssemblyVersion` in the csproj. |
| `build.sh` | Build in a .NET SDK container; output in `dist/`. |
| `.github/` | Build and release workflow, release note categories, Dependabot, issue templates. `scripts/manifest.py` writes the plugin repository manifest attached to every release. |
| `OPEN.md` | Known gaps and unverified paths. |

## Invariants

- Live TV is recognised by a non-empty `LiveStreamId` query parameter on `/videos/{id}/(master|live|main).m3u8`. Every other request passes through untouched.
- The middleware must never break playback: any exception is logged and the request goes on unchanged.
- Jellyfin assemblies come from NuGet with `ExcludeAssets=runtime`; nothing of Jellyfin is shipped in the zip.
- Log lines start with `QuickZap:`.
- Jellyfin installs from `releases/latest/download/manifest.json`. Every release must attach a manifest that lists all earlier stable versions too, or they disappear from the catalog.
- **The version lives in two places:** `AssemblyVersion`/`FileVersion` in the csproj and `version` in `meta.json`. The workflow aborts when they differ, and when a tag `v<x.y.z>` does not belong to `<x.y.z>.0`. A release also updates `changelog` in `meta.json` and adds an entry to `CHANGELOG.md`.

## Coding rules

### Language

- All identifiers, code comments, doc comments, log messages, UI strings, commit messages and PR descriptions are written in English.

### Doc comments

- Every type and member gets an XML doc comment (`/// <summary>`) describing what it does.
- Go into depth where it matters: non obvious behaviour, Jellyfin quirks. Keep it to one line for self explanatory members. Document parameters and return values only where they add something the signature does not already say.
- Inline comments (`//`) only when the WHY is non obvious: a hidden constraint, a workaround, a subtle invariant. Never restate what the code does.

### Punctuation

Never use a dash as punctuation, neither the em dash nor the en dash nor a standalone hyphen. This covers UI strings, doc comments, inline comments, log messages, the README, commit messages and PR titles and descriptions. Rephrase, or use a comma, colon or full stop. Ranges are written with "to".

Not punctuation, and therefore allowed: hyphens inside compound words and flags (`-hls_time`), and the hyphen as a structural marker in bullet lists, YAML and `CHANGELOG.md`.

### Git

- Always create a new branch before making changes when the current branch is `main`.
- Name the branch after everything it ends up holding, not just its first commit. Rename it when the scope grows.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`). Commits carry the repository owner as the only author: no `Co-Authored-By` lines and no generated-by notes, in commits and in PR descriptions.
- Never open a pull request on your own. Commit, push, report the branch, and wait. A PR may only be created once the user has given an explicit go-ahead for that specific PR. A general permission is not a standing one; ask again for the next.
- Every pull request carries a label before it is merged, because the release notes are grouped by it: `enhancement`, `bug`, `deprecation`, `documentation` or `maintenance` (refactor, build, CI, dependencies, version bump). `ignore-for-release` leaves one out entirely. `breaking` goes on top whenever an existing installation can stop working the way it did, for example a setting that changes meaning. `CHANGELOG.md` says the same under its own `Breaking:` heading.

### Scope

- Changes to the configuration page, and larger changes that touch many references, must be discussed and approved before they are applied.

## Working on this repo

- Build with `./build.sh` (Docker, no local .NET) or `dotnet publish` with the .NET 10 SDK. There are no tests yet; keep new logic in small static methods so it can be tested once there are.
- Style: 4 space indent, file scoped namespaces, `var` where the type is obvious, nullable enabled.
- Check a change on a real Jellyfin with live TV: the Jellyfin log shows `QuickZap:` per channel start, and the FFmpeg command line shows `-hls_time` with the configured value.
