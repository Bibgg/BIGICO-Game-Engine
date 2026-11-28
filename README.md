# BIGICO Rap Universe

Fresh Android-first 3D rap-battle prototype. The active main-branch tree replaces the previous Godot prototype.

## v0.1 sample
- Babylon.js 3D arena with original procedural placeholder avatars and a crowd.
- Touch drag camera rotation and pinch zoom.
- Local rapper name, style and photo-preview customization.
- Demo battle rounds, turn switching, timer and local score.
- GitHub Actions tests and Android debug APK / release AAB build.

## Run
Node.js 20+: npm install, npm test, npm run dev.

## Android build
GitHub Actions generates the Capacitor Android project, syncs the web build and runs assembleDebug plus bundleRelease. The APK is for testing. The release AAB is unsigned and needs signing before Play Store upload.

## Not implemented yet
Real voice calls, matchmaking, referee moderation, audience rooms, voting, accounts, cloud photo storage and production-grade face fitting. Current battle controls are a local demo, not a live multiplayer call.

## Roadmap
1. Rigged original avatars and face fitting.
2. WebRTC / LiveKit audio battle rooms.
3. Matchmaking and synchronized referee rounds.
4. Live audience, cheering, voting and rankings.
5. Creator profiles and moderation.

Use only original assets or assets whose individual licenses allow the intended use.
