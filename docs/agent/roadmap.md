# GitFlow, Versionado y Roadmap — Sheep Yeet

## 1. Gestión de Ramas y Versiones con Git Tags (GitFlow)
- **`develop`:** Rama de trabajo diario para funcionalidades, refactorizaciones y pruebas.
- **`master`:** Rama estable de entrega. Solo recibe código terminado mediante *merge* desde `develop`.
- **Versionado Semántico (Tags):**
  - **`v1.0.0`** *(Objetivo inicial)*: Escena `Sandbox` jugable con jugador, oveja normal con físicas *ragdoll*, acción de lanzamiento/empuje y rayo abductor verde sumando puntos.
  - **`v2.0.0`**: Variantes de ovejas (`SheepType`) con su código de color, combos/bonus por distancia y rebote, temporizador de ronda y HUD.
  - **`v3.0.0`**: Granjero con `NavMeshAgent`, audio dinámico por velocidad, escenario `MainGame` *low-poly* vertical (molino, rampas, ventiladores, trampolines) y pulido final.

---

## 2. Estado Actual del Proyecto
- **Estado actual:** Prototipo jugable en `develop` (auditoría técnica completa resuelta + Tooltips en `SO_`) y release **`v0.0.7`** en `master` (historial detallado en [CHANGELOG.md](../../CHANGELOG.md)).
- **Siguiente plan en 2 bloques** *(vista gráfica para el equipo en [roadmap-blocks.png](../images/roadmap-blocks.png))*:
  - **Bloque A (Gameplay, Caos y Armas):** Sistema de Eventos Aleatorios (4 Buenos vs 4 Caos + OVNI), armas a distancia físicas curradas (sin armas de fuego: Soplador/Aspirador + Lanzador de bolas de goma) y balanceo/testeo técnico.
  - **Bloque B (Flujo, Mapas y Pulido):** Pantalla de Inicio (`MainMenu`), botón "Menú Principal" en Pausa y Fin de Ronda, Spawner/Respawn de ovejas y armas, música de fondo + control de volumen en Ajustes, mapas nuevos y testeo final.

---

## 3. Notas de Testeo y Ajustes Pendientes *(Para el Adri del futuro)*
1. **Cabra Embiste Jugador (`ChargePlayerGoat`):**
   - Ajustar fuerza de embestida y boost tras fallar tras últimas pruebas.
2. **Oveja Pesada (`Heavy`):**
   - Darle una mecánica extra divertida (por ejemplo mini temblor al caer fuerte; ya es inmune a cabezazos de `ChargeSheepGoat`).
3. **Cabra Embiste Ovejas (`ChargeSheepGoat`):**
   - Terminar de balancear ráfagas (`MaxBurstCharges`) y cooldown (`9s`).
4. **Ovejas `Bouncy` y `Balloon`:**
   - Ajuste fino de rebotes/fuerzas y del hinchado en `Root_joint`.
5. **Fin de Ronda (`RoundEndUI`):**
   - Ahora solo muestra el botón **Reiniciar**. En el futuro añadir desglose de puntos por tipo, medallas/récord y menú principal.
6. **Evento OVNI:**
   - Diseñar e implementar la aparición periódica del OVNI intentando abducir ovejas del corral.
7. **Armas Melee (`PlayerMelee` / `SO_MeleeWeapon`):**
   - Ajustar rotaciones de agarre por arma (`BaseballBat`, `FryingPan`, `ToyHammer`) y balance fino de durabilidad/fuerzas.
8. **Refactor de `GameBootstrapper` (Clean Code — futuro):**
   - Evitar que `GameBootstrapper` siga creciendo como `GameManager` cuando se añadan nuevos sistemas (como Eventos Aleatorios o el OVNI): que cada nuevo subsistema reciba sus dependencias una vez y gestione sus propias suscripciones.
9. **Sistema de Eventos Aleatorios (Implementado en `Game.unity` — 4 Buenos vs 3 Caos):**
   - Arquitectura según `docs/diagrams/architecture/events-uml.drawio` (`RandomEventOperation` + `RandomEventOperationTest`, `IGameEventEffect`, `RandomEventManager`, `SO_RandomEventsConfig`, `EventBannerUI` con subtítulo irónico y `DevEventControls`).
   - **4 Buenos:** *Fiebre x2 + Turbo*, *Lluvia de Armas*, *Siesta General* y *Flautista (Ovejas Seguidoras)*.
   - **3 Caos:** *Ovejas Pinball*, *Gravedad Lunar* y *Controles Invertidos* (pendiente decidir si añadir un 4.º evento de caos y llevar el prefab de eventos a `Carlos.unity`).
10. **Multijugador Local en Pantalla Dividida (2 Jugadores) *(Implementado en `v0.0.7`)*:**
    - Base completada (`SinglePlayer`, `CoopSplitScreen`, `VersusSplitScreen`, `SplitScreenCoordinator`, `CorralGroup` y `ResolveVersusWinnerOperation`).
    - Pendiente futuro: decidir regla de salida de ovejas del corral en `Versus` (si permitir robar ovejas ya entregadas del corral rival).
