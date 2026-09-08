# Git LFS & History Migration – Execution Plan (EXECUTED 2026-09-08)

Status: **EXECUTED on 2026-09-08**. History was rewritten and force-pushed to
origin; LFS objects (1282) uploaded. Pre-migration backup is preserved as the
remote branch `backup/pre-reset-20260902/master` (+ `backup/pre-reset-20260902/codex/…`)
and locally in `C:\Users\Gstv\AppData\Local\Temp\opencode\ggprep\gg-backup.{git,zip}`.

Execution proof (this run):

| Metric | Before | After |
| --- | --- | --- |
| git pack `.git/objects/pack` (gg-work) | 741.25 MiB | **1.33 MiB** (1 pack, 2896 objects, count 0) |
| LFS pointer files in history | 0 | 1282 |
| LFS object store `.git/lfs/objects` | 0 | ~1085 MB |
| content integrity `tier10.blend` | git blob `281244dd…` + SHA256 `645bcfa3…` | **identical after `lfs pull`** (manual blob-SHA1 and `Get-FileHash` match) |
| fresh clone (gg-verify) | – | `git status` clean |

The final migration commit (`.gitattributes` re-enabled, comment updated) is
`350a7ab`. The local `F:\GitHub\GustavosGame` master was reset to the
rewritten `origin/master`. The legacy linked worktrees
`F:\GitHub\GustavosGame-art-t1` / `F:\GitHub\GustavosGame-technical` still
carry the ORIGINAL history (pre-migration) and were NOT touched.

The steps below are the executed procedure.

## Why

The repository pack is ~741 MB (.git) holding ~859 MB raw binary content, all
REACHABLE (verified: `git fsck --full --unreachable` shows no dinner dregs).
Biggest tracked binary types: `.png` (1511), `.blend` (79, incl. the 18 MB
tier-1x source files), `.fbx` (66), `.glb`, plus historical junk that is still
in old commits: `.blend1` (29), `.pyc` (135), `.log` (2), `.db` (1).

An active LFS filter for already-tracked types without a migrate breaks
checkout/restore ("should have been pointers, but weren't"); therefore
`.gitattributes` currently filters only types with ZERO tracked files. This
document is the how-to for the full conversion.

## Deliverables after this runs

- pack (code/meta/text only): target < ~50 MB
- binaries: stored once in `.git/lfs/objects` (≈ original raw size), pushed to
  GitHub via the LFS API
- dead junk eliminated from history entirely

## Proven numbers (rig run 2026-09-08, disposable clone, no pushes)

| Metric | Before | After (incl. mandatory `git gc` post-migrate) |
| --- | --- | --- |
| git pack `.git/objects/pack` | 741 MB (2 packs) | **1.25 MB** (1 pack, 2889 objects) |
| commits | 8 (shallow-grafted) | 9 |
| tracked files | 3067 | 3067 |
| LFS pointer files in history | 0 | 1282 |
| LFS object store `.git/lfs/objects` | 0 | ~1085 MB (raw historical copies) |
| content integrity (`tier10.blend`) | baseline SHA256 `645BCFA3…` | identical post-`lfs pull` |
| fresh clone incl. `git lfs pull` | – | `git status` clean |

Local disk tradeoff: `.git` grows from ~741 MB (compressed pack) to ~1.09 GB
(uncompressed LFS store). The win is push size (~1.25 MB pack) and on-demand
clone (`GIT_LFS_SKIP_SMUDGE=1 git clone`; hydrate selectively with
`git lfs pull`).

## Rig (all disposable, nothing touches `F:\GitHub\GustavosGame` or origin)

All commands from a scratch dir, e.g. `C:\Users\Gstv\AppData\Local\Temp\opencode\ggprep`.

```powershell
$env:Path = [Environment]::GetEnvironmentVariable('Path','Machine') + ";" + [Environment]::GetEnvironmentVariable('Path','User')
$env:GIT_LFS_SKIP_SMUDGE = 1      # keep worktrees lean during the rig
New-Item -ItemType Directory -Force -Path "C:\Users\Gstv\AppData\Local\Temp\opencode\ggprep" | Out-Null
Set-Location "C:\Users\Gstv\AppData\Local\Temp\opencode\ggprep"
```

### 1. Backup (bare mirror, served copy; rollback source)

```powershell
git clone --mirror F:\GitHub\GustavosGame gg-backup.git
git -C gg-backup.git fsck --full            # expect: clean
```

Before destructive steps, compress the mirror to a safe location:

```powershell
Compress-Archive -Path gg-backup.git -DestinationPath gg-backup.zip
```

### 2. Working copy for the rewrite (FROM the backup, not origin)

```powershell
git clone gg-backup.git gg-work
Set-Location gg-work
```

### 3. Purge dead junk from all history (git-filter-repo)

```powershell
python -m pip install --quiet git-filter-repo
git filter-repo --path-glob '*.blend1' --path-glob '*.pyc' --path-glob '*.log' --path-glob '*.db' --invert-paths
git reflog expire --expire=now --all
git gc --prune=now --aggressive
```

(`--invert-paths` + globs deletes those paths from EVERY commit. `filter-repo`
adds `refs/original` cleanup automatically and resets `origin` – expected.)

### 4. LFS migration for surviving binaries

Re-enable the LFS filter in `.gitattributes` (add the binary lines back) and
migrate all refs:

```powershell
# edit .gitattributes: re-add, e.g.
# *.blend *.fbx *.glb *.png *.jpg *.jpeg *.webp *.gif *.tga filter=lfs diff=lfs merge=lfs -text
git lfs migrate info --everything              # estimate first
git lfs migrate import --include="*.blend,*.blend1,*.fbx,*.glb,*.png,*.jpg,*.jpeg,*.webp,*.gif,*.tga" --everything
git lfs install                                # never hurts
# MANDATORY after migrate: pack still holds the old 750 MB blobs until GC.
git reflog expire --expire=now --all
git gc --prune=now --aggressive
git add .
git commit --allow-empty -m "Assets: store binaries via Git LFS (history migration) [packed]"
```

Note: `--include` in step 4 does NOT bring back `.blend1` (already purged in
step 3). Keep the list identical to the current `.gitattributes` intent.

### 5. Verification

```powershell
git count-objects -vH                 # expect size-pack ~1.25 MiB after gc (fresh run: see Proven numbers)
git lfs ls-files --all | Measure-Object | Select -ExpandProperty Count   # pointers in history
# Fresh second clone to prove a collaborator experience:
git clone gg-work gg-verify
Set-Location gg-verify
git lfs install; git lfs pull
git status                            # clean
# spot-check content identity vs pre-migration (hash of a .blend or .png):
git show HEAD:art/production/tier010-v1/output/source/tier10.blend | git hash-object --stdin
```

Compare the hash to the pre-migration blob (recorded via
`git rev-parse HEAD:...path` before step 3).

### 6. Finalize (ONLY after explicit approval – force-push to origin)

```powershell
Set-Location C:\Users\Gstv\AppData\Local\Temp\opencode\ggprep\gg-work
git remote add origin https://github.com/declayy/GustavosGame.git
git push --force --all origin
git push --force --tags origin
git lfs push --all origin master
```

Coordination before pushing: origin currently has 8 commits on `master`; after
the rewrite history is NEW (older commits rewritten). Anyone with a clone must
re-clone or hard-reset to keep references consistent. Git LFS data counts
against the GitHub LFS quota for the account.

## Rollback

- Origin untouched until step 6. Rollback = discard `gg-work`; `gg-backup.git`
  / `gg-backup.zip` is the exact pre-migration history.
- The local `F:\GitHub\GustavosGame` working copy stays on the old history
  until the rewrite is pushed and the local remote update is approved.

## Follow-up after a successful push

- `git maintenance`/housekeeping commands are no longer needed locally.
- Move the phase plan forward: repo badge status, etc. (see Phase 0 checklist.)