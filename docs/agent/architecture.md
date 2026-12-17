# Arquitectura, Nomenclatura y Reglas Técnicas — Sheep Yeet

## 1. Arquitectura y Estructura de Carpetas (`Assets/` y Hexagonal)
Todo lo propio del proyecto vive bajo **`Assets/_Project/`** (el guion bajo lo mantiene arriba en el *Project Window*). Los paquetes o *assets* descargados se dejan aislados en **`Assets/ThirdParty/`** y no se modifican directamente.

La lógica de código vive en `Assets/_Project/Scripts/` siguiendo **Arquitectura Hexagonal (Ports & Adapters)** estricta y principios **SOLID**, dividida en **dos grandes bloques aislados** donde `Infrastructure` depende de `Architecture`, pero `Architecture` no conoce al exterior:

### 1.1 `Architecture/` (El Core)
El corazón del juego. No sabe nada de `MonoBehaviour`, `Rigidbody`, `NavMesh`, `Input System`, UI ni audio de Unity (**prohibido** importar `UnityEngine` o librerías externas).
- **Blindaje del compilador (`.asmdef`):** `Architecture/` y `Infrastructure/` tienen su propio *Assembly Definition*. El de `Architecture/` lleva marcada la opción **`No Engine References`** para impedir errores de dependencia en compilación.
- Contiene **4 subcarpetas estrictas**:
  - **`Model/`:** Objetos puros e inmutables (`record`, `readonly struct` y `enum`: `Sheep`, `SheepType`, `PlayerState`, `RoundState`, `UfoState`, `Score`, `ForceVector`, `TimerSeconds`). Cero lógica orquestadora.
  - **`Domain/`:** Reglas y servicios puros sobre `Model/` (combos de abducción, multiplicadores por distancia/rebote, reglas de peso e impulso, condiciones de fin de ronda).
  - **`Operations/`:** Acciones del sistema bajo `IOperation<I, O>` (`AbductSheepOperation`, `LaunchSheepOperation`, `StartRoundOperation`, `TickRoundTimerOperation`, `HitPlayerByFarmerOperation`).
  - **`Ports/`:** Interfaces atómicas divididas en subcarpetas espejo:
    - `Ports/In/`: Entrada de datos (`IInputReader`, `IAbductionSensor`, `IRoundTrigger`).
    - `Ports/Processing/`: Transformación o validación (`IForceCalculator`, `ISheepPayloadMapper`).
    - `Ports/Out/`: Salida hacia el motor (`IPhysicsImpulseApplier`, `ISheepSpawner`, `IUfoBeamController`, `IAudioPlayer`, `IHudDisplay`).

### 1.2 `Infrastructure/` (El Exterior — Unity)
Todo lo que se comunica con Unity (físicas, colisiones, IA de navegación, UI, audio, entrada y configuración):
- **`Adapters/In/`:** `UnityInputReader`, `UfoBeamTriggerAdapter`, `FarmerHitTriggerAdapter`.
- **`Adapters/Processing/`:** `Vector3ForceMapper`.
- **`Adapters/Out/`:** `RigidbodyImpulseApplier`, `NavMeshFarmerAdapter`, `DynamicPitchAudioPlayer`, `UnityHudDisplay`, `LowPolySheepSpawner`.
- **`Config/`:** Clases envoltorio o enlaces a los `ScriptableObjects` de balanceo.
- **`Composition/`:** `GameBootstrapper.cs` (único punto de arranque e inyección manual de dependencias).

### 1.3 Árbol de Directorios
```text
Assets/
├── _Project/
│   ├── Art/                      # Todo lo visual creado o adaptado por el equipo
│   │   ├── Materials/            # Materiales (prefijo M_)
│   │   ├── Models/               # Modelos 3D (.fbx / .blend)
│   │   ├── Textures/             # Texturas y color atlas
│   │   └── Animations/           # Animators y clips
│   ├── Audio/
│   │   ├── SFX/                  # Balidos, golpes, abducción, explosiones (prefijo SFX_)
│   │   └── Music/
│   ├── Prefabs/                  # Prefabs modulares (prefijo P_)
│   │   ├── Sheep/
│   │   ├── Environment/
│   │   └── UI/
│   ├── Scenes/                   # Sandbox (pruebas) y MainGame
│   ├── ScriptableObjects/        # Datos balanceables (prefijo SO_: SheepConfig, RoundConfig)
│   ├── Scripts/                  # Arquitectura Hexagonal
│   │   ├── Architecture/         # C# PURO (.asmdef con No Engine References)
│   │   │   ├── Model/
│   │   │   ├── Domain/
│   │   │   ├── Operations/
│   │   │   └── Ports/
│   │   │       ├── In/
│   │   │       ├── Processing/
│   │   │       └── Out/
│   │   └── Infrastructure/       # Adaptadores Unity (.asmdef -> referencia Architecture)
│   │       ├── Adapters/
│   │       │   ├── In/
│   │       │   ├── Processing/
│   │       │   └── Out/
│   │       ├── Config/
│   │       └── Composition/      # GameBootstrapper.cs
│   └── Tests/
│       └── EditMode/             # Tests unitarios NUnit para Model, Domain y Operations
└── ThirdParty/                   # Assets descargados (no editar aquí dentro)
```

---

## 2. Reglas de Nomenclatura, Assets y Clean Code (ISP y SRP)
1. **Objetos de Negocio (`Architecture/Model/`):** Sustantivos puros en `PascalCase`, sin prefijos técnicos (`Sheep`, `SheepType`, `Score`, `RoundState`, `UfoState`). Priorizar `record`, `readonly struct` y `enum` inmutables.
2. **Lógica de Dominio (`Architecture/Domain/`):** Servicios puros que operan sobre `Model/` (`AbductionScoreRule`, `LaunchForceCalculator`, `ComboTracker`).
3. **Puertos (`Architecture/Ports/`):** Interfaces atómicas siguiendo el patrón **`I<Entidad><Acción/Rol>`** (`IInputReader`, `IPhysicsImpulseApplier`, `IAudioPlayer`, `IHudDisplay`).
4. **Casos de Uso (`Architecture/Operations/`):** Clases con sufijo **`Operation`** implementando `IOperation<I, O>` (`AbductSheepOperation`, `LaunchSheepOperation`, `StartRoundOperation`).
5. **Adaptadores (`Infrastructure/Adapters/`):** Clases concretas **`<Tecnología/Componente><NombreDelPuerto>`** sin la `I` (`UnityInputReader`, `RigidbodyImpulseApplier`, `DynamicPitchAudioPlayer`, `UnityHudDisplay`).
6. **Tests (`Tests/EditMode/`):** Nomenclatura espejo + sufijo **`Test`** (`AbductSheepOperationTest`, `LaunchSheepOperationTest`). Implementados con NUnit.
7. **Prefijos de Assets:**
   - Prefabs: `P_` (`P_Sheep_Normal`, `P_Ufo`)
   - Materiales: `M_` (`M_Sheep_Explosive`, `M_Ufo_Beam`)
   - ScriptableObjects: `SO_` (`SO_SheepConfig`, `SO_RoundConfig`)
   - Efectos de sonido: `SFX_` (`SFX_Baa_High`, `SFX_Abduct`)
8. **Unity Performance:**
   - Métodos cortos y claros; comentar solo el *porqué*, no el *qué*.
   - Cachear referencias de componentes en `Awake()`; nunca usar `GetComponent` en `Update()` o `FixedUpdate()`.
   - `FixedUpdate()` reservado exclusivamente para físicas (`Rigidbody`).

---

## 3. Inversión de Dependencias (Pure DI) y Capas de Física
- **Pure DI:** Los servicios y operaciones de `Architecture/` reciben todos sus puertos por constructor (`private readonly`). En los `MonoBehaviour` de `Infrastructure/` se usa un método explícito `Initialize(...)` llamado desde `GameBootstrapper.cs`.
- **Composition Root (`GameBootstrapper.cs`):** Es el único lugar autorizado para leer los `ScriptableObjects` de `ScriptableObjects/`, instanciar operaciones y conectar adaptadores.
- **Layers y Physics Collision Matrix:** Definir y usar capas explícitas en lugar de depender de strings con `CompareTag(...)`:
  - `Player` | `Sheep` | `Farmer` | `UfoBeam` | `Ground` | `Hazards`
