# Changelog

## [1.1.2] - 2026-12-14
- No code change: the version now follows the QAKit repo tag (1.1.2 adds FirebaseDebugKit).

## [1.1.1] - 2026-12-14
- `Runtime/link.xml` + `[assembly: AlwaysLinkAssembly]` keep the kit in IL2CPP builds with Managed Stripping Level
  Medium/High: no game code references it (it starts through `RuntimeInitializeOnLoadMethod`), so UnityLinker dropped it.
  `ignoreIfMissing` keeps PRODUCTION / QAKIT_DISABLED builds, where the assembly is compiled out, linking.

## [1.1.0] - 2026-11-06
- Docs only: README iOS section (Unity log output, `loadtime.jsonl` location, T0 = engine start so not comparable to Android).

## [1.0.2] - 2026-10-30
- `errorList` in the result: every distinct Error / Exception / Assert before Ready with `type`, `ms` since T0,
  `message` (≤ 600 chars), `stack` (≤ 800 chars) and `count`; at most 15 entries, the rest in `errorsDropped`.
- Errors are timed off the main thread with a Stopwatch (log callbacks run on any thread).
- `loadtime.jsonl` rotates at 2 MB instead of 256 KB so error-heavy launches do not reset the run counter.

## [1.0.0] - 2026-10-20
- Cold-boot timeline from Android process start (else engine start / Editor Play) to `MarkReady`.
- Own logcat tag `LoadTimeKit` (`RESULT` line + timeline), `loadtime.jsonl`, `Ready` / `Finished` events.
- Marks logged live for 20 s after Ready (focus loss from full-screen ads, game marks). Compiled out with
  `PRODUCTION` or `QAKIT_DISABLED`.
