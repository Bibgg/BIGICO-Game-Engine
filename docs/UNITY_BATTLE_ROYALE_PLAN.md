# BIGICO Battle Royale (Unity) - Plan

This branch (`unity-battle-royale`) starts a new 3D mobile battle royale game in Unity.
The old Babylon.js rap-battle demo stays untouched on `main`.

All maps, weapons, characters and names must be original (or have licenses that allow use).
No names, art or sounds from Free Fire, PUBG, Call of Duty or any other game.

## Why Unity
- Made for mobile: small APK, runs on mid-range and low-end phones.
- URP (Universal Render Pipeline) is the mobile graphics path in Unity 6.
- Unity has first-party multiplayer pieces (netcode, matchmaking, voice).
- Unreal looks more realistic but makes very large APKs and needs strong phones.

## What the research says
- Unity's competitive-games guide recommends a client-server design with a dedicated server
  that owns the game state, using Netcode for Entities (`com.unity.netcode`) with Unity Transport,
  plus the Multiplayer Services SDK for sessions and matchmaking.
  Source: https://docs.unity.com/en-us/multiplayer/game-types/competitive-games
- Unity's mobile multiplayer stack article: Relay suits small co-op games (about 2-12 players, little
  cheat protection). Dedicated game servers suit larger and competitive games and give better cheat
  protection. Matchmaking is common for shooters. Vivox gives voice and text chat.
  Source: https://unity.com/en/blog/games/mobile-multiplayer-101-your-ideal-tech-stack
- Unity's mobile optimization page names GPU Resident Drawer, GPU Occlusion Culling and STP as Unity 6
  tools for mobile, but gives no exact settings. Graphics numbers below are starting points and must be
  tuned on real phones.
  Source: https://unity.com/de/resources/mobile-game-optimization-in-unity-6

The research did not give a safe player count for a mobile battle royale. We will measure it.

## Stages
1. **Offline prototype (this branch now).** One island, touch controls, one rifle, bots,
   shrinking safe zone, medkits and ammo. Scripts are in `unity-game/Assets/BIGICO/Scripts`.
2. **Look and feel.** URP lighting, low-poly-to-semi-real original models, humanoid animations,
   gun and footstep sounds, hit effects, menus.
3. **Battle royale loop.** Plane/parachute drop, loot spread over the map, more weapons, vehicles later.
4. **Online.** Dedicated server, Netcode, lobby and matchmaking. Start with 10-20 players, then raise.
5. **Live game.** Accounts, ranks, skins, voice chat, anti-cheat, store listing.

## Mobile graphics starting points (tune on device)
- Target 30 fps first, 60 fps later on good phones.
- URP, one directional light, shadows only near the player, baked lighting for the map.
- Keep draw calls low: static batching for the map, shared materials, texture atlases.
- Use LOD for characters and far objects, and an occlusion-friendly map layout.

## Not done yet / needs a human decision
- The Unity project files (ProjectSettings, Packages, scenes) do not exist yet. They must be created
  with the Unity Editor on a computer. See `unity-game/SETUP.md`.
- Android build in GitHub Actions needs a Unity license stored as a repository secret.
- Server hosting cost for stage 4.
