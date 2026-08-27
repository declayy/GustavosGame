import pathlib
import sqlite3
import subprocess
import sys
import tempfile
import unittest
from contextlib import closing

SCRIPT = pathlib.Path(__file__).resolve().parents[1] / "database_backup.py"


class BackupTests(unittest.TestCase):
    def run_tool(self, operation, source, destination):
        return subprocess.run([sys.executable, str(SCRIPT), operation, str(source), str(destination)], capture_output=True, text=True)

    def test_backup_includes_committed_wal_and_restore_creates_separate_database(self):
        with tempfile.TemporaryDirectory() as tmp:
            source = pathlib.Path(tmp) / "source.db"
            backup = pathlib.Path(tmp) / "snapshot.db"
            restored = pathlib.Path(tmp) / "restored.db"
            with closing(sqlite3.connect(source)) as conn:
                conn.execute("PRAGMA journal_mode=WAL")
                conn.execute("CREATE TABLE players (id TEXT PRIMARY KEY, token TEXT)")
                conn.execute("INSERT INTO players VALUES ('synthetic', 'preserve-me')")
                conn.commit()
                result = self.run_tool("backup", source, backup)
                self.assertEqual(0, result.returncode, result.stderr)
            result = self.run_tool("restore", backup, restored)
            self.assertEqual(0, result.returncode, result.stderr)
            with closing(sqlite3.connect(restored)) as conn:
                self.assertEqual([("synthetic", "preserve-me")], conn.execute("SELECT * FROM players").fetchall())

    def test_refuses_to_overwrite_database_or_same_source(self):
        with tempfile.TemporaryDirectory() as tmp:
            source = pathlib.Path(tmp) / "source.db"
            target = pathlib.Path(tmp) / "existing.db"
            with closing(sqlite3.connect(source)) as conn:
                conn.execute("CREATE TABLE sample (id INTEGER)")
            target.write_bytes(b"do not change")
            for operation in ("backup", "restore"):
                result = self.run_tool(operation, source, target)
                self.assertNotEqual(0, result.returncode)
                self.assertEqual(b"do not change", target.read_bytes())
                self.assertNotEqual(0, self.run_tool(operation, source, source).returncode)

    def test_missing_source_is_not_created(self):
        with tempfile.TemporaryDirectory() as tmp:
            source = pathlib.Path(tmp) / "missing.db"
            destination = pathlib.Path(tmp) / "backup.db"
            result = self.run_tool("backup", source, destination)
            self.assertNotEqual(0, result.returncode)
            self.assertFalse(source.exists())
            self.assertFalse(destination.exists())

    def test_invalid_source_leaves_no_destination_or_partial_file(self):
        with tempfile.TemporaryDirectory() as tmp:
            source = pathlib.Path(tmp) / "invalid.db"
            source.write_bytes(b"not a sqlite database")
            destination = pathlib.Path(tmp) / "backup.db"
            result = self.run_tool("restore", source, destination)
            self.assertNotEqual(0, result.returncode)
            self.assertEqual([source], list(pathlib.Path(tmp).iterdir()))


if __name__ == "__main__":
    unittest.main()
