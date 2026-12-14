# Changelog

## [1.1.2] - 2026-12-14
- iOS QA builds (development build or `QAKIT_FORCE_ON`) set the Firebase debug-mode user defaults at
  `SubsystemRegistration`, before the game starts Firebase, and log `[FirebaseDebugKit] on ...`.
- Compiled out with `PRODUCTION` or `QAKIT_DISABLED`; the native file has the same define constraints.
- When off (iOS, neither development build nor `QAKIT_FORCE_ON`) it clears the two keys, so a QA build installed over
  an earlier one does not inherit debug mode.
- Not yet verified on a device.
