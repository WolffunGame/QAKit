# Changelog

## [1.1.2] - 2026-12-14
- No code change: the version now follows the QAKit repo tag (1.1.2 adds FirebaseDebugKit).

## [1.1.1] - 2026-12-14
- `Runtime/link.xml` + `[assembly: AlwaysLinkAssembly]` keep the kit in IL2CPP builds with Managed Stripping Level
  Medium/High: no game code references it (it starts through `RuntimeInitializeOnLoadMethod`), so UnityLinker dropped it.
  `ignoreIfMissing` keeps PRODUCTION / QAKIT_DISABLED builds, where the assembly is compiled out, linking.

## [1.1.0] - 2026-11-06
- iOS: scripting define `QAKIT_FORCE_ON` switches the kit on without a flag file (QA builds only). README gets an iOS section.

## [1.0.0] - 2026-10-19
- Dormant exception capture switched by a flag file (adb / Testing Tools Box / Editor menu).
- Own logcat tag `ExceptionKit`, file log, `Captured` event. Compiled out with `PRODUCTION` or `QAKIT_DISABLED`.
