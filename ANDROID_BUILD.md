# Build BIGICO for Android from a phone

The GitHub Actions workflow currently exports a debug APK.

1. Open the repository in GitHub on your phone.
2. Open **Actions** → **BIGICO Android Build**.
3. Tap **Run workflow** (or wait for a build after a relevant push to `main`).
4. Open the completed run and download the artifact named `BIGICO-Android-APK`.
5. Install the APK on Android to test.

The APK is a **debug/test build**, not a production Play Store release. A production release must be signed with a private release keystore and configured signing credentials. Never commit the keystore or passwords to this repository.

A separate AAB export still needs to be configured and verified; changing an APK filename to `.aab` does not create an Android App Bundle.

This is an early Godot prototype build. It includes a prototype touch joystick, camera drag and jump control; online multiplayer, the full visual editor, combat and production-ready game systems are not implemented yet.
