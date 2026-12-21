# Manual de Ovejas y Cabras — Sheep Yeet

> [!WARNING]
> **Estado actual de balanceo y ajustes:**
> - **Ajustadas (prácticamente definitivas):** Oveja **Normal** y Oveja **Explosiva**.
> - **Pendientes de ajustar:** Oveja **Rebotona (`Bouncy`)**, Oveja **Globo (`Balloon`)** y **todos los modelos de Cabras** (`ScreamerGoat`, `ChargePlayerGoat`, `ChargeSheepGoat`).

## 1. Configuración Base (`SO_SheepConfig` y Subclases)
Todas las ovejas y cabras comparten la misma base (`SheepObject` + `SheepMovement` + `SheepAudio`) y se configuran desde sus `ScriptableObjects` en `Assets/_Project/ScriptableObjects/Sheep/` (ovejas) y `Assets/_Project/ScriptableObjects/Goat/` (cabras):

| Tipo | Config (`Create → Sheep Yeet → Config → ...`) | Script de Habilidad extra | Visual / Modelo | Valores clave actuales |
| :--- | :--- | :--- | :--- | :--- |
| **Normal** *(Ajustada)* | `Sheep` (`SO_SheepConfig`, `Type = Normal`) | Ninguno | `SK_Sheep_cream` | `Mass = 1.5`, `BasePoints = 100` |
| **Heavy** | `Sheep` (`SO_SheepConfig`, `Type = Heavy`) | Ninguno | `M_Sheep_Heavy` (gris oscuro) | `Mass = 15`, `BasePoints = 250` |
| **Explosive** *(Ajustada)* | `Explosive Sheep` (`SO_ExplosiveSheep`) | `ExplosiveSheep` | `M_Sheep_Explosive` (rojo/naranja) | `BasePoints = 200`, `ExplosionForce = 30`, `ExplosionRadius = 9`, `MinImpactSpeed = 2.5`, `AffectedLayers = Sheep` |
| **Balloon** *(Pendiente)* | `Balloon Sheep` (`SO_BalloonSheep`) | `BalloonSheep` | `M_Sheep_Balloon` (morado/cian) | `BasePoints = 180`, `FloatAcceleration = 11.5`, `Min/MaxFloatDuration = 2–5s` |
| **Bouncy** *(Pendiente)* | `Bouncy Sheep` (`SO_BouncySheep`) | `BouncySheep` | `M_Sheep_Bouncy` | `BasePoints = 150`, `Min/MaxBounces = 2–5`, `RandomBounceForce = 5`, `PM_BouncySheep` (`0.85`) |
| **ScreamerGoat** *(Pendiente)* | `Screamer Goat` (`SO_Goat_Screamer`) | `ScreamerGoat` | `SK_Goat_white` (`P_Goat_Screamer`) | `BasePoints = 200`, `ScreamRadius = 8`, `ScreamCooldown = 18s`, `PanicDuration = 2.5s`, `AffectedSheepLayer = Sheep` |
| **ChargePlayerGoat** *(Pendiente)* | `Charging Goat` (`SO_Goat_ChargePlayer`) | `ChargingGoat` | `SK_Goat_dark` (`P_Goat_ChargePlayer`) | `BasePoints = 250`, `TargetLayer = Player`, `DetectRadius = 7`, `ChargeSpeed = 7`, `HitForce = 14` |
| **ChargeSheepGoat** *(Pendiente)* | `Charging Goat` (`SO_Goat_ChargeSheep`) | `ChargingGoat` | `SK_Goat_white` (`P_Goat_ChargeSheep`) | `BasePoints = 200`, `TargetLayer = Sheep`, `DetectRadius = 7`, `ChargeSpeed = 6.5`, `HitForce = 12` |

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

## 3. Comportamiento en Juego (Máquina de Estados)
- **Tranquila (`Idle`):** pasea (`walk_forward`) y descansa (`idle`) cada pocos segundos.
- **Huyendo (`Flee`):** si te acercas a menos de `FleeRadius` (o la asusta una `ScreamerGoat`), corre (`run_forward`) hasta alejarse con margen de tolerancia.
- **Cogida (`Held`):** bala al cogerla, patalea en brazos y si tardas más de `MaxHoldDuration` (`4.5s`) se escapa sola.
- **En el aire (`Airborne`) y Aturdida (`Stunned`):** al lanzarla activa su `ISheepAbility.OnReleased()`; al aterrizar queda aturdida `1.5s`, y si cae volcada espera `10s` antes de dar saltitos progresivos para enderezarse.
- **Entregada en el corral (`Delivered`):** desactiva sus habilidades (`OnDelivered()`), pasa a capa `Default` (ya no se puede volver a coger) y pasea tranquila sin huir.
