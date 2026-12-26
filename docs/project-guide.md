# Guía Maestra del Proyecto — Sheep Yeet

Guía unificada por secciones para entender cómo está montado **Sheep Yeet**, qué hace cada sistema y qué referencias necesita cada componente en el Inspector de Unity (con capturas anotadas en `docs/images/inspector/`).

---

## Índice
1. [Estado Activo / Inactivo en Escena](#1-estado-activo--inactivo-en-escena)
2. [Composición Principal y Pantalla Dividida (`Canvas`)](#2-composición-principal-y-pantalla-dividida-canvas)
3. [Player, Controles, HUD y Armas Melee](#3-player-controles-hud-y-armas-melee)
4. [UI de Pausa, Ajustes y Fin de Ronda (`Canvas`)](#4-ui-de-pausa-ajustes-y-fin-de-ronda-canvas)
5. [Corrales (`Corrals.prefab` y `P_Corral.prefab`)](#5-corrales-corralsprefab-y-p_corralprefab)
6. [Ovejas y Cabras (Prefabs, `SO_` e IA)](#6-ovejas-y-cabras-prefabs-so_-e-ia)
7. [Modos de Partida, Ronda y Controles Developer (`SO_RoundConfig`)](#7-modos-de-partida-ronda-y-controles-developer-so_roundconfig)
8. [Layers de Físicas y Checklist para Montar un Nivel Nuevo](#8-layers-de-físicas-y-checklist-para-montar-un-nivel-nuevo)

---

## 1. Estado Activo / Inactivo en Escena

En cualquier escena de juego (`Game.unity` o mapas nuevos), respeta estos estados iniciales en la Hierarchy. Los objetos desactivados los enciende automáticamente el sistema que corresponde (`SplitScreenCoordinator`, `CorralGroup`, `PauseMenuUI`, `SettingsMenuUI` o `RoundEndUI`):

| Objeto en Hierarchy | Estado inicial | Quién lo controla en ejecución |
| :--- | :--- | :--- |
| `Player` | **Activo** | Jugador 1 (siempre presente). |
| `Player2` | **Inactivo** | `SplitScreenCoordinator` (solo `CoopSplitScreen` / `VersusSplitScreen`). |
| `Canvas` y `EventSystem` | **Activos** | Siempre activos (alojan los controladores de UI y el Composition Root). |
| `Canvas/ScoreText` y `TimerText` | **Activos** | HUD principal de J1 / ronda (`GameBootstrapper` los oculta en `Sandbox`). |
| `Canvas/P1HudRoot` | **Activo** | HUD de carga/arma de J1 (`P1ColorBar` hijo va **Inactivo**). |
| `Canvas/P2HudRoot` | **Inactivo** | `SplitScreenCoordinator` (solo Split-Screen; su hijo `P2ColorBar` va **Activo**). |
| `Canvas/SplitScreenDivider` | **Inactivo** | `SplitScreenCoordinator` (solo Split-Screen, debe ir arriba en `Canvas` para quedar detrás de los menús). |
| `Canvas/ScoreText_P2` | **Inactivo** | `GameBootstrapper` (solo `VersusSplitScreen`). |
| `Canvas/PausePanel` y `RoundEndPanel` | **Inactivos** | `PauseMenuUI` / `RoundEndUI`. |
| `Canvas/SettingsPanel` | **Inactivo** *(si queda activo, `Awake()` lo oculta)* | `SettingsMenuUI`. |
| `Corrals` (`CorralGroup`) | **Activo** | Contenedor de ambos corrales. |
| `Corrals/P_Corral` (`CorralSetup`) | **Activo** | Corral principal de J1 / Coop (su trigger se desactiva en `Sandbox`). |
| `Corrals/P2_Corral` (`CorralSetup`) | **Inactivo** | `CorralGroup` lo enciende solo en `VersusSplitScreen`. |

---

## 2. Composición Principal y Pantalla Dividida (`Canvas`)

> Todo el cableado de escena sigue **Pure DI** (sin Singletons ni `FindObjectOfType`): `GameBootstrapper` recibe las referencias de escena desde el Inspector y crea/inyecta las operaciones puras de `Architecture/`.

### `GameBootstrapper` (`Canvas`)
![Inspector de GameBootstrapper](images/inspector/game-bootstrapper.png)

| Campo | Qué asignar | Si falta (`None`) |
| :--- | :--- | :--- |
| `playerSetups` | `[0] Player`, `[1] Player2` (`PlayerSetup`) | Los jugadores no reciben temporizador ni modo Split-Screen. |
| `corralGroup` | `Corrals` (`CorralGroup`) | No puntúan ni se activan los corrales de J1/J2 ni su sonido. |
| `scoreUI` | `Canvas/ScoreText` (`ScoreUI`) | No se muestra la puntuación de J1 / compartida. |
| `roundConfig` | `SO_RoundConfig.asset` | Usa valores por defecto (120 s, `Normal`, `SinglePlayer`). |
| `roundTimerUI` | `Canvas/TimerText` (`RoundTimerUI`) | No corre ni se ve el reloj de ronda. |
| `devTimeControls` | `Canvas` (`DevTimeControls`) | No funcionan los atajos dev (`1`, `+`, `-`, `P`, `9`). |
| `roundEndUI` | `Canvas` (`RoundEndUI`) | No aparece el panel de fin de ronda ni el botón Reiniciar. |
| `splitScreenCoordinator` | `Canvas` (`SplitScreenCoordinator`) | No se activa `Player2`, cámaras divididas ni HUD Split-Screen. |
| `scoreUI_P2` | `Canvas/ScoreText_P2` (`ScoreUI`) | No se muestra ni actualiza la puntuación de J2 en `Versus`. |

---

### `SplitScreenCoordinator` (`Canvas`)
![Inspector de SplitScreenCoordinator](images/inspector/split-screen-coordinator.png)

| Campo | Qué asignar | Si falta (`None`) |
| :--- | :--- | :--- |
| `p1HudRoot` | `Canvas/P1HudRoot` (`RectTransform`) | El HUD de J1 no se ajusta a la mitad izquierda en Split-Screen. |
| `p2HudRoot` | `Canvas/P2HudRoot` | No aparece el HUD (barra de carga / durabilidad) de J2. |
| `splitScreenDivider` | `Canvas/SplitScreenDivider` | No se muestra la línea vertical negra que divide las dos pantallas. |
| `p1IndicatorBar` | `Canvas/P1HudRoot/P1ColorBar` | No se muestra la franja azul superior de J1 en Split-Screen. |

---

## 3. Player, Controles, HUD y Armas Melee

### Controles en Juego (PC y Mando)
- **`WASD` / Flechas / Stick Izquierdo:** moverse en primera persona.
- **`Ratón` / Stick Derecho:** rotar cámara (horizontal en el cuerpo, vertical en la cámara entre `-80°` y `80°`).
- **`Espacio` / `A` (Cruz):** saltar (solo cuando `GroundCheck` toca la capa `Ground`).
- **`E` / `X` (Cuadrado)** *(reasignable en PC)*: coger o soltar suave una oveja, cabra o arma melee. Si llevas un arma y coges una oveja, el arma se suelta automáticamente.
- **`Q` / `RT` (R2)** *(reasignable en PC)*:
  - Con oveja/cabra: mantener para cargar la barra oscilante (`ThrowChargeBar`) y soltar para **lanzarla (*Yeet!*)**.
  - Con arma melee: soltar el arma al suelo.
- **`Clic Izq` / `RB` (R1)** *(reasignable en PC)*: mantener con un arma melee equipada para cargar fuerza (`minForce` → `maxForce` en `ThrowChargeBar`) y soltar para **golpear** (afecta a ovejas, cabras y al otro jugador en Split-Screen).
- **`Esc` / `Start` (Menu):** abrir/cerrar el Menú de Pausa (`Time.timeScale = 0`). Con `B / Círculo` vuelves atrás en los menús.

### `PlayerSetup` (`Player` y `Player2`)
![Inspector de PlayerSetup](images/inspector/player-setup.png)

| Campo | Qué asignar | Notas |
| :--- | :--- | :--- |
| `playerConfig` | `SO_PlayerMovement.asset` | Velocidad, aceleración, desaceleración y salto. |
| `lookConfig` | `SO_PlayerLook.asset` | Sensibilidad por defecto y límites de pitch. |
| `grabConfig` | `SO_PlayerGrab.asset` | Distancia, `GrabbableLayer` (`Weapon + Sheet + Goat`) y fuerza de lanzamiento. |
| `playerInput` | `PlayerInputReader` del mismo Player | Lee acciones aisladas del dispositivo de ese jugador. |
| `playerMovement` / `playerJump` / `playerLook` / `playerGrab` / `playerMelee` | Componentes del mismo Player | Se inicializan en `Awake()` y se pausan/bloquean juntos. |
| `cameraTransform` / `playerCamera` / `audioListener` | Hijo `Main Camera` del mismo Player | `SplitScreenCoordinator` ajusta `camera.rect` y deja 1 solo `AudioListener`. |
| `playerInputComponent` | `PlayerInput` del mismo Player | Permite asignar `Keyboard&Mouse` / `Gamepad 1` / `Gamepad 2`. |
| `pauseMenu` | `Canvas` (`PauseMenuUI`) | Bloquea cámara, agarre y melee al pausar. |
| `settingsMenu` | `Canvas` (`SettingsMenuUI`) solo en **J1**; **`None` en J2** | Evita inicializar `SettingsMenuUI` dos veces. |
| `throwChargeUI` | `Canvas` (`ThrowChargeUI` propio de J1 o J2) | Barra de carga compartida entre lanzamiento y golpe melee. |
| `weaponDurabilityUI` | `Canvas` (`WeaponDurabilityUI` propio de J1 o J2) | Texto de arma equipada y usos restantes por color. |

#### Scripts auxiliares dentro de `Player` / `Player2`
- **`PlayerInputReader`:** `playerInput` (`PlayerInput` del mismo Player) + `inputActions` (`Assets/InputSystem_Actions.inputactions`).
- **`PlayerJump`:** `groundCheck` (hijo `GroundCheck` en `Y = -1`), `groundCheckRadius = 0.25`, `groundLayer = Ground`.
- **`PlayerLook`:** `playerBody` (raíz del Player) + `cameraTransform` (`Main Camera`).
- **`PlayerGrab`:** `cameraTransform` (`Main Camera`) + `holdPoint` (`Main Camera/HoldPoint`).
- **`PlayerMelee`:** `weaponHoldPoint` (`Main Camera/WeaponHoldPoint`, rotado `X = 25°`).
- **Guardado (`settings.json`):** guarda sensibilidad, `Invertir Eje Y` y teclas `Coger`, `Soltar / Lanzar` y `Golpear Melee` en `Application.persistentDataPath/settings.json`.

---

### Armas Melee (`Assets/_Project/Prefabs/Weapons/`)
- **4 armas disponibles:** `ToyHammer` (`10` usos), `BaseballBat` (`6` usos), `FryingPan` (`6` usos) y `ToyHammerUltimate` (`3` usos).
- **Durabilidad:** solo descuenta 1 uso al **impactar** (fallar al aire no gasta). Si sueltas un arma y la recoges después, conserva sus usos restantes. En `Developer` y `Sandbox` los usos son infinitos (`∞`).
- **Colores en HUD (`WeaponDurabilityUI`):** verde (`> 50 %`), amarillo (`25–50 %`) y rojo (`<= 25 %`).

![Inspector de MeleeWeaponObject](images/inspector/melee-weapon-object.png)

| Campo | Qué asignar | Notas |
| :--- | :--- | :--- |
| `config` | `SO_ToyHammer`, `SO_BaseballBat`, `SO_FryingPan` o `SO_ToyHammerUltimate` | Define `minForce`, `maxForce`, `chargeSpeed`, `upwardForce`, `range`, `hitRadius`, `cooldown`, `maxDurability`, `hitLayerMask` (`Sheet + Player + Goat`), VFX y SFX. |
| `rb` | `Rigidbody` raíz del arma | Se pasa a `isKinematic = true` al equiparla. |
| `worldCollider` | `BoxCollider` raíz del arma | Layer `6: Weapon` (el script también gestiona colliders hijos al equipar). |
| `audioSource` | `AudioSource` raíz del arma | `Play On Awake = false`. |

---

## 4. UI de Pausa, Ajustes y Fin de Ronda (`Canvas`)

> **Regla importante:** los scripts de UI (`PauseMenuUI`, `SettingsMenuUI`, `RoundEndUI`, `ThrowChargeUI`, `WeaponDurabilityUI`) van en **`Canvas`** (siempre activo), **nunca** dentro de un panel que empieza desactivado.

### `PauseMenuUI` (`Canvas`)
![Inspector de PauseMenuUI](images/inspector/pause-menu-ui.png)

| Campo | Qué asignar |
| :--- | :--- |
| `pausePanel` | `Canvas/PausePanel` |
| `resumeButton` | `PausePanel/ResumeButton` |
| `settingsButton` | `PausePanel/SettingsButton` |
| `quitButton` | `PausePanel/QuitButton` |
| `settingsMenu` | `Canvas` (`SettingsMenuUI`) |

---

### `SettingsMenuUI` (`Canvas`)
![Inspector de SettingsMenuUI](images/inspector/settings-menu-ui.png)

| Campo | Qué asignar |
| :--- | :--- |
| `menuPanel` | `Canvas/SettingsPanel` |
| `sensitivitySlider` / `sensitivityValueText` | `PcSection/SensitivitySlider` y `SensitivityValue` |
| `invertYToggle` / `resetButton` | `PcSection/InvertYToggle` y `ResetButton` |
| `grabKeyButton` / `grabKeyText` | `PcSection/GrabKeyButton` y su `Text` hijo |
| `dropThrowKeyButton` / `dropThrowKeyText` | `PcSection/DropThrowKeyButton` y su `Text` hijo |
| `attackKeyButton` / `attackKeyText` | `PcSection/AttackKeyButton` y su `Text` hijo |
| `pcTabButton` / `gamepadTabButton` | `SettingsPanel/PcTabButton` y `GamepadTabButton` |
| `pcSection` / `gamepadSection` | `SettingsPanel/PcSection` y `GamepadSection` |
| `gamepadStatusText` | `GamepadSection/GamepadStatusText` (`TMP_Text`) — muestra dispositivos conectados y quién juega con qué en Split-Screen |
| `roundConfig` | `SO_RoundConfig.asset` |
| `backButton` | `SettingsPanel/BackButton` |

---

### `RoundEndUI`, `RoundTimerUI`, `ThrowChargeUI` y `WeaponDurabilityUI` (`Canvas`)
![Inspector de RoundEndUI](images/inspector/round-end-ui.png)

| Script | Campos `[SerializeField]` | Qué asignar |
| :--- | :--- | :--- |
| `RoundEndUI` | `panelRoot`, `summaryText`, `restartButton`, `summaryFormat` | `RoundEndPanel`, `SummaryText`, `RestartButton`. En Versus muestra marcador `J1 vs J2` y ganador. |
| `RoundTimerUI` | `timerText`, `devOverlay` | `TimerText` (`TMP_Text`), `DevOverlay` (`GameObject`). |
| `ThrowChargeUI` | `barRoot`, `chargeSlider` | `ThrowChargeBar` de J1 o J2 y su componente `Slider`. |
| `WeaponDurabilityUI` | `statusText` | `WeaponDurabilityText` de J1 o J2 (`TMP_Text`). |

---

## 5. Corrales (`Corrals.prefab` y `P_Corral.prefab`)

Los prefabs viven en `Assets/_Project/Prefabs/Environment/`:
- **`P_Corral.prefab`:** un corral completo autocontenido (10 vallas con `BoxCollider`, hijo `CorralZone` con trigger, layers y `CorralAudio`, y componente raíz `CorralSetup` ya cableado).
- **`Corrals.prefab`:** contenedor con `CorralGroup` y los dos corrales hijos (`P_Corral` activo para J1 y `P2_Corral` inactivo para J2 en Versus).

> **Flujo rápido en un nivel nuevo:** arrastra **`Corrals.prefab`** a la escena, mueve `P_Corral` y `P2_Corral` a las zonas del mapa que quieras *(sin pulsar **Apply All** para no moverlos en otros mapas)* y arrastra **`Corrals`** al único campo **`Corral Group`** de `GameBootstrapper`.

### `CorralGroup` (`Corrals`)
![Inspector de CorralGroup](images/inspector/corral-group.png)

### `CorralSetup` (`P_Corral` / `P2_Corral`)
![Inspector de CorralSetup](images/inspector/corral-setup.png)

| Script | Dónde va | Campos `[SerializeField]` | Qué asignar |
| :--- | :--- | :--- | :--- |
| `CorralGroup` | Raíz `Corrals` | `corralP1`, `corralP2` | Hijos `P_Corral` y `P2_Corral` (`CorralSetup`). |
| `CorralSetup` | Raíz de `P_Corral.prefab` | `corralZone`, `corralAudio` | Ya vienen conectados dentro de `P_Corral.prefab`. |
| `CorralZone` | Hijo `P_Corral/CorralZone` | `sheepLayer`, `goatLayer`, `deliveredLayer` | `Sheet` (`128`), `Goat` (`512`), `0` (`Default`). `BoxCollider` con `Is Trigger = true`. Las ovejas **suman** y las cabras **restan** (se permiten puntuaciones negativas). |
| `CorralAudio` | Hijo `P_Corral/CorralZone` | `deliverSfx` | `SFX_Corral_Deliver.mp3` (requiere `AudioSource` con `Play On Awake = false`). |
| `ScoreUI` | `Canvas/ScoreText` y `ScoreText_P2` | `scoreText`, `scoreFormat` | Su propio `TMP_Text`. |

---

## 6. Ovejas y Cabras (Prefabs, `SO_` e IA)

> [!WARNING]
> **Estado actual de balanceo:**
> - **Ajustadas (prácticamente definitivas):** Oveja **Normal** y Oveja **Explosiva**.
> - **Pendientes de ajustar:** Oveja **Rebotona (`Bouncy`)**, Oveja **Globo (`Balloon`)** y **todas las Cabras** (`ScreamerGoat`, `ChargePlayerGoat`, `ChargeSheepGoat`).

### Catálogo y `ScriptableObjects` (`Assets/_Project/ScriptableObjects/Sheep/` y `Goat/`)

| Tipo | Asset `SO_` (`Create → Sheep Yeet → Config → ...`) | Script de habilidad extra | Visual / Prefab | Valores clave actuales |
| :--- | :--- | :--- | :--- | :--- |
| **Normal** *(Ajustada)* | `SO_SheepConfig` (`Type = Normal`) | Ninguno | `P_Sheep_Normal` (`SK_Sheep_cream`) | `Mass = 1.5`, `BasePoints = 100` |
| **Heavy** | `SO_SheepConfig` (`Type = Heavy`) | Ninguno | `P_Sheep_Heavy` (`M_Sheep_Heavy`) | `Mass = 15`, `BasePoints = 250` |
| **Explosive** *(Ajustada)* | `SO_ExplosiveSheep` | `ExplosiveSheep` | `P_Sheep_Explosive` (`M_Sheep_Explosive`) | `BasePoints = 200`, `ExplosionForce = 30`, `Radius = 9`, `MinImpactSpeed = 2.5` |
| **Balloon** *(Pendiente)* | `SO_BalloonSheep` | `BalloonSheep` *(requiere `visualTarget = Root_joint`)* | `P_Sheep_Balloon` (`M_Sheep_Balloon`) | `BasePoints = 180`, `FloatAcceleration = 11.5`, `Float = 2–5 s` |
| **Bouncy** *(Pendiente)* | `SO_BouncySheep` | `BouncySheep` | `P_Sheep_Bouncy` (`M_Sheep_Bouncy`) | `BasePoints = 150`, `2–5` rebotes, `RandomBounceForce = 5`, `PM_BouncySheep` |
| **ScreamerGoat** *(Pendiente)* | `SO_Goat_Screamer` | `ScreamerGoat` | `P_Goat_Screamer` (`SK_Goat_white`) | `-200 pts` en corral, `ScreamRadius = 8`, `Cooldown = 18 s`, `Panic = 2.5 s` |
| **ChargePlayerGoat** *(Pendiente)* | `SO_Goat_ChargePlayer` | `ChargingGoat` | `P_Goat_ChargePlayer` (`SK_Goat_dark`) | `-250 pts` en corral, `Target = Player`, `DetectRadius = 7`, `HitForce = 14` |
| **ChargeSheepGoat** *(Pendiente)* | `SO_Goat_ChargeSheep` | `ChargingGoat` | `P_Goat_ChargeSheep` (`SK_Goat_white`) | `-200 pts` en corral, `Target = Sheep`, `DetectRadius = 7`, `HitForce = 12` |

> **Importante en todos los `SO_`:** verifica que **`Player Layer = Player`** y **`Ground Layer = Ground`** estén marcados.

### Inspector de un Prefab de Oveja / Cabra (`Assets/_Project/Prefabs/Sheep/`)
![Inspector de Prefab de Oveja](images/inspector/sheep-prefab.png)

| Script | Campos `[SerializeField]` | Qué asignar |
| :--- | :--- | :--- |
| `SheepObject` | `sheepType`, `mass`, `basePoints`, `throwTrail`, `showTypeLabel` | Tipo, masa, puntos (en cabras se restan en el corral), `TrailRenderer` propio. |
| `SheepMovement` | `config`, `animator`, `groundCheck`, `groundCheckRadius` | `SO_SheepConfig` compartido, `Animator` del modelo, `groundCheck` (opcional). |
| `SheepAudio` | `config` | `SO_SheepConfig` compartido (contiene `bleatClips`). |
| Habilidad opcional | `config` *(y `visualTarget` en `BalloonSheep`)* | El `SO_*` específico de esa variante. |

#### Pasos rápidos para crear una variante nueva
1. Duplica un prefab existente de `Assets/_Project/Prefabs/Sheep/` (nunca modifiques `Assets/ThirdParty/`).
2. Comprueba su **Layer**: **`Sheet`** (`7`) para ovejas o **`Goat`** (`9`) para cabras.
3. En `Animator`: deja **`Apply Root Motion`** desmarcado.
4. Ajusta `SheepObject` (`SheepType`, `Mass`, `BasePoints`), su material visual y añade el script de habilidad + su `SO_` si es especial.

#### Comportamiento en juego (Máquina de Estados)
- **Tranquila (`Idle`):** pasea y descansa de forma periódica.
- **Huyendo (`Flee`):** corre al detectar al jugador cerca (o al escuchar a una `ScreamerGoat`).
- **Cogida (`Held`):** bala y patalea; si pasan más de `MaxHoldDuration` (`4.5 s`) se escapa sola.
- **En el aire (`Airborne`) y Aturdida (`Stunned`):** dispara `ISheepAbility.OnReleased()`; al caer queda aturdida `1.5 s` y si queda volcada se endereza dando saltitos progresivos tras `10 s`.
- **Entregada (`Delivered`):** desactiva habilidades (`OnDelivered()`), pasa a capa `Default` (si es oveja) y pasea tranquila dentro del corral.

---

## 7. Modos de Partida, Ronda y Controles Developer (`SO_RoundConfig`)

Todo se controla desde el asset **`SO_RoundConfig`** (`Create → Sheep Yeet → Config → Round Config`) asignado en `GameBootstrapper`.

### Modos de Partida (`MatchMode`)
| Modo | Jugadores | Pantalla y dispositivos | Corrales y puntuación |
| :--- | :--- | :--- | :--- |
| **`SinglePlayer`** | 1 (`Player`) | Completa (`Teclado+Ratón` o `Mando`) | 1 corral (`P_Corral`) y 1 marcador. |
| **`CoopSplitScreen`** | 2 (`Player` + `Player2`) | Dividida vertical (J1 izq azul, J2 der rojo: `Teclado+Ratón` + `Mando`, o `Mando 1` + `Mando 2`) | 1 corral y marcador compartido. |
| **`VersusSplitScreen`** | 2 (`Player` + `Player2`) | Dividida vertical | 2 corrales rivales (`CORRAL J1` azul vs `CORRAL J2` rojo); gana quien más puntos sume al acabar el reloj. |

### Modos de Ronda (`GameMode`)
| Modo | Reloj | Corral / Puntos | Durabilidad Melee | Atajos Developer | Cuándo usarlo |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`Normal`** | Sí (`RoundDurationSeconds`) | Sí | Limitada (`3–10` usos) | Desactivados | Partida real y builds finales. |
| **`Developer`** | Sí (`RoundDurationSeconds`) | Sí | **Infinita (`∞`)** | **Activados** *(solo Editor / Dev Build)* | Testeo rápido de rondas, armas y puntuación. |
| **`Sandbox`** | No *(oculto)* | No *(trigger apagado y HUD oculto)* | **Infinita (`∞`)** | Desactivados | Probar físicas, ovejas, cabras y armas libremente. |

> **Seguridad en Release:** si compilas una build final habiendo dejado `Mode = Developer`, `SO_RoundConfig.EffectiveMode` lo fuerza automáticamente a **`Normal`**.

### Atajos del Modo `Developer` (`DevTimeControls`)
- **`1`:** activar / ocultar la barra `[DEV]` y habilitar el resto de atajos.
- **`+` / `-`:** sumar o restar `DevTimeStepSeconds` (`10 s` por defecto).
- **`P`:** pausar / reanudar solo el reloj de ronda.
- **`9`:** forzar fin de ronda (`00:00`) al instante para probar `RoundEndPanel`.

---

## 8. Layers de Físicas y Checklist para Montar un Nivel Nuevo

### Layers del Proyecto
| Número | Nombre | Qué objetos la usan |
| :--- | :--- | :--- |
| `0` | `Default` | Suelo/entorno sin salto o ovejas ya entregadas en el corral. |
| `3` | `Ground` | Terreno y plataformas pisables (para que `PlayerJump` y `SheepMovement` detecten suelo). |
| `6` | `Weapon` | Armas melee en el suelo (`ToyHammer`, `BaseballBat`, `FryingPan`, `ToyHammerUltimate`). |
| `7` | `Sheet` | Todas las ovejas (`P_Sheep_*`) antes de entregarse. |
| `8` | `Player` | `Player` y `Player2` (permite detección de cabras y empuje melee J1 ↔ J2). |
| `9` | `Goat` | Todas las cabras (`P_Goat_*`) — agarrables y golpeables, pero **restan** al entrar al corral. |

### Checklist en 6 pasos para crear un mapa nuevo sin romper nada
1. **Terreno:** asigna la Layer **`Ground`** (`3`) al suelo donde caminan jugadores y ovejas.
2. **Núcleo jugable:** copia `Player`, `Player2`, `Canvas` y `EventSystem` desde `Game.unity` (o parte duplicando `Game.unity` con `Ctrl + D`) respetando la tabla de activos/inactivos de la [Sección 1](#1-estado-activo--inactivo-en-escena).
3. **Corrales:** arrastra `Assets/_Project/Prefabs/Environment/Corrals.prefab`, coloca `P_Corral` y `P2_Corral` donde toque y asegúrate de que `GameBootstrapper → Corral Group` apunta a `Corrals`.
4. **Animales y armas:** arrastra prefabs desde `Assets/_Project/Prefabs/Sheep/` y `Assets/_Project/Prefabs/Weapons/`.
5. **Modo de partida:** revisa `SO_RoundConfig` (`Mode`, `MatchMode`, `RoundDurationSeconds`).
6. **Prueba rápida:** dale a **Play**, comprueba que no hay referencias `None` en Console y prueba 1 oveja + 1 cabra + 1 golpe melee + pausa (`Esc`).
