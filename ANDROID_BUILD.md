# Build BIGICO for Android from a phone

The repository's GitHub Actions workflow exports a debug APK and a debug AAB.

1. Open the repository in GitHub on your phone.
2. Open **Actions** → **BIGICO Android Build**.
3. Tap **Run workflow** (or wait for a build after a relevant push to `main`).
4. Open the completed run and download the artifact named `BIGICO-Android-APK-and-AAB`.
5. Extract the ZIP. Install the APK on Android to test.

The AAB produced here is a **debug/test bundle**, not a production Play Store release. A release AAB must be signed with a private release keystore and configured signing credentials. Never commit the keystore or passwords to this repository.

This is an early Godot prototype build; online multiplayer, full editor tools, and touch controls are still under development.
