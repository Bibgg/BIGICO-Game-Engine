import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from bigico_engine_mcp import server


class ProjectPathTests(unittest.TestCase):
    def setUp(self):
        self.temp_dir = tempfile.TemporaryDirectory()
        self.original_root = server.ROOT
        server.ROOT = Path(self.temp_dir.name).resolve()

    def tearDown(self):
        server.ROOT = self.original_root
        self.temp_dir.cleanup()

    def test_allows_paths_inside_project(self):
        target = server.project_path("scripts/player.gd")
        self.assertEqual(target, server.ROOT / "scripts/player.gd")

    def test_rejects_parent_traversal(self):
        with self.assertRaises(ValueError):
            server.project_path("../outside.txt")

    def test_rejects_absolute_paths(self):
        with self.assertRaises(ValueError):
            server.project_path("/tmp/outside.txt")

    def test_rejects_windows_separators(self):
        with self.assertRaises(ValueError):
            server.project_path(r"scripts\\..\\outside.gd")


class ProjectWriteTests(ProjectPathTests):
    def test_write_requires_explicit_overwrite(self):
        server.write_project_text("notes.txt", "first")
        with self.assertRaises(FileExistsError):
            server.write_project_text("notes.txt", "second")
        self.assertEqual((server.ROOT / "notes.txt").read_text(), "first")

    def test_write_overwrite_replaces_file(self):
        server.write_project_text("notes.txt", "first")
        server.write_project_text("notes.txt", "second", overwrite=True)
        self.assertEqual((server.ROOT / "notes.txt").read_text(), "second")

    def test_rejects_oversized_content(self):
        with self.assertRaises(ValueError):
            server.write_project_text("large.txt", "x" * (server.MAX_TEXT_BYTES + 1))

    def test_script_creation_is_limited_to_allowed_folders(self):
        with self.assertRaises(ValueError):
            server.create_godot_script("scenes/unsafe.gd", "extends Node")
        result = server.create_godot_script("scripts/example.gd", "extends Node")
        self.assertEqual(result["written"], "scripts/example.gd")

    def test_scene_creation_checks_header_and_folder(self):
        with self.assertRaises(ValueError):
            server.create_godot_scene("scripts/not_a_scene.tscn", "[gd_scene]")
        with self.assertRaises(ValueError):
            server.create_godot_scene("scenes/bad.tscn", "not a scene")
        result = server.create_godot_scene("scenes/example.tscn", "[gd_scene format=3]")
        self.assertEqual(result["written"], "scenes/example.tscn")


class ValidationTests(ProjectPathTests):
    @patch("bigico_engine_mcp.server.subprocess.run")
    def test_validation_reports_successful_godot_run(self, run):
        run.return_value.returncode = 0
        run.return_value.stdout = "ok"
        run.return_value.stderr = ""
        result = server.validate_godot_project()
        self.assertTrue(result["validated"])
        self.assertEqual(result["returncode"], 0)

    @patch("bigico_engine_mcp.server.subprocess.run")
    def test_validation_reports_missing_godot(self, run):
        run.side_effect = FileNotFoundError
        result = server.validate_godot_project()
        self.assertFalse(result["validated"])
        self.assertIn("not found", result["reason"])


if __name__ == "__main__":
    unittest.main()
