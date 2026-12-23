---
name: hexagonal-feature
description: >-
  Step-by-step workflow for implementing new gameplay features, sheep/goat
  variants, or systems in Sheep Yeet using Hexagonal Architecture, Pure DI,
  State/Strategy patterns, and EditMode tests.
---

# Hexagonal Feature Workflow — Sheep Yeet

Use this skill when designing or implementing any new gameplay system, animal variant, or UI flow in `Sheep Yeet`.

## 1. Layer Separation (`Assets/_Project/Scripts/`)
1. **`Architecture/` (`No Engine References` `.asmdef`):**
   - **NEVER** import `UnityEngine`, `UnityEngine.InputSystem`, or `TMPro`.
   - Put pure data structs/enums in `Model/`, business rules in `Domain/`, use-cases in `Operations/<Feature>/`, and interfaces in `Ports/`.
   - Use `event Action<T>` for decoupled notifications (Observer pattern).
2. **`Infrastructure/`:**
   - **Adapters (`Adapters/<Feature>/`):** thin `MonoBehaviour` wrappers reading Unity physics/input/UI and calling `Architecture/` operations.
   - **Configs (`Config/SO_*.cs`):** prefer **composition** over inheritance (`SO_SheepConfig` for shared movement/layers/audio; standalone `ScriptableObject` assets for variant-specific abilities).
   - **Composition Root (`Composition/GameBootstrapper.cs` / `PlayerSetup.cs`):** wire dependencies via `Initialize(...)` (Pure DI). **NEVER** use `static Instance` Singletons or `FindObjectOfType`.

## 2. Clean Code & Patterns Checklist
- Keep methods short (target ≤ 15–20 lines) with early returns.
- **Zero Duplication (DRY):** extract shared logic (`GroundChecker`, `VfxSpawner`, `ChargingTargetDetector`).
- **State Pattern:** keep `SheepMovement` as a lightweight coordinator delegating to `ISheepMovementState` classes in `Adapters/Sheep/States/`.
- **OCP (`ISheepAbility`):** implement `OnReleased()` and `OnDelivered()` so abilities automatically turn off when entering the corral.
- Use `LayerMask` and bitmasks instead of `CompareTag(...)`.

## 3. Step-by-Step Delivery Rhythm
1. **Design / Diagram first:** agree on the flow and update `docs/diagrams/architecture/*.drawio` or `docs/diagrams/gameplay-flow/*.drawio`.
2. **Core + Tests:** implement `Architecture/` classes and NUnit tests in `Assets/_Project/Tests/EditMode/`; verify tests pass before moving on.
3. **Adapters + Wiring:** implement `Infrastructure/` scripts in small steps, showing key code changes clearly.
4. **Scene / Prefabs:** wire in `Game.unity` or prefabs using `unity-yaml-prefabs` rules.
