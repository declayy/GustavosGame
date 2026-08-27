"""Consistent SQLite backup/restore into a NEW file, never an in-place restore.

Uses SQLite's backup API, including committed WAL data. Source opens read-only.
Keep snapshots outside the checkout and protect them as credentials/personal data.
"""
import argparse
import contextlib
import os
from pathlib import Path
import sqlite3
import sys
import tempfile


def copy_database(source: Path, destination: Path) -> None:
    source = source.resolve(strict=True)
    destination = destination.absolute()
    if destination.exists() or destination.is_symlink():
        raise FileExistsError(f"Refusing existing destination: {destination}")
    if not destination.parent.is_dir():
        raise FileNotFoundError("Destination directory must already exist")
    descriptor, temporary_name = tempfile.mkstemp(prefix=".sqlite-snapshot-", suffix=".db", dir=destination.parent)
    os.close(descriptor)
    temporary = Path(temporary_name)
    try:
        with contextlib.closing(sqlite3.connect(source.as_uri() + "?mode=ro", uri=True)) as original:
            with contextlib.closing(sqlite3.connect(temporary)) as snapshot:
                original.backup(snapshot)
                if snapshot.execute("PRAGMA integrity_check").fetchone() != ("ok",):
                    raise ValueError("SQLite integrity_check failed; destination not published")
        # Hard-link publishes atomically and refuses existing destinations on Windows and Unix.
        # Temp lives in the same directory/filesystem. Unsupported filesystems fail closed.
        with temporary.open("r+b") as output:
            os.fsync(output.fileno())
        os.link(temporary, destination)
    finally:
        temporary.unlink(missing_ok=True)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("operation", choices=("backup", "restore"))
    parser.add_argument("source", type=Path)
    parser.add_argument("destination", type=Path)
    args = parser.parse_args()
    try:
        copy_database(args.source, args.destination)
    except (OSError, sqlite3.Error, ValueError) as error:
        print(f"{args.operation} failed: {error}", file=sys.stderr)
        return 1
    print(f"Verified {args.operation}: {args.destination.absolute()}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
