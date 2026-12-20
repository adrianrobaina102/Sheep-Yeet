# Manual de la Oveja — Sheep Yeet

## 1. Configuración Base (`SO_SheepConfig` y Subclases)
Todas las ovejas comparten la misma base (`SheepObject` + `SheepMovement`) y se configuran desde un único `ScriptableObject` en `Assets/_Project/ScriptableObjects/Sheep/`:

| Tipo | Config (`Create → Sheep Yeet → Config → ...`) | Script de Habilidad extra | Color / Visual | Valores clave recomendados |
| :--- | :--- | :--- | :--- | :--- |
| **Normal** | `Sheep` (`SO_SheepConfig`, `Type = Normal`) | Ninguno | Blanco crema (`SK_Sheep_cream`) | `Mass = 1.5`, `BasePoints = 100` |
| **Heavy** | `Sheep` (`SO_SheepConfig`, `Type = Heavy`) | Ninguno | Gris acero oscuro | `Mass = 15`, `BasePoints = 250` |
| **Explosive** | `Explosive Sheep` (`SO_ExplosiveSheep`) | `ExplosiveSheep` | Rojo / naranja vivo | `BasePoints = 200`, `ExplosionForce = 20`, `ExplosionRadius = 5`, `MinImpactSpeed = 5`, `AffectedLayers = Sheep` |
| **Balloon** | `Balloon Sheep` (`SO_BalloonSheep`) | `BalloonSheep` | Cian / rosa brillante | `BasePoints = 180`, `FloatAcceleration = 11.5`, `MaxRiseSpeed = 4`, `SpinTorque = 2` |
| **Bouncy** | `Bouncy Sheep` (`SO_BouncySheep`) | `BouncySheep` | Amarillo lima / verde neón (`M_Sheep_Bouncy`) | `BasePoints = 150`, `BouncyMaterial = PM_BouncySheep` (`Bounciness = 1`, `BounceCombine = Maximum`) |

> **Importante en todos los `SO_`:** marca **`Player Layer = Player`** y **`Ground Layer = Ground`** para que detecten al jugador y el suelo.

---

## 2. Montar los Prefabs (`Assets/_Project/Prefabs/Sheep/`)
Partiendo del prefab base **`SK_Sheep_cream`** (de `Assets/ThirdParty/UrsaAnimation/.../Prefabs_URP/`):
1. Cambia su **Layer** a **`Sheep`** *(acepta aplicar a todos los hijos)*.
2. En el **`Animator`**: desmarca **`Apply Root Motion`** *(también lo fuerza `SheepMovement` al arrancar)* y elimina cualquier `AnimationController` de demo.
3. Añade un **`BoxCollider`** o **`CapsuleCollider`** ajustado al cuerpo.
4. Añade **`SheepObject`** y **`SheepMovement`** *(añadirán el `Rigidbody` con `Interpolate = Interpolate`)*.
5. Arrastra el **`SO_*` correspondiente** tanto a `SheepObject.Config` como a `SheepMovement.Config`, y asigna el `Animator` en `SheepMovement`.
6. Si es una variante especial (**Explosive**, **Balloon** o **Bouncy**):
   - Añade su script (`ExplosiveSheep`, `BalloonSheep` o `BouncySheep`) y arrastra **el mismo `SO_*`** a su campo `Config`.
   - Asigna su material de color en el `SkinnedMeshRenderer` hijo (ej. `M_Sheep_Bouncy` para la elástica).
7. Guarda el prefab en `Assets/_Project/Prefabs/Sheep/` como `P_Sheep_Normal`, `P_Sheep_Heavy`, `P_Sheep_Explosive`, `P_Sheep_Balloon` o `P_Sheep_Bouncy`.

---

## 3. Comportamiento en Juego
- **Tranquila (*Wander*):** pasea (`walk_forward`) y descansa (`idle`) cada pocos segundos.
- **Huyendo (*Flee*):** si te acercas a menos de `FleeRadius`, corre en dirección contraria (`run_forward`) hasta alejarse con margen de tolerancia.
- **Cogida o lanzada (`E` / `Q`):** al cogerla se pausa su animación; al lanzarla rueda libremente en el aire, activa su `ISheepAbility.OnReleased()` (si tiene) y al volver a tocar el suelo se endereza sola (`RecoverUpright`).
