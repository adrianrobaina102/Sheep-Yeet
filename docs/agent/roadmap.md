# GitFlow, Versionado y Roadmap — Sheep Yeet

## 1. Gestión de Ramas y Versiones con Git Tags (GitFlow)
- **`develop`:** Rama de trabajo diario para funcionalidades, refactorizaciones y pruebas.
- **`master`:** Rama estable de entrega. Solo recibe código terminado mediante *merge* desde `develop` con tag semántico (`v0.0.X`).

---

## 2. Estado Actual del Proyecto
- **Estado actual:** Prototipo jugable en `develop` y release **`v0.0.19`** en `master` (historial detallado en [CHANGELOG.md](../../CHANGELOG.md)).
- **Sistemas implementados:**
  - Arquitectura Hexagonal + Pure DI (`GameBootstrapper`, `GameManager`, `BotCoordinator`).
  - Flujo completo `MainMenu.unity` → `RanchArena.unity` (y escena de pruebas `Game.unity`) con pausa, ajustes persistentes (`UserSettings`), pantalla final comparativa y top récords (`records.json`).
  - Variantes de ovejas (`Normal`, `Golden`, `Balloon`, `Explosive`, `Bouncy`) y cabras (`ChargePlayerGoat`, `ChargeSheepGoat`, `ScreamerGoat`).
  - Bots competitivos (`BotFarmerAI` + `BotPacingCalculator`: `BOT PACO` y `BOT PEPE`) con defensa del corral, expulsión/sabotaje con cabras, evasión entre actores y uso de armas cuerpo a cuerpo.
  - Multijugador local en pantalla partida (`SinglePlayer`, `CoopSplitScreen`, `VersusSplitScreen`), eventos aleatorios (`RanchArena`) y sabotaje con oveja explosiva en corral rival.

---

## 3. Tareas y Mejoras Futuras
1. **Evento OVNI:** aparición periódica del platillo volante (`UFO_Battleship`) abduciendo ovejas de la arena o corrales.
2. **Nuevos mapas y armas físicas:** escenarios adicionales más allá de `RanchArena` y posibles herramientas físicas sin armas de fuego (p. ej. soplador/aspirador o lanzador de bolas de goma).
3. **Pulido audiovisual y capturas:** añadir la pista final de música de fondo en `AmbientFarmAudio` (control de volumen ya integrado en Ajustes), grabar GIFs/vídeos para [README.md](../../README.md) y balanceo final tras pruebas de equipo.
4. **Regla de robo en `Versus 1v1`:** decidir tras playtesting si mantener `allowCorralStealing` activo o parametrizarlo por modo en el menú.
