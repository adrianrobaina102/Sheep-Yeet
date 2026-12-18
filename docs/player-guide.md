# Manual Básico del Player — Sheep Yeet

## 1. Controles en Juego
- **`WASD` / Flechas / Stick Izquierdo:** Moverse (relativo a hacia dónde miras en primera persona).
- **`Ratón` / Stick Derecho:** Rotar cámara (horizontal en el cuerpo, vertical en la cámara entre `-80°` y `80°`).
- **`Espacio` / Botón Sur:** Saltar (solo cuando `GroundCheck` toca la capa `Ground`).
- **`Esc`:** Abrir/cerrar el menú de **Ajustes** (`Sensibilidad` e `Invertir Eje Y`).

---

## 2. Estructura del Objeto `Player` en Escena
- **`Player`** *(Layer: `Player`)*
  - `Rigidbody` *(Interpolate activo, Freeze Rotation X y Z)*
  - `PlayerInputReader` *(referencia a `Assets/InputSystem_Actions`)*
  - `PlayerMovement`
  - `PlayerJump` *(apunta a `GroundCheck` y Layer `Ground`)*
  - `PlayerLook` *(apunta a `Player` como `Player Body` y `Main Camera` como `Camera Transform`)*
  - `PlayerSetup` *(conecta `SO_PlayerMovement`, `SO_PlayerLook`, los scripts del Player y `SettingsMenuUI`)*
  - **`Main Camera`** *(hija de `Player` a la altura de los ojos)*
  - **`GroundCheck`** *(Empty hijo en los pies, `Y = -1`)*
- **Requisitos en la escena:**
  - Suelo con **Layer `Ground`** (para habilitar el salto en `PlayerJump`).
  - *(Opcional)* **`Canvas`** con `SettingsMenuUI` + `SettingsPanel` (`SensitivitySlider`, `SensitivityValue`, `InvertYToggle`) y un **`EventSystem`** en escena para el menú de pausa/ajustes con `Esc`. Si no se asigna en `PlayerSetup`, el jugador usa directamente los valores por defecto de `SO_PlayerLook`.

---

## 3. Configuración y Guardado (`ScriptableObjects` + JSON)
- **`Assets/_Project/ScriptableObjects/SO_PlayerMovement.asset`:**
  - Ajusta en vivo `MoveSpeed`, `Acceleration`, `Deceleration`, `TurnSpeed` y `JumpForce`.
- **`Assets/_Project/ScriptableObjects/SO_PlayerLook.asset`:**
  - Define los valores **por defecto** (`Sensitivity`, `MinPitch`, `MaxPitch`) cuando el jugador aún no tiene archivo guardado.
- **Guardado del usuario (`settings.json`):**
  - Al cambiar sensibilidad o `Invertir Eje Y` en el menú (`Esc`), se guarda automáticamente en `Application.persistentDataPath/settings.json` y se aplica en vivo sin reiniciar.
