# Manual Básico del Player — Sheep Yeet

## 1. Controles en Juego
- **`WASD` / Flechas / Stick Izquierdo:** Moverse (relativo a hacia dónde miras en primera persona).
- **`Ratón` / Stick Derecho:** Rotar cámara (horizontal en el cuerpo, vertical en la cámara entre `-80°` y `80°`).
- **`Espacio` / Botón Sur:** Saltar (solo cuando `GroundCheck` toca la capa `Ground`).
- **`E`** *(configurable en Ajustes)*: Coger o soltar suave un objeto con `Rigidbody` dentro del alcance (`Raycast` + respaldo `SphereCast` sobre `GrabbableLayer`).
- **`Q`** *(configurable en Ajustes)*: Mantener pulsado mientras llevas un objeto para cargar la barra oscilante (`ThrowChargeBar`) y soltar para **lanzarlo (*Yeet!*)**.
- **`Esc`:** Abrir/cerrar el menú de **Ajustes** (`Sensibilidad`, `Invertir Eje Y`, teclas `Coger` / `Soltar / Lanzar` y `Restablecer`).

---

## 2. Estructura del Objeto `Player` en Escena
- **`Player`** *(Layer: `Player`, `Rigidbody` con `Interpolate` y `FreezeRotation`)*
  - `PlayerInputReader` *(referencia a `Assets/InputSystem_Actions`)*
  - `PlayerMovement`
  - `PlayerJump` *(apunta a `GroundCheck` y Layer `Ground`)*
  - `PlayerLook` *(apunta a `Player` como `Player Body` y `Main Camera` como `Camera Transform`)*
  - `PlayerGrab` *(apunta a `Main Camera` como `Camera Transform` y `HoldPoint`)*
  - `PlayerSetup` *(conecta `SO_PlayerMovement`, `SO_PlayerLook`, `SO_PlayerGrab`, los scripts del Player, `SettingsMenuUI` y `ThrowChargeUI`)*
  - **`Main Camera`** *(hija de `Player` a la altura de los ojos)*
    - **`HoldPoint`** *(Empty hijo delante de la cámara, ej. `(0, -0.2, 2)`)*
  - **`GroundCheck`** *(Empty hijo en los pies, `Y = -1`)*
- **Requisitos en la escena:**
  - Suelo con **Layer `Ground`** (para habilitar el salto en `PlayerJump`).
  - Objetos agarrables (ej. ovejas) con **`Rigidbody`**, `Collider` y **Layer** marcada en `GrabbableLayer` (ej. `Sheep`).
  - *(Opcional)* **`Canvas` + `EventSystem`** con `SettingsMenuUI` (`SettingsPanel` con slider, valor numérico, `Invertir Eje Y`, botones de teclas y `Restablecer`) y `ThrowChargeUI` (`ThrowChargeBar`). Si no se asignan en `PlayerSetup`, el jugador usa los valores por defecto de los `ScriptableObjects`.

---

## 3. Configuración y Guardado (`ScriptableObjects` + JSON)
- **`Assets/_Project/ScriptableObjects/SO_PlayerMovement.asset`:**
  - Ajusta en vivo `MoveSpeed`, `Acceleration`, `Deceleration` y `JumpForce`.
- **`Assets/_Project/ScriptableObjects/SO_PlayerGrab.asset`:**
  - Ajusta en vivo `GrabDistance`, `GrabRadius` (margen de respaldo), `HoldSmoothSpeed`, `GrabbableLayer`, `MinThrowForce`, `MaxThrowForce`, `ChargeSpeed` y `UpwardThrowForce`.
- **`Assets/_Project/ScriptableObjects/SO_PlayerLook.asset`:**
  - Define los valores **por defecto** (`Sensitivity`, `MinPitch`, `MaxPitch`) cuando aún no existe archivo guardado.
- **Guardado del usuario (`settings.json`):**
  - Al cambiar sensibilidad, `Invertir Eje Y` o las teclas de `Coger` / `Soltar / Lanzar` en el menú (`Esc`), se guarda automáticamente en `Application.persistentDataPath/settings.json` y se aplica en vivo sin reiniciar.
