---
name: gitflow-atomic-commits
description: >-
  GitFlow branching, atomic commit grouping, commit message conventions, and
  release tagging workflow for Sheep Yeet.
---

# GitFlow & Atomic Commits — Sheep Yeet

Use this skill whenever preparing commits, pushing changes, or closing a functional milestone in `Sheep Yeet`.

## 1. Branching & Releases
- **`develop`:** daily integration branch for features, refactors, assets, and docs.
- **`master`:** stable milestone releases only. When a functional milestone is complete, remind the user (Alert 5) to merge `develop` into `master` and tag `vX.Y.Z` before starting the next milestone.

## 2. Commit Message Rules
- **Language:** English, imperative mood, single direct line (no body/bullets).
- **NO Conventional Commit prefixes:** never use `feat:`, `fix:`, `refactor:`, `docs:`, etc.
  - Good: `Add ScreamerGoat behavior and SO_ScreamerGoat config`
  - Bad: `feat: add screamer goat`

## 3. Atomic Grouping (Never Mix Layers)
Always split uncommitted work into separate commits by concern:
1. **Code (`Assets/_Project/Scripts/`):** C# scripts and `.asmdef` changes.
2. **Tests (`Assets/_Project/Tests/`):** NUnit EditMode/PlayMode test files.
3. **Own Assets & Scene (`Assets/_Project/Prefabs/`, `ScriptableObjects/`, `Art/`, `Audio/`, `Assets/Scenes/Game.unity`):** prefabs, `.asset` configs, materials, audio, and scenes.
4. **ThirdParty & Package Settings (`Assets/ThirdParty/`, `Assets/Settings/`, `Assets/TextMesh Pro/`):** imported packs, URP asset tweaks, or shader importer settings.
5. **Documentation & Diagrams (`docs/`):** `.md` guides and `.drawio` diagrams.

## 4. Files to Exclude
- **NEVER** stage or commit `Assets/_Recovery/` or `Assets/_Recovery.meta` (Unity temporary recovery files).
- Avoid staging accidental dirty `.meta` files inside `Assets/ThirdParty/` unless intentionally updated (e.g., URP shader importer settings).
