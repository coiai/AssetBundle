# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Unity 6 (6000.0.31f1) project for testing and demonstrating AssetBundle build/load workflows. Includes the SD Unity-chan character asset pack with spring bone physics, facial animation, and toon shading.

## Build Commands (Unity Editor Menu)

AssetBundle builds are triggered from the Unity Editor menu — there is no CLI build command:

- **Assets > Build AssetBundles** — Build prefab/asset bundles with shader dependencies auto-collected into each bundle
- **Assets > Build AssetBundles (シェーダー別バンドル)** — Build with all shaders extracted into a shared `shaders` bundle
- **Assets > Build Scene AssetBundle** — Build scene bundles (scenes and non-scene assets are automatically separated)

Output directory: `Assets/AssetBundles/`

## Architecture

### AssetBundle Pipeline

Two core files drive the system:

- **`Assets/Editor/BuildAssetBundles.cs`** — Editor build scripts with 3 menu items. Automatically resolves shader (`.shader`, `.shadergraph`) and material (`.mat`) dependencies. Scenes and prefabs cannot coexist in the same bundle — the scene builder auto-separates them.
- **`Assets/AssetBundleLoader.cs`** — Runtime MonoBehaviour loader. `LoadAssetBundle()` loads prefab bundles; `LoadSceneFromBundle()` loads scene bundles. Supports optional `useShaderBundle` toggle to load the shared shader bundle first. All bundles are unloaded in `OnDestroy()`.

### Rendering

Uses **URP (Universal Render Pipeline)** with Unity Toon Shader. Platform-specific quality profiles in `Assets/Settings/`:
- `PC_RPAsset.asset` / `PC_Renderer.asset` — PC quality
- `Mobile_RPAsset.asset` / `Mobile_Renderer.asset` — Mobile quality

### UnityChan Character System (`Assets/UnityChan/`)

- **Spring bone physics** — `SpringManager` > `SpringBone` chain with `SpringCollider`, using Verlet integration (not Rigidbody)
- **Facial animation** — Blend shape morphs via `AutoBlinkforSD`, with `FaceAnimationPreviewer` for state machine control
- **Input** — `SDUnityChanInputReader` abstracts new Input System with legacy input fallback
- **UI** — UI Toolkit based, with `StyledUITemplate` ScriptableObjects for reusable stylesheet/template pairs

## Key Constraints

- Scene files (`.unity`) and prefabs **cannot** be in the same AssetBundle — use the appropriate build menu
- AssetBundle names are always lowercase in Unity
- The project uses the new Input System (`com.unity.inputsystem`) — legacy `Input.GetKey` calls are behind `#if !ENABLE_INPUT_SYSTEM` guards
- Documentation in `documents/` is written in Japanese
