from __future__ import annotations

import os
import subprocess
from pathlib import Path

from mcp.server.fastmcp import FastMCP

mcp = FastMCP("BIGICO Game Engine")
ROOT = Path(os.environ.get("BIGICO_PROJECT_PATH", ".")).expanduser().resolve()
MAX_TEXT_BYTES = 512_000


def project_path(relative: str) -> Path:
    candidate = (ROOT / relative).resolve()
    if candidate != ROOT and ROOT not in candidate.parents:
        raise ValueError("Path must stay inside the BIGICO project folder.")
    if relative.startswith("/") or "\\" in relative:
        raise ValueError("Use a relative project path.")
    return candidate


@mcp.tool()
def project_info() -> dict:
    """Return project path and basic Godot project metadata."""
    project = ROOT / "project.godot"
    return {
        "project_root": str(ROOT),
        "godot_project_exists": project.is_file(),
        "main_scene": "scenes/main.tscn",
        "mcp_server": "BIGICO Game Engine MCP",
    }


@mcp.tool()
def list_project_files(folder: str = "", limit: int = 200) -> list[str]:
    """List project files, excluding .git, .godot, and build output."""
    base = project_path(folder) if folder else ROOT
    if not base.is_dir():
        raise ValueError("Folder does not exist.")
    excluded = {".git", ".godot", "build", "dist"}
    result = []
    for path in sorted(base.rglob("*")):
        if any(part in excluded for part in path.relative_to(ROOT).parts):
            continue
        if path.is_file():
            result.append(path.relative_to(ROOT).as_posix())
            if len(result) >= max(1, min(limit, 500)):
                break
    return result


@mcp.tool()
def read_project_text(path: str) -> str:
    """Read a UTF-8 text file from the project; binary files are not supported."""
    target = project_path(path)
    if not target.is_file():
        raise ValueError("File does not exist.")
    data = target.read_bytes()
    if len(data) > MAX_TEXT_BYTES:
        raise ValueError("File is too large to read through this tool.")
    return data.decode("utf-8")


@mcp.tool()
def write_project_text(path: str, content: str, overwrite: bool = False) -> dict:
    """Create or update a UTF-8 project text file. Existing files require overwrite=true."""
    target = project_path(path)
    if len(content.encode("utf-8")) > MAX_TEXT_BYTES:
        raise ValueError("Content exceeds the 512 KB limit.")
    if target.exists() and not overwrite:
        raise FileExistsError("File already exists; set overwrite=true to replace it.")
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(content, encoding="utf-8")
    return {"written": path, "bytes": target.stat().st_size}


@mcp.tool()
def create_godot_script(path: str, source: str, overwrite: bool = False) -> dict:
    """Create a GDScript file under scripts/ or addons/."""
    if not path.endswith(".gd") or not (path.startswith("scripts/") or path.startswith("addons/")):
        raise ValueError("Script path must be a .gd file inside scripts/ or addons/.")
    return write_project_text(path, source, overwrite)


@mcp.tool()
def create_godot_scene(path: str, scene_text: str, overwrite: bool = False) -> dict:
    """Create a Godot .tscn scene under scenes/."""
    if not path.endswith(".tscn") or not path.startswith("scenes/"):
        raise ValueError("Scene path must be a .tscn file inside scenes/.")
    if not scene_text.startswith("[gd_scene"):
        raise ValueError("Scene text must begin with a [gd_scene] header.")
    return write_project_text(path, scene_text, overwrite)


@mcp.tool()
def validate_godot_project(timeout_seconds: int = 90) -> dict:
    """Run Godot headless editor validation if Godot is installed on this machine."""
    executable = os.environ.get("GODOT_BIN", "godot")
    try:
        result = subprocess.run(
            [executable, "--headless", "--editor", "--path", str(ROOT), "--quit"],
            capture_output=True, text=True, timeout=max(5, min(timeout_seconds, 180)),
        )
    except FileNotFoundError:
        return {"validated": False, "reason": "Godot executable not found; install Godot 4 and set GODOT_BIN if needed."}
    except subprocess.TimeoutExpired:
        return {"validated": False, "reason": "Godot validation timed out."}
    return {
        "validated": result.returncode == 0,
        "returncode": result.returncode,
        "stdout": result.stdout[-8000:],
        "stderr": result.stderr[-8000:],
    }


def main() -> None:
    mcp.run(transport="stdio")


if __name__ == "__main__":
    main()
