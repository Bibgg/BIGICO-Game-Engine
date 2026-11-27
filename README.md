# BIGICO Game Engine

A mobile-first 3D multiplayer action-survival game prototype built with Godot 4.

## Direction
- Original BIGICO game world (not a copy of another game's assets or branding)
- Third-person movement and camera
- Mobile hold-to-move joystick, right-side camera drag and jump control (prototype)
- Multiplayer-ready architecture (authoritative networking is the next milestone)
- Android-first performance target

## Current prototype
This repository starts with a small Godot 4 project and a playable 3D test arena. It is a foundation, not a finished online game or APK yet.

## Open in Godot
1. Install Godot 4.x (standard build) on a computer.
2. Import `project.godot`.
3. Open `scenes/main.tscn` and press Play.

## Roadmap
1. 3D arena, player movement and follow camera
2. Mobile touch HUD and headless scene smoke tests
3. Network session/lobby and server-authoritative player sync
4. Combat, pickups, safe-zone pressure and match loop
5. Android export and device testing

## Project layout
- `scenes/` game scenes
- `scripts/` gameplay scripts
- `assets/` original art/audio assets (add only assets you have rights to)
- `.github/workflows/` CI checks


## Creator tools and MCP
- Creator/editor plan: see [`EDITOR_ROADMAP.md`](EDITOR_ROADMAP.md).
- Local AI authoring bridge (MCP): see [`MCP_SETUP.md`](MCP_SETUP.md).
- MCP can inspect and safely create project scripts/scenes and run Godot headless validation on a machine where Godot is installed. It is a developer tool, not the game's online multiplayer server.

The visual all-in-one editor and production multiplayer server are planned stages; this repository is an early prototype.
