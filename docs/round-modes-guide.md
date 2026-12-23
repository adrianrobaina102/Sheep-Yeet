# Guía de Modos de Ronda y Temporizador — Sheep Yeet

El modo de juego y la duración de la ronda se configuran desde el asset **`SO_RoundConfig`** (`Create → Sheep Yeet → Config → Round Config`) asignado en `GameBootstrapper`.

---

## 1. Modos Disponibles (`GameMode`)

| Modo | Tiempo | Puntuación / Corral | Controles Developer | Cuándo usarlo |
| :--- | :--- | :--- | :--- | :--- |
| **`Normal`** | Sí (`RoundDurationSeconds`) | Sí (`CorralZone` + `ScoreUI`) | Desactivados | Partida normal de juego y builds finales. |
| **`Developer`** | Sí (`RoundDurationSeconds`) | Sí (`CorralZone` + `ScoreUI`) | **Activados** *(solo en Unity Editor o Development Build)* | Pruebas rápidas de tiempo, fin de ronda y puntuación. |
| **`Sandbox`** | No *(oculto)* | No *(corral desactivado y HUD oculto)* | Desactivados | Probar físicas, ovejas y cabras libremente sin límite de tiempo. |

> **Seguridad en build final:** Si compilas el juego en modo *Release* (sin *Development Build*) habiendo dejado `Mode = Developer` por descuido, `SO_RoundConfig.EffectiveMode` lo convierte automáticamente en **`Normal`** para que ningún jugador pueda usar los atajos dev.

---

## 2. Qué Ocurre al Llegar a `00:00`
Cuando `RoundTimerOperation` llega a cero (o se fuerza el fin en modo `Developer`):
1. Se dispara el evento `OnRoundEnded`.
2. **`DeliverSheepOperation.Lock()`** bloquea el corral para que no sume ni reste más puntos.
3. Cada **`PlayerSetup`** suscrito desactiva los controles del jugador (`PlayerMovement`, `PlayerJump`, `PlayerLook`, `PlayerGrab`) y libera el ratón (`Cursor.visible = true`), dejando las ovejas moviéndose de fondo sin congelar el juego con `Time.timeScale`.

---

## 3. Controles del Modo `Developer` (`DevTimeControls`)
Solo funcionan cuando `EffectiveMode == GameMode.Developer` dentro del Editor o en *Development Build*:

- **`1`** *(fila superior o numpad)* → **Activa / oculta** la sección Developer (`[DEV]`) y habilita/deshabilita el resto de atajos.
- **`+`** *(tecla `+`/`=` o `+` del numpad)* → **Suma** `DevTimeStepSeconds` (`10s` por defecto).
- **`-`** *(guion o `-` del numpad)* → **Resta** `DevTimeStepSeconds` (`10s` por defecto).
- **`P`** → **Pausa / reanuda** únicamente el reloj de ronda (el jugador y las ovejas siguen activos).
- **`9`** *(fila superior o numpad)* → **Fuerza el fin de ronda** (`00:00`) al instante para probar el cierre de partida.
