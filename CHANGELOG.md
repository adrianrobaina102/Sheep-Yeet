# Changelog — Sheep Yeet

Registro de hitos y versiones etiquetadas en `master`.

## [v0.0.5] — 2026-12-25
### Modos de Juego, Temporizador y Fin de Ronda
- Temporizador de ronda (`RoundTimerOperation`) y `SO_RoundConfig` con modos **`Normal`**, **`Developer`** y **`Sandbox`**.
- Controles de desarrollador (`DevTimeControls`): ocultar overlay (`1`), sumar/restar tiempo (`+`/`-`), pausar (`P`) y finalizar ronda (`9`).
- Bloqueo de gameplay al terminar la ronda y pantalla `RoundEndUI` (`RoundEndPanel`) con puntuación final y botón **Reiniciar**.

### Pausa, Ajustes PC/Mando y Navegación UI
- Menú de pausa (`PauseMenuUI`) con `Escape` / `Start` (congela con `Time.timeScale = 0f`), botones **Continuar**, **Ajustes** y **Salir**.
- Pestañas **PC** (controles editables + reasignación de tecla/ratón para **Golpear Melee**) y **Mando** (solo lectura con detección en vivo de `Gamepad.current`).
- Navegación completa en menús con mando y teclado (`EventSystem` focus + `B / Círculo` para volver).

### Sistema de Armas Melee y Penalización de Cabras
- Arquitectura Hexagonal (`WeaponData`, `MeleeSwingOperation` + tests EditMode) y adaptadores (`SO_MeleeWeapon`, `MeleeWeaponObject`, `PlayerMelee`).
- **4 armas recogibles:** `ToyHammer` (`10` usos), `BaseballBat` (`6` usos), `FryingPan` (`6` usos) y `ToyHammerUltimate` (`3` usos).
- Slider de carga (`minForce` → `maxForce` con `Clamp01`) reutilizando `ThrowChargeUI` e inclinación visual al cargar.
- Durabilidad por impacto (no gasta al fallar), memoria de usos al soltar/recoger, usos infinitos (`∞`) en `Developer`/`Sandbox` y HUD `WeaponDurabilityUI` con código de colores.
- Efectos visuales *Cartoon FX* (`CFXR Hit D 3D (Yellow)` / `CFXR2 WW Explosion`) y 5 sonidos propios (`SFX_Melee_*`).
- **Layer `Goat` (9):** las cabras se pueden coger y golpear, pero restan puntos al entrar al corral (permitiendo puntuación negativa) y los devuelven al sacarlas.

---

## [v0.0.3] — Variantes de Ovejas, Cabras y Audio Base
- Máquina de estados de ovejas (`SheepMovement` + `ISheepMovementState`), recuperación tras volcar y desactivación de habilidades al entregar.
- **3 variantes de cabras:** `ScreamerGoat`, `ChargeSheepGoat` y `ChargePlayerGoat` con detector de objetivos y etiquetas de prueba.
- Composición en `ScriptableObjects` de ovejas/cabras, optimizaciones URP, salida del corral reversible (`CorralZone.Undo`) y primeros SFX (`SFX_Corral_Deliver`, `SFX_Goat_Hit`).

---

## [v0.0.1] — Prototipo Base
- Movimiento y cámara en 1ª persona (`PlayerMovement`, `PlayerJump`, `PlayerLook`), agarre y lanzamiento con carga (`PlayerGrab`, `ThrowChargeUI`) y soporte inicial de mando Xbox.
- Oveja base, corral con puntuación (`DeliverSheepOperation`, `ScoreUI`) y menú inicial de ajustes con persistencia JSON.
