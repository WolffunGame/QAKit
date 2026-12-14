# QAKit

QA-only Unity packages for staging builds. Each kit is its own UPM package in a subfolder.
All compile out when `PRODUCTION` or `QAKIT_DISABLED` is defined.

| Package | Folder | What it does |
|---|---|---|
| `com.qa.exceptionkit` | `ExceptionKit/` | Exception capture to its own log tag |
| `com.qa.loadtimekit` | `LoadTimeKit/` | Cold-boot load time |
| `com.qa.perfkit` | `PerfKit/` | Frame-drop context |
| `com.qa.firebasedebugkit` | `FirebaseDebugKit/` | iOS only: Firebase debug mode in QA builds, so Testing Tools Box reads Analytics events (not yet verified on a device) |

**Integrating into a game? Start with [INTEGRATION.md](INTEGRATION.md)** (step-by-step guide for game devs, Vietnamese).

## Install

Add the packages you need to `Packages/manifest.json`. One repo tag covers all packages, and every package's version
equals the tag; always pin a tag (`#1.1.2`), never `main`. Use the https URL: the repo is public, so no SSH key or
GitHub access is needed (`git@github.com:` URLs fail with `Permission denied (publickey)` on machines without a GitHub
SSH key).

```json
"com.qa.exceptionkit": "https://github.com/WolffunGame/QAKit.git?path=/ExceptionKit#1.1.2",
"com.qa.loadtimekit": "https://github.com/WolffunGame/QAKit.git?path=/LoadTimeKit#1.1.2",
"com.qa.perfkit": "https://github.com/WolffunGame/QAKit.git?path=/PerfKit#1.1.2",
"com.qa.firebasedebugkit": "https://github.com/WolffunGame/QAKit.git?path=/FirebaseDebugKit#1.1.2"
```

Unity needs `git` on the PATH to resolve these URLs.

## Builds with code stripping

From 1.1.1 each kit ships `Runtime/link.xml` and `[assembly: AlwaysLinkAssembly]`, so IL2CPP builds with Managed
Stripping Level Medium / High keep it although no game code calls it. Earlier tags can lose ExceptionKit and PerfKit
under stripping without any build error.

PerfKit needs **Project Settings > Player > Frame Timing Stats** on for CPU/GPU times (otherwise `cpu/gpu=-1`).

FirebaseDebugKit: see `FirebaseDebugKit/README.md`. Delete the app before installing a store build on a test device
that ran a QA build, or Firebase debug mode stays on for it.
