# Sheep Yeet

Juego arcade 3D basado en físicas desarrollado en **Unity `6000.4.1f1`** donde tu objetivo es capturar, golpear y lanzar tantas ovejas como puedas dentro de tu corral en rondas frenéticas de **90 segundos**, mientras esquivas cabras molestas, aprovechas eventos aleatorios y compites contra bots o en multijugador local a pantalla partida.

---

## ¿De qué va el juego?

El rancho está lleno de ovejas con comportamientos distintos y cabras dispuestas a arruinarte la jugada. Cada entrega en tu corral suma puntos según el tipo de oveja:

- **Ovejas (`SheepType`):**
  - **Normal (`Normal`):** puntuación base, aparece por todo el mapa.
  - **Dorada (`Golden`):** vale **x4**, aparece en zonas elevadas y de difícil acceso (como el tejado del granero).
  - **Globo (`Balloon`):** más ligera y flotante al golpearla o lanzarla.
  - **Explosiva (`Explosive`):** pega pequeños saltos y puede detonar si la agitas demasiado.
  - **Rebotona (`Bouncy`):** rebota por la arena tras cualquier impacto o lanzamiento.
- **Cabras (`Goat`):**
  - **Cabra Embestidora al Jugador (`ChargePlayerGoat`):** te persigue y embiste para hacerte soltar la carga.
  - **Cabra Embestidora a Ovejas (`ChargeSheepGoat`):** dispersa las ovejas del corral y de la arena.
  - **Cabra Gritona (`ScreamerGoat`):** lanza berridos que desorientan e incomodan cerca de ella.
  - Meter una cabra en el corral **resta puntos**.
- **Armas cuerpo a cuerpo:** bate de béisbol, sartén y martillos de juguete (*incluyendo el martillo definitivo*) para mandar ovejas, cabras o rivales por los aires.

---

## Modos de Juego (`MatchMode`)

Desde el menú principal (`MainMenu.unity`) puedes alternar el modo activo antes de iniciar la partida:

| Modo | Descripción | Rivales / Equipos |
| --- | --- | --- |
| **Single Player** | 1 jugador humano en pantalla completa. | **J1** vs **BOT PACO** |
| **Co-op Split Screen** | 2 jugadores locales cooperando en el mismo equipo. | **Equipo (J1 + J2)** vs **Bots (BOT PACO + BOT PEPE)** |
| **Versus Split Screen** | Duelo local 1 vs 1 a pantalla partida. | **J1** vs **J2** (se permite robar del corral rival si está activo) |

### Bots con IA adaptativa
- **Ritmo dinámico (`BotPacingCalculator`):** la IA empieza tranquila y escala su velocidad e iniciativa en cuatro tramos según el tiempo restante de ronda.
- **Estado de pique / remontada:** si la ventaja del jugador es amplia o le golpeas/robas repetidamente, el bot prioriza coger un arma o ir directo a por ti.
- **Evasión de obstáculos y tiro:** comprueba si la trayectoria hacia el corral está despejada antes de lanzar y ajusta la fuerza a la distancia.
- **Bono de fuera de mapa:** si consigues echar al bot fuera de los límites de la arena, recibes **`+1.000.000 pts`** y el bot reaparece de nuevo.

---

## Cómo Jugar y Controles

### Controles por defecto (J1 — Teclado y Ratón)

> Los controles de interacción, lanzamiento y golpe se pueden reasignar desde **Ajustes** en el menú principal o en el menú de pausa (`UserSettings`).

| Acción | Tecla por defecto | Mando (Gamepad) |
| --- | --- | --- |
| Moverse | `W`, `A`, `S`, `D` | Stick izquierdo |
| Mirar / Apuntar | Ratón | Stick derecho |
| Saltar | `Espacio` | Botón Sur (`A` / `✕`) |
| Coger / Soltar suave (`Interact`) | `E` | Botón Oeste (`X` / `□`) |
| Cargar y lanzar (`DropThrow`) | Mantener y soltar `Q` | Gatillo izquierdo / Botón correspondiente |
| Golpear / Cargar golpe (`Attack`) | Mantener y soltar `Clic Izquierdo` | Gatillo derecho (`RT` / `R2`) |
| Pausa / Menú | `Esc` | `Start` |

- **Multijugador local automático:** en modos `CoopSplitScreen` y `VersusSplitScreen`, Unity asigna automáticamente **Teclado+Ratón al J1** y el **Mando al J2** (o dos mandos independientes si hay dos conectados).
- **Límites de la arena:** intentar escapar fuera de la valla exterior activa el castigo **`¿A dónde vas, listillo?`** (ralentización y controles invertidos brevemente).

---

## Eventos Aleatorios (`RanchArena`)

Durante la ronda van saltando eventos temporales con banner e indicación en pantalla:

- **Fiebre x2 + Turbo** — duplica la puntuación y acelera el ritmo.
- **Lluvia de Martillos** — caen martillos especiales en la arena.
- **Siesta General** — adormece temporalmente a animales/bots.
- **Flautista** — altera el movimiento del rebaño en torno a un foco.
- **Ovejas Pinball** — rebotes exagerados por todo el rancho.
- **Gravedad Lunar** — saltos y parábolas flotantes.
- **Controles Invertidos** — invierte brevemente los controles de movimiento.
- **Lluvia de Ovejas** — aparecen ovejas extra desde el cielo.

---

## Atajos de Desarrollador (`GameMode.Developer`)

Cuando `SO_RoundConfig` está en modo `Developer` (activo en builds de editor/desarrollo):

| Atajo | Función |
| --- | --- |
| `1` | Mostrar / ocultar la barra de ayuda dev |
| `+` / `-` | Sumar o restar `10 s` al cronómetro de ronda |
| `P` | Pausar / reanudar el cronómetro |
| `9` | Terminar la ronda inmediatamente |
| `F1` – `F8` | Lanzar un evento específico por índice |
| `R` | Lanzar un evento aleatorio |
| `0` | Detener el evento activo |

---

## Cómo ejecutar el proyecto

1. Clona el repositorio y ábrelo con **Unity `6000.4.1f1`** (Unity Hub detecta la versión automáticamente en `ProjectSettings/ProjectVersion.txt`).
2. Abre la escena inicial `Assets/Scenes/MainMenu.unity` y pulsa **Play** para elegir modo (`SinglePlayer`, `CoopSplitScreen` o `VersusSplitScreen`) y saltar a `RanchArena.unity`.
   - También puedes abrir directamente `Assets/Scenes/RanchArena.unity` o `Assets/Scenes/Game.unity` (sandbox/pruebas rápidas).
3. Para ejecutar los tests unitarios de dominio: en Unity abre *Window → General → Test Runner*, pestaña **EditMode** → *Run All*.

---

## Arquitectura y Estructura del Proyecto

El código propio vive íntegramente en `Assets/_Project/` siguiendo **Arquitectura Hexagonal + Pure DI** (los paquetes externos en `Assets/ThirdParty/` no se modifican):

- `Assets/_Project/Scripts/Architecture/` — C# puro (`No Engine References` en `.asmdef`): `Model/`, `Domain/`, `Operations/`, `Ports/`.
- `Assets/_Project/Scripts/Infrastructure/` — Adaptadores Unity (`Adapters/`), `Config/` (`ScriptableObjects`), utilidades comunes (`Common/`) y `Composition/GameBootstrapper.cs` como Composition Root único junto a `GameManager` y `BotCoordinator`.
- `Assets/_Project/Tests/EditMode/` — Suite de tests unitarios NUnit para `Model`, `Domain` y `Operations`.
- `Assets/Scenes/` — Escenas principales: `MainMenu.unity`, `RanchArena.unity` y `Game.unity`.
- `docs/` — Documentación viva ([roadmap](docs/agent/roadmap.md), [arquitectura](docs/agent/architecture.md), [diseño](docs/agent/game-design.md)), historial ([CHANGELOG.md](CHANGELOG.md)) y diagramas `.drawio` (`docs/diagrams/`).

---

## Próximos objetivos

- Evento de **OVNI** abduciendo ovejas durante la ronda.
- Nuevos escenarios y herramientas físicas adicionales (sin armas de fuego).
- Música de fondo con control de volumen en Ajustes y capturas/clips de gameplay.

---

## Releases

Consulta el detalle de cada hito en [CHANGELOG.md](CHANGELOG.md).
