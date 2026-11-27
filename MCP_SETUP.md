# BIGICO Engine MCP

This MCP server exposes safe project-authoring tools to an MCP-compatible AI client. It can inspect the project, create scripts/scenes, and ask a locally installed Godot editor to validate the project.

**Important:** MCP is a development/creator interface. It is not the game's multiplayer networking server and does not run inside an Android APK. Multiplayer will be a separate game-server system.

## Install

From the repository root on a computer with Python 3.10+:

```bash
cd mcp-server
python -m pip install .
```

Set the project folder and launch:

```bash
BIGICO_PROJECT_PATH=/absolute/path/to/BIGICO-Game-Engine bigico-engine-mcp
```

If Godot is not on PATH, set `GODOT_BIN` to the Godot 4 executable.

## Tools exposed
- `project_info`
- `list_project_files`
- `read_project_text`
- `write_project_text` (requires explicit overwrite flag for existing files)
- `create_godot_script`
- `create_godot_scene`
- `validate_godot_project`

All file writes are restricted to the configured project directory. Keep the MCP server local and only connect trusted MCP clients.
