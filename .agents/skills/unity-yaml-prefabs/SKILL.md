---
name: unity-yaml-prefabs
description: >-
  Safe procedures for creating or editing Unity YAML files (.prefab, .asset,
  .unity, .mat, .meta) in Sheep Yeet without breaking scene references, bones,
  URP shaders, or ScriptableObject defaults.
---

# Safe Unity YAML & Prefab Editing — Sheep Yeet

Use this skill whenever generating, cloning, or editing `.prefab`, `.asset`, `.mat`, `.unity`, or `.meta` files from scripts or tools.

## 1. Encoding (Mandatory)
- **NEVER** use PowerShell `Set-Content -Encoding UTF8` on Unity YAML files (it writes a UTF-8 BOM `EF BB BF` that breaks `%YAML 1.1` parsing).
- **ALWAYS** write without BOM:
  `[System.IO.File]::WriteAllText($path, $text, (New-Object System.Text.UTF8Encoding($false)))`
- Verify after writing that the first 3 bytes are NOT `EF BB BF` and no `--- !u!` header is glued to the previous line.

## 2. Cloning ThirdParty Model Prefabs (`SK_Sheep_*`, `SK_Goat_*`)
- **NEVER** truncate a prefab at its demo `AnimationController` block with `Substring(0, $idx)`. Child bone `Transform` blocks appear after it and truncating breaks the skeleton (`Transform child can't be loaded`).
- **DO** remove ONLY that single YAML document using regex:
  `(?ms)^--- !u!114 &<DemoScriptFileID>\r?\n.*?(?=^--- !u!|\z)`
- Remove the demo component reference from the root `GameObject`'s `m_Component` list, set `m_Layer: 7` (`Sheep`), set `m_ApplyRootMotion: 0` on the `Animator`, and append new components (`BoxCollider`, `Rigidbody`, `SheepObject`, `SheepMovement`, `SheepAudio`, `AudioSource`, `TrailRenderer`, ability) at the end of the file.
- Keep existing `.prefab.meta` GUIDs intact so `Assets/Scenes/Game.unity` never loses `PrefabInstance` links.

## 3. ScriptableObjects & New Fields
- When adding a new `[SerializeField]` field to an existing `SO_*` script, Unity initializes it to `0` / `false` / `null` in already-saved `.asset` files.
- Always update all affected `.asset` files under `Assets/_Project/ScriptableObjects/` (or convert the setting to a code `const` if it should not be tuned per asset).

## 4. URP Materials & Shaders
- Built-In `Standard` materials from `ThirdParty/` packs appear pink in URP: convert `m_Shader` to URP Lit (`guid: 933532a4fcc9baf4fa0491de14d08ed7`) and copy `_MainTex`/`_Color` to `_BaseMap`/`_BaseColor`.
- `TrailRenderer` with `m_Materials: - {fileID: 0}` renders pink: assign `{fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}` (`Sprites-Default`) or a valid URP particle material.
- For Cartoon FX `.cfxrshader.meta` files, ensure `renderPipelineDetection: 2` (`ForceUniversalRenderPipeline`) and ask the user to **Reimport** `Shaders/` if needed.
