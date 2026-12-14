# QA FirebaseDebugKit

Turns Firebase debug logging on in **iOS** QA builds, so Testing Tools Box (DebugView, build mode) can read the
Analytics events from the device log, the way it does on Android.

On Android the tool switches Firebase debug mode on through adb (`debug.firebase.analytics.app`), so this kit does
nothing there. On iOS nothing can be switched from the computer, and Firebase's own switch, the launch argument
`-FIRDebugEnabled`, only works when the app is started from Xcode. This kit sets the same switch inside the build.

## Install

```json
"com.qa.firebasedebugkit": "https://github.com/WolffunGame/QAKit.git?path=/FirebaseDebugKit#1.1.2"
```

Nothing to call from game code. The game needs no reference to this package, and the package none to Firebase.

## When it is on

| Build | Kit |
|---|---|
| iOS, **Development Build** ticked | on |
| iOS, scripting define `QAKIT_FORCE_ON` (a QA build that is not a development build, e.g. TestFlight) | on |
| iOS, neither | off: clears the two keys (an earlier QA build may have set them), logs one `off` line |
| `PRODUCTION` or `QAKIT_DISABLED` defined | compiled out, native file not built |
| Android, Editor | does nothing |

When on, at `SubsystemRegistration` (before any scene, so before the game creates its `FirebaseApp`) it writes `true`
to the user defaults `/google/firebase/debug_mode` and `/google/measurement/debug_mode`, then logs:

```
[FirebaseDebugKit] on reason=development_build keys=/google/firebase/debug_mode,/google/measurement/debug_mode
```

## Check it on a device

1. Install the build, plug the iPhone into the PC with Testing Tools Box, tap **Trust**.
2. Open the game, then in Logcat look for the `[FirebaseDebugKit] on ...` line.
3. Play a little: `Logging event: origin, name, params: ...` lines should follow. If they do not, close the game fully
   and open it again (Firebase may have read the switch before the kit wrote it).
4. Save the log and send it to the Testing Tools Box maintainers: the iOS line format is not verified on a real device yet.

## Unverified

- That Firebase iOS reads these two keys at start (they are what `-FIRDebugEnabled` is believed to persist).
- That Firebase's debug lines reach the device log the PC reads.

## Switching it off on a device

The keys stay in the app's preferences until the app is deleted or a QA build with the kit off clears them. A store
build (`PRODUCTION`) has no kit, so one installed over a QA build keeps Firebase debug mode on for that device. Delete
the app before installing a store build on a test device. Debug mode
also sends that device's events to the Firebase console's DebugView.
