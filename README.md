# QAKit

QA-only Unity packages for staging builds. Each kit is its own UPM package in a subfolder.
All compile out when `PRODUCTION` or `QAKIT_DISABLED` is defined.

| Package | Folder |
|---|---|
| `com.qa.exceptionkit` | `ExceptionKit/` |
| `com.qa.loadtimekit` | `LoadTimeKit/` |
| `com.qa.perfkit` | `PerfKit/` |

## Install

Add to `Packages/manifest.json`. One repo tag covers all three packages; always pin a tag (`#1.1.1`), never
`main`. Use the https URL: the repo is public, so no SSH key or GitHub access is needed (`git@github.com:` URLs fail
with `Permission denied (publickey)` on machines without a GitHub SSH key).

```json
"com.qa.exceptionkit": "https://github.com/WolffunGame/QAKit.git?path=/ExceptionKit#1.1.1",
"com.qa.loadtimekit": "https://github.com/WolffunGame/QAKit.git?path=/LoadTimeKit#1.1.1",
"com.qa.perfkit": "https://github.com/WolffunGame/QAKit.git?path=/PerfKit#1.1.1"
```

Unity needs `git` on the PATH to resolve these URLs.

## Builds with code stripping

From 1.1.1 each kit ships `Runtime/link.xml` and `[assembly: AlwaysLinkAssembly]`, so IL2CPP builds with Managed
Stripping Level Medium / High keep it although no game code calls it. Earlier tags can lose ExceptionKit and PerfKit
under stripping without any build error.

PerfKit needs **Project Settings > Player > Frame Timing Stats** on for CPU/GPU times (otherwise `cpu/gpu=-1`).
