# Guía de Modos de Ronda y Temporizador — Sheep Yeet

El modo de juego, el formato de jugadores (`SinglePlayer` / `Split-Screen`) y la duración de la ronda se configuran desde el asset **`SO_RoundConfig`** (`Create → Sheep Yeet → Config → Round Config`) asignado en `GameBootstrapper`.

---

## 1. Modos de Partida (`MatchMode`)

| Modo | Jugadores | Pantalla | Corral y Puntuación |
| :--- | :--- | :--- | :--- |
| **`SinglePlayer`** | 1 (`Player`) | Pantalla completa (`Teclado+Ratón` o `Mando`) | 1 corral compartido. |
| **`CoopSplitScreen`** | 2 (`Player` + `Player2`) | Dividida vertical (`P1` izq: `Teclado+Ratón` / `Mando 1`; `P2` der: `Mando` / `Mando 2`) | 1 corral y marcador compartido. |
| **`VersusSplitScreen`** *(Fase 3)* | 2 (`Player` + `Player2`) | Dividida vertical | 2 corrales rivales (`P1` vs `P2`), gana quien más puntos sume. |

---

## 2. Modos de Ronda (`GameMode`)

| Modo | Tiempo | Puntuación / Corral | Durabilidad Melee | Controles Developer | Cuándo usarlo |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`Normal`** | Sí (`RoundDurationSeconds`) | Sí (`CorralZone` + `ScoreUI`) | Limitada (`3–10` usos) | Desactivados | Partida normal de juego y builds finales. |
| **`Developer`** | Sí (`RoundDurationSeconds`) | Sí (`CorralZone` + `ScoreUI`) | **Infinita (`∞`)** | **Activados** *(solo en Editor / Development Build)* | Pruebas rápidas de tiempo, fin de ronda, armas y puntuación. |
| **`Sandbox`** | No *(oculto)* | No *(corral desactivado y HUD oculto)* | **Infinita (`∞`)** | Desactivados | Probar físicas, ovejas, cabras y armas libremente sin límite de tiempo. |

> **Seguridad en build final:** Si compilas el juego en modo *Release* (sin *Development Build*) habiendo dejado `Mode = Developer` por descuido, `SO_RoundConfig.EffectiveMode` lo convierte automáticamente en **`Normal`** para que ningún jugador pueda usar los atajos dev.

---

## 3. Qué Ocurre al Llegar a `00:00`
Cuando `RoundTimerOperation` llega a cero (o se fuerza el fin en modo `Developer`):
1. Se dispara el evento `OnRoundEnded`.
2. **`DeliverSheepOperation.Lock()`** bloquea el corral para que no sume ni reste más puntos.
3. Cada **`PlayerSetup`** suscrito desactiva los controles del jugador (`PlayerMovement`, `PlayerJump`, `PlayerLook`, `PlayerGrab`, `PlayerMelee`), impide abrir la pausa y libera el ratón (`Cursor.visible = true`), mostrando **`RoundEndPanel`** con la puntuación final y el botón **Reiniciar**.

---

## 4. Controles del Modo `Developer` (`DevTimeControls`)
Solo funcionan cuando `EffectiveMode == GameMode.Developer` dentro del Editor o en *Development Build*:

- **`1`** *(fila superior o numpad)* → **Activa / oculta** la sección Developer (`[DEV]`) y habilita/deshabilita el resto de atajos.
- **`+`** *(tecla `+`/`=` o `+` del numpad)* → **Suma** `DevTimeStepSeconds` (`10s` por defecto).
- **`-`** *(guion o `-` del numpad)* → **Resta** `DevTimeStepSeconds` (`10s` por defecto).
- **`P`** → **Pausa / reanuda** únicamente el reloj de ronda (el jugador y las ovejas siguen activos).
- **`9`** *(fila superior o numpad)* → **Fuerza el fin de ronda** (`00:00`) al instante para probar el cierre de partida.
