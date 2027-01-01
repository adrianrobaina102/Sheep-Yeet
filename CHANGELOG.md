# Changelog — Sheep Yeet

Registro de hitos y versiones etiquetadas en `master`.

## [v0.0.20] — 2027-01-01

### Added
- **Música de fondo por escena y ritmo dinámico (`BackgroundMusicPlayer`, `GameBootstrapper`):** pistas independientes para menú (`BGM_MainMenu.mp3`) y partida (`BGM_RanchArena.mp3`); en ronda acelera suavemente en los últimos `30 s` (`1.08x`) y `10 s` (`1.14x`) y hace fade out a `0` al terminar.
- **Prompts dinámicos teclado / mando (`MenuSheepTrigger`, `SettingsStation`, `GameManager`):** actualización automática entre `[Pulsa E]` / `[Esc]` y `[Pulsa X / Cuadrado]` / `[Start]` según el último dispositivo usado.

### Changed
- **Jerarquía visual del HUD (`RanchArena.unity`, `Game.unity`, `GameManager`, `DevTimeControls`):** reloj a `40 pt`, marcadores a `32 pt`, barra `[DEV]` a `18 pt` en dos líneas para evitar choques con eventos, `PauseHintBadge` abajo a la izquierda y `CurrentModeBadge` abajo a la derecha.
- **Bono Ring-Out contra bots (`BotFarmerAI`, `ArenaBounds`):** ajustado a **`+509 pts`** y condicionado a golpe reciente de jugador (`4 s`) para evitar puntos gratis si el bot sale solo.

### Fixed
- **Spawn y ajustes en vivo para J2 (`SplitScreenCoordinator`, `PlayerSetup`):** en `CoopSplitScreen`, `Player2` spawnea junto a `Player1` y recibe en vivo los cambios del menú de Ajustes.
- **Salto infinito en `MainMenu` (`PlayerJump`, `P_Player.prefab`):** excluida la propia capa `Player` de la comprobación de suelo.
- **UI, Audio, Físicas y Límites (`EventBannerUI`, `SettingsMenuUI`, `SettingsStation`, `ScoreUI`, `PauseMenuUI`, `ArenaBounds`, `ExplosiveSheep`, `CorralZone`, `PlayerGrab`, `SheepAirborneState`, `BouncySheep`, `PinballSheepEvent`, `CorralAudio`, `AmbientFarmAudio`):** corregido el primer `Show()` de banners con `AudioSource` propio, slider de volumen y cierre con `Esc`/`B` en `MainMenu`, popups sin solapar, limpieza de ovejas/armas soltadas fuera de límites y re-teletransporte en `ArenaBounds`, bloqueo de puntuación rival tras sabotaje explosivo, velocidad residual al lanzar, `MinimalHud` en `Sandbox` y recorte de audio en pausa.

## [v0.0.19] — 2027-01-01

### Added
- **Control de Volumen General (`UserSettings`, `SaveSettingsOperation`, `JsonSettingsRepository`, `SettingsMenuUI`):** slider de volumen (`0–100%`) persistido en `settings.json` (retrocompatible con archivos previos) aplicado al instante sobre `AudioListener.volume`.
- **Priorización por valor de oveja (`BotTargetScorer` + `BotTargetScorerTest`):** cálculo en `Architecture/Domain/` que pondera distancia, puntos (`BasePoints`), relevo 2v2 y offset de robo para que el bot no ignore ovejas de alto valor cercanas.
- **Hueco de música de fondo (`AmbientFarmAudio`):** campos `musicSource`, `backgroundMusicClip` y `musicVolume` listos sin errores si están vacíos, con aviso amistoso en consola para el equipo.
- **Inmunidad tras golpes / Ring-Out justo (`PlayerMovement`, `ArenaBounds`, `PlayerMelee`):** gracia de `2.5 s` si al jugador le sacan a golpes (`¡Por los pelos!`), cooldown de `4.5 s` en Ring-Out bot (`+1.500 pts` y `"¡No vuelve a pasar!"`), y stun escalado en armas melee (`0.9–1.6 s` a jugadores, `+0.4 s` extra a bots) con gracia anti-stunlock.

### Changed
- **IA de Bots pulida (`BotFarmerAI`, `BotPacingCalculator`, `SO_BotConfig`, `GameBootstrapper`, `BotCoordinator`):** salto automático sobre vallas bajas del corral (`TryHopLowCorralFence`), cálculo balístico exacto en lanzamientos (`ComputeBallisticThrowImpulse`), `HoldPoint` elevado en `P_BotFarmer.prefab`, `CarryIntent` explícito (`DeliverOwn`, `EjectGoat`, `SabotageOpponent`), rabia táctica solo si el jugador lleva carga, modo Recta Final (`<= 25 s`) sin troleos de cabras, y curva adaptativa de 5 tramos (suave con principiantes, agresiva al remontar).
- **Cabras, Globo y Spawns (`ScreamerGoat`, `ChargingGoat`, `SO_Goat_Screamer`, `SO_Goat_ChargePlayer`, `SO_BalloonSheep`, `P_MapSpawner`):** Cabra Gritona a `7 s` con onda sónica de `5.5 m` que empuja y hace soltar la oveja; `ChargePlayerGoat` con `0.7 s` de knockback + `ForceDrop()`; `BalloonSheep` con inflado uniforme (`1.4x`); y `Spawn Sheep Centro` centrado en `x = 0`.

### Fixed
- **Carga de `MinimalHud` y `MasterVolume` al arranque (`LoadSettingsOperation`, `GameManager`, `JsonSettingsRepository`):** restaurado `MasterVolume` en `LoadSettingsOperation`, aplicada la preferencia `MinimalHud` en `GameManager.Start()` tras `PlayerSetup.Awake(150)`, añadida etiqueta `"Volumen"` en `SettingsMenuUI` y limpiados campos duplicados en `SettingsDto`.

## [v0.0.18] — 2026-12-31

### Fixed
- **Sabotaje con Oveja Explosiva en corral contrario (`ExplosiveSheep`, `CorralZone`, `SheepObject` + trazabilidad de equipo):** propagado el bando del último jugador/bot que lanza o golpea la oveja (`PlayerGrab`, `PlayerMelee`, `PlayerSetup`, `SplitScreenCoordinator`, `BotFarmerAI`) para que, si entra armada en el corral rival, no sume puntos ni suene entrega contraria y detone con mecha rápida (`0.25 s` o impacto) sacando las ovejas del corral enemigo.
- **Robo táctico global en IA (`BotFarmerAI`):** eliminado el límite artificial de `10.5 m` en `FindBestSheep` para que los bots consideren ovejas robables del corral humano desde cualquier punto del mapa (con sobrecoste normal `+7f`, prioridad `-1.5f` si van perdiendo o en venganza, y máximo `1` saqueador simultáneo en 2v2 vía `IsTargetingOpponentCorral`).

## [v0.0.17] — 2026-12-31

### Added
- **Defensa y represalia del corral bot (`CorralZone` → `BotCoordinator` → `BotFarmerAI`):** aviso en el 1.er robo (`¡Eh, ladrón!`), entrada en estado `Enraged` (`¡Deja mi corral!`) al 2.º robo consecutivo o al vaciar el corral, y contra-robo inmediato (`¡Ojo por ojo!`) hacia el corral humano.
- **Expulsión de cabras y toque pícaro (`BotFarmerAI`):** retirada prioritaria de cabras que entren en el corral de los bots con `40%` de probabilidad de cruzar a encestarlas en el corral humano (`¡Pa tu corral!`) más evento pícaro periódico con cabras sueltas (`¡Regalito!`) o robos oportunistas.
- **Evasión entre personajes y lanzamientos despejados (`BotFarmerAI`):** separación lateral entre bots aliados, detección de capa `Player` al navegar fuera de `Enraged` y bloqueo de lanzamiento si otro jugador/bot tapa el cono hacia el corral.

### Changed
- **Pantalla final más clara (`GameManager` + `RoundEndUI`):** titulares por bando (`¡GANADOR: EQUIPO AZUL!` / `¡GANADOR: EQUIPO ROJO!`) y tarjetas explícitas (`EQUIPO` / `J1 Y J2` vs `BOTS` / `PACO Y PEPE` en Co-op, `J1` vs `BOT PACO` en 1P y `J1` vs `J2` en Versus).
- **Audio de entregas en corral (`CorralAudio` + `GameManager`):** silenciado para las entregas de bots y suavizado en entregas humanas (volumen por defecto `0.12` y duración recortada a `0.28 s` con fade-out).

### Fixed
- Corregido el agarre y persecución de ovejas robables en el corral humano (`GrabSheep`, `NotifyCorralTheft` y `FindBestSheep`) e interrupción limpia de embestidas al agarrar cabras (`ChargingGoat.OnGrabbed`).

## [v0.0.16] — 2026-12-31

### Added
- **IA de Bots competitivos (`BotFarmerAI` + `BotCoordinator`):** **BOT PACO** (en 1P) y **BOT PEPE** (en Co-op) con máquina de estados, robo de ovejas, recogida/uso de armas cuerpo a cuerpo cuando se pican (`-450` pts de desventaja o provocación), comprobación de línea despejada (`SphereCast`) antes de lanzar al corral y fuerza de lanzamiento proporcional a la distancia.
- **Curva de ritmo en ronda (`BotPacingCalculator`):** 4 tramos progresivos de velocidad y actividad del bot para evitar abusos en los primeros segundos y mantener tensión al final de la ronda, cubierto con tests unitarios en `EditMode`.
- **Feedback y HUD (`PlayerCrosshairUI` + `ScoreUI`):** mirilla central dinámica, avisos contextuales de agarre/carga, popups flotantes de puntuación (`+100`, `+400`, etc.) y opción de **HUD mínimo** en `UserSettings`.
- **Bono Ring-Out contra bots:** sacar a un bot fuera de los límites de la arena otorga **`+1.000.000 pts`** mediante `DeliverSheepOperation.GrantBonusPoints` y lo reaparece en el mapa.
- **Documentación del proyecto:** nuevo [README.md](README.md) con explicación de modos, controles, tipos de ovejas/cabras, eventos y arquitectura; eliminada la guía heredada `docs/project-guide.md`.

### Changed
- **Visuales y combate simplificados:** sustitución de avatares humanoides por `CapsuleFarmerVisuals` compartida para jugadores y bots, simplificando armas cuerpo a cuerpo y sujeción.
- **Refactor de `GameBootstrapper`:** extracción de coordinación de ronda y bots a `GameManager` y `BotCoordinator`, manteniendo `GameBootstrapper` como Composition Root puro.
- **Pantalla final y menú de pausa unificados (`RoundEndUI`, `PauseMenuUI`, `SceneNavigationUtility`):** marcador comparativo con desglose y ganador resaltado (`J1 vs BOT PACO`, `Equipo vs Bots` o `J1 vs J2`), más botones explícitos y separados para **Reintentar**, **Menú Principal** y **Salir del juego** en ambos menús.
- **Mayor densidad de ovejas en `RanchArena`:** aumento de límites por punto de spawn (`SO_SpawnPointDefaults`), `maxFreeSheepInArena` a `24` y nuevo 4.º punto de spawn central en `P_MapSpawner`.

## [v0.0.15] — 2026-12-31
### Ritmo de Partida, Spawns, Cabras y Límites de Arena (`ArenaBounds`)
- Ronda ajustada a **`90 s`** en `SO_RoundConfig.asset` y alerta de **`¡RECTA FINAL!`** en rojo pulsante durante los últimos `25 s` (`RoundTimerUI`).
- Regeneración inteligente en `MapSpawner`: ignora ovejas ya entregadas hasta un tope simultáneo (`maxFreeSheepInArena = 11`, `3` iniciales por punto), sin regenerar cabras al entrar en un corral, y **`1` Cabra Gritona garantizada** en `Spawn Goat Norte` (`P_MapSpawner.prefab`).
- Cabras con mayor presión (`SO_Goat_ChargePlayer`, `SO_Goat_ChargeSheep`, `SO_Goat_Screamer`) y colisiones físicas mejoradas (`CollisionDetection = Continuous` en ovejas/cabras y vallas más gruesas y manejables en `P_Corral.prefab`).
- Nuevo componente `ArenaBounds` en `Game.unity` y `RanchArena.unity`: destruye ovejas/cabras/armas caídas fuera del mapa para regenerarlas al instante y dispara al jugador el evento secreto **`¿A dónde vas, listillo?`** (`4 s` de velocidad `0.35x` + controles invertidos + regreso al centro).

### Eventos Aleatorios Potenciados y Apuntado Melee
- Activación automática habilitada también en modo `Developer` (`12–20 s` en `SO_RandomEventsConfig.asset`) y atajos mostrados en `DevTimeControls`.
- `EventBannerUI` renovado con sonido de alerta Bueno/Caos, animación pop y fondo oscuro traslúcido.
- `WeaponRainEvent` convertido en **Lluvia de Martillos** (`ToyHammerUltimate` cerca de los jugadores), nuevo evento **Lluvia de Ovejas** (`SheepRainEvent`, `F8`), y refuerzo en *Fiebre x2* (`1.6x`) y *Ovejas Pinball* (`initialHopForce = 7.5` con pulsos cada `4 s`).
- Apuntado visual con `ThrowTrajectoryPreview` integrado en `PlayerMelee`, limpieza de deriva lateral en `SheepMovement.ApplyKnockback` y ajuste de fuerzas en `SO_BaseballBat`, `SO_FryingPan`, `SO_ToyHammer` y `SO_ToyHammerUltimate`.

## [v0.0.12] — 2026-12-30
### Sistema de Eventos Aleatorios
- Nuevo núcleo puro de eventos (`RandomEventOperation`, `RandomEventDefinition`, `RandomEventState`, `IGameEventEffect`) con tests unitarios (`RandomEventOperationTest`) y diagrama `docs/diagrams/architecture/events-uml.drawio`.
- Adaptadores `RandomEventManager`, `SO_RandomEventsConfig` (`20–35 s` en modo `Normal`), `EventBannerUI` con subtítulo irónico y `DevEventControls` (`F1–F7`, `R`, `0` en modo `Developer`), integrados en `Game.unity` y `RanchArena.unity`.
- **4 Eventos Buenos:** *Fiebre x2 + Turbo* (`DoubleFeverEvent` con multiplicador de puntuación en `DeliverSheepOperation`), *Lluvia de Armas* (`WeaponRainEvent`), *Siesta General* (`GeneralNapEvent`) y *Flautista* (`PiedPiperEvent`).
- **3 Eventos de Caos:** *Ovejas Pinball* (`PinballSheepEvent`), *Gravedad Lunar* (`LunarGravityEvent`) y *Controles Invertidos* (`InvertedControlsEvent`).

### Fin de Ronda, Récords Persistentes y Escena `RanchArena`
- Nuevo evaluador de rango arcade (`S / A / B / C / F`) con comentario irónico (`RoundRankEvaluator`) y desglose por tipo de entrega (`DeliveryBreakdown` en `DeliverSheepOperation`).
- Persistencia local separada en `records.json` (`JsonRoundRecordRepository`, `RecordRoundResultOperation`) para récords por mapa/modo, Top 5 y serie Versus (`P1 - P2`), junto con botón **Menú Principal** (`MainMenu`) en `RoundEndUI` + tests EditMode.
- Renombre profesional de la escena `Carlos.unity` a [RanchArena.unity](Assets/Scenes/RanchArena.unity) (actualizado en `EditorBuildSettings`, `MenuSheepTrigger`, tests y documentación).

### Estela de Lanzamiento y Ajuste de Ovejas Especiales
- Cálculo puro de trayectoria (`ThrowTrajectoryCalculator` + `ThrowTrajectoryCalculatorTest`) y visor en escena `ThrowTrajectoryPreview` con arco físico y doble diana pulsante (verde, cian para oveja globo y dorada al apuntar dentro de un `CorralZone`).
- Carga de lanzamiento estable (`Mathf.Clamp01`) y soltar suave sin activar habilidades en `PlayerGrab`.
- Zona de captura del corral ampliada a `5.5 m` en `P_Corral.prefab`, amortiguación de velocidad en `CorralZone` y apagado real de habilidades en `SheepObject.MarkDelivered`.
- Ajuste de equilibrio: saltito propio configurable y reducido en `ExplosiveSheep` (`selfHopMultiplier: 0.16`), planeo predecible en `SO_BalloonSheep`, rebote suave en `SO_BouncySheep` y ajuste de `fleeRadius`, `grabDistance` y `maxHoldDuration`.

## [v0.0.11] — 2026-12-29
### Mapa Arena Circular (`Carlos.unity`), Límites y Parkour en el Granero
- Nuevo mapa circular [Carlos.unity](Assets/Scenes/Carlos.unity) con corrales simétricos, granero central (`Bld_Barn_02`), anillo de árboles y cultivos sin colisión molesta.
- Sistema de límites invisibles perimetrales (`BoundaryWall` y `CircleBoundaryManager` en layer `Boundary` 12): al impactar un jugador muestra un pulso rojo en la zona, y al impactar ovejas/objetos lanza efecto *Cartoon FX* (`CFXR2 Ground Hit`).
- Mini parkour secreto oculto tras el granero (`Platform`..`Platform (4)` rodeando la esquina Noreste con `BoxCollider` en plataformas, tamaños variados y sin colisión en las patas `WoodLog_01`) guiado por `BarnPrizeBeacon` en la cumbrera.
- Entorno vivo y destruible/dinámico: layer `Prop` (13) para cajas y fardos con `BoxCollider` + `Rigidbody` golpeables sin gastar durabilidad en `PlayerMelee`, partículas finas de polvo y hojas (`AmbientFarmDust` + `SoftParticleTextureUtility`), y brisa ambiental (`AmbientFarmAudio`).

### Oveja Dorada (`Golden` x4) y Sistema Modular de Spawns (`MapSpawner`)
- Nuevo sistema `MapSpawner` basado en pesos por defecto (`SO_SheepWeights`, `SO_GoatWeights`, `SO_WeaponWeights`, `SO_SpawnPointDefaults`) y overrides por variante (`SpawnVariant` + `CustomSpawnWeight`), con `WeightedSpawnSelector` y tests EditMode.
- Reemplazo completo de `SheepType.Heavy` por `SheepType.Golden` (`P_Sheep_Golden`, `M_Sheep_Golden`, `SO_SheepConfig_Golden`, aura `GoldenSheep`, `400 pts` = x4 puntos sobre `Normal`), exclusiva del punto superior `Spawn Premio Granero` cada `20 s`.

### Menú Principal Jugable y Gameplay Versus
- Nueva escena jugable `MainMenu.unity` con ovejas interactivas (`MenuSheepTrigger`) y estación de ajustes en TV (`SettingsStation`).
- Opción de robo entre corrales configurable en `SO_RoundConfig`, activación de efectos especiales de ovejas también al golpearlas con melee y balido más fuerte tras el impacto.

---

## [v0.0.9] — 2026-12-27
### Personajes Humanoides 3D y Animación con IK
- Integración del paquete *Creative Characters FREE* en `Assets/ThirdParty/ithappy/Creative_Characters_FREE/` (limpieza de escenas/URP innecesarios y registro en `docs/assets.md`).
- Creación de los prefabs visuales personalizados `P_PlayerVisual_P1.prefab` y `P_PlayerVisual_P2.prefab` conectados a `Character_Movement.controller` (`IK Pass` activado).
- Nuevas capas `P1Head` (10) y `P2Head` (11) en `TagManager.asset` para ocultar la cabeza del propio jugador en primera persona sin afectar a la cámara del rival.
- Nuevos adaptadores `PlayerAnimator` y `AnimatorIkRelay`: sincronización de movimiento (`Hor`, `Vert`, `State`, `IsJump`), IK suave de ambas manos al agarrar ovejas/cabras y de la mano derecha al equipar armas melee, con acoplamiento del arma al hueso `RightHand` en `LateUpdate`.
- Actualización del prefab `P_Player.prefab` y diagrama UML `docs/diagrams/architecture/player-movement-uml.drawio`.

### Estabilidad, Corral y Documentación
- Ajuste del `BoxCollider` (Trigger) en `P_Corral.prefab` (`4.8 x 7.75`) para quedar dentro de las vallas y evitar entregas/sonidos falsos al rozar desde fuera.
- Ampliación de `docs/project-guide.md` con las capturas y referencia completa de todos los `ScriptableObjects` (`docs/images/inspector/`).

---

## [v0.0.7] — 2026-12-26
### Multijugador Local en Pantalla Dividida (Coop y Versus 1v1)
- Migración de `PlayerInputReader` a acciones aisladas por dispositivo (`PlayerInput`), con asignación automática (`Teclado+Ratón` + `Mando` o `Mando 1` + `Mando 2`), bloqueo de entrada para J2 sin mando y conexión de mandos en caliente (*hot-plug*).
- Modos de partida `MatchMode` (`SinglePlayer`, `CoopSplitScreen`, `VersusSplitScreen`) en `SO_RoundConfig` y `SplitScreenCoordinator` (cámaras divididas, `P1HudRoot`/`P2HudRoot`, divisor vertical detrás de los menús y franjas de identificación azul/rojo).
- Empuje melee entre jugadores (`Player` ↔ `Player2`) e indicador en vivo de dispositivo asignado a J1/J2 en **Ajustes → Mando**.
- **Versus 1v1:** doble marcador (`ScoreText` y `ScoreText_P2`), carteles flotantes `CORRAL J1` / `CORRAL J2`, operación pura `ResolveVersusWinnerOperation` (+ tests unitarios EditMode) y pantalla de resultados comparativa en `RoundEndUI`.

### Corrales Modulares y Prefabs de Entorno
- Nuevos adaptadores `CorralSetup` (raíz de `P_Corral.prefab`) y `CorralGroup` (raíz de `Corrals.prefab`), unificando la configuración y audio de ambos corrales en un único campo de `GameBootstrapper`.
- Prefabs reutilizables `Assets/_Project/Prefabs/Environment/P_Corral.prefab` y `Corrals.prefab` listos para diseñar nuevos mapas.

### Documentación Maestra y Diagramas UML
- Guía unificada por secciones `docs/project-guide.md` con 10 capturas anotadas del Inspector (`docs/images/inspector/`), tabla de estados activo/inactivo y checklist para crear niveles nuevos.
- Diagramas `.drawio` actualizados (`splitscreen-uml.drawio`, `corral-uml.drawio`, `events-uml.drawio`).

---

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
