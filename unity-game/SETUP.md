# Setting up the Unity project (stage 1)

The scripts in `Assets/BIGICO/Scripts` are ready, but this repo does not yet contain the Unity
project files (ProjectSettings, Packages, scenes). They have to be created once with the Unity Editor
on a computer. They have never been compiled or run yet, so expect small fixes on first open.

1. Install Unity Hub and a Unity 6 (6000.x) Editor with Android Build Support.
2. Create a new project with the **Universal 3D (URP)** template named `unity-game` inside this repo,
   or create it anywhere and copy `Assets/BIGICO` into it.
3. Scene objects to create:
   - **Ground**: a big Plane or Terrain with a collider.
   - **Player**: an empty object with `CharacterController`, `Health`, `PlayerController`, `PlayerCombat`.
     Child `CameraPivot` (empty) holding the `Main Camera`, and a child `Rifle` with `Weapon`
     (set its Aim Origin to the camera).
   - **Bot prefab**: a Capsule with `CharacterController`, `Health`, `BotAI`, and a child with `Weapon`.
   - **SafeZone**: empty object at the map center with `SafeZone` and a `LineRenderer`.
   - **GameManager**: empty object at the map center with `GameManager`; assign player, weapon, zone,
     bot prefab and the HUD texts.
   - **Canvas** (Screen Space - Overlay) with: `VirtualJoystick` (bottom-left), `LookPad` (transparent
     image over the right half), a Fire button with `HoldButton`, a Jump button (OnClick ->
     `PlayerController.QueueJump`), a Reload button (OnClick -> `Weapon.Reload`), and five Text objects.
   - Make sure the scene has an **EventSystem**.
   - Medkit and ammo boxes: a Cube with a trigger collider and `Pickup`.
4. Press Play. In the Editor you can also use WASD, Space, right mouse to look, left mouse to fire, R to
   reload (works only when the old Input Manager is enabled in Player Settings).
5. File > Build Profiles > Android > Build to make an APK.
