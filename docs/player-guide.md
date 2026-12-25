# Manual Básico del Player — Sheep Yeet

## 1. Controles en Juego (PC y Mando)
- **`WASD` / Flechas / Stick Izquierdo:** Moverse (relativo a hacia dónde miras en primera persona).
- **`Ratón` / Stick Derecho:** Rotar cámara (horizontal en el cuerpo, vertical en la cámara entre `-80°` y `80°`).
- **`Espacio` / `A` (Cruz):** Saltar (solo cuando `GroundCheck` toca la capa `Ground`).
- **`E` / `X` (Cuadrado)** *(reasignable en PC)*: Coger o soltar suave una oveja, cabra o arma melee dentro del alcance. Si llevas un arma melee y coges una oveja, el arma se suelta automáticamente.
- **`Q` / `RT` (R2)** *(reasignable en PC)*:
  - Con oveja/cabra: mantener pulsado para cargar la barra oscilante (`ThrowChargeBar`) y soltar para **lanzarla (*Yeet!*)**.
  - Con arma melee: soltar el arma al suelo.
- **`Clic Izq` / `RB` (R1)** *(reasignable en PC)*: Mantener pulsado con un arma melee equipada para cargar fuerza (`minForce` → `maxForce` en `ThrowChargeBar`) y soltar para **golpear**.
- **`Esc` / `Start` (Menu):** Abrir/cerrar el **Menú de Pausa** (`Continuar`, `Ajustes`, `Salir`), congelando la partida con `Time.timeScale = 0`. Con `B / Círculo` vuelves atrás en los menús.

---

## 2. Sistema de Armas Melee (`PlayerMelee`)
- **4 armas disponibles:** `ToyHammer` (`10` usos), `BaseballBat` (`6` usos), `FryingPan` (`6` usos) y `ToyHammerUltimate` (`3` usos).
- **Durabilidad:** solo se descuenta 1 uso al **impactar** a una oveja o cabra (fallar al aire no gasta). Si sueltas un arma y la recoges después, conserva sus usos restantes.
- **Modos `Developer` y `Sandbox`:** las armas tienen usos infinitos (`∞`).
- **HUD (`WeaponDurabilityUI`):** muestra abajo a la derecha el arma equipada y usos restantes en **verde** (`> 50%`), **amarillo** (`25–50%`) o **rojo** (`<= 25%`).

---

## 3. Estructura del Objeto `Player` en Escena
- **`Player` / `Player2`** *(Layer `8: Player`, `Rigidbody` con `Interpolate` y `FreezeRotation`)*
  - `PlayerInput` *(aislado por dispositivo mediante `Assets/InputSystem_Actions`)*
  - `PlayerInputReader`
  - `PlayerMovement` / `PlayerJump` / `PlayerLook` / `PlayerGrab` / `PlayerMelee`
  - `PlayerSetup` *(Pure DI: inyecta `SO_PlayerMovement`, `SO_PlayerLook`, `SO_PlayerGrab`, HUD propio y configura cámara/dispositivo en Split-Screen)*
  - **`Main Camera`** *(con `HoldPoint` y `WeaponHoldPoint` como hijos)*
  - **`GroundCheck`** *(Empty hijo en los pies, `Y = -1`)*

---

## 4. Configuración y Guardado (`ScriptableObjects` + JSON)
- **`SO_PlayerMovement`:** `MoveSpeed`, `Acceleration`, `Deceleration`, `JumpForce`.
- **`SO_PlayerGrab`:** `GrabDistance`, `GrabRadius`, `HoldSmoothSpeed`, `GrabbableLayer` (`Weapon + Sheet + Goat`), `MinThrowForce`, `MaxThrowForce`, `ChargeSpeed`, `UpwardThrowForce`.
- **`SO_PlayerLook`:** valores por defecto (`Sensitivity`, `MinPitch`, `MaxPitch`).
- **`SO_MeleeWeapon`:** `MinForce`, `MaxForce`, `ChargeSpeed`, `UpwardForce`, `Range`, `HitRadius`, `Cooldown`, `MaxDurability`, `HitLayerMask`, `SwingClip`, `HitClip`, `HitVfxPrefab`, `HitVfxScale`.
- **Guardado (`settings.json`):** guarda sensibilidad, `Invertir Eje Y` y teclas `Coger`, `Soltar / Lanzar` y `Golpear Melee` (acepta ratón y teclado) en `Application.persistentDataPath/settings.json`.
