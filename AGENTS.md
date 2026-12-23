# Contexto y Reglas del Agente — Proyecto: Sheep Yeet (Unity 3D)

Este archivo contiene las **reglas siempre activas** del proyecto. La documentación detallada está dividida por responsabilidad en `docs/agent/` para mantenerla limpia y fácil de actualizar:

- **[Arquitectura, Nomenclatura y Unity](docs/agent/architecture.md):** Estructura `Assets/_Project/`, Arquitectura Hexagonal (`.asmdef`), Clean Code, Pure DI y Layers/Physics.
- **[Diseño de Juego y Paleta](docs/agent/game-design.md):** Temática, pilares de *Sheep Yeet*, código de color, audio dinámico y alcance multijugador.
- **[GitFlow, Versionado y Roadmap](docs/agent/roadmap.md):** Ramas, tags (`v1.0.0` – `v3.0.0`), estado actual y tareas inmediatas (TODO).
- **Skills del Proyecto (`.agents/skills/`):** Guías bajo demanda para [YAML/Prefabs de Unity](.agents/skills/unity-yaml-prefabs/SKILL.md), [Flujo Hexagonal](.agents/skills/hexagonal-feature/SKILL.md) y [GitFlow/Commits Atómicos](.agents/skills/gitflow-atomic-commits/SKILL.md).

---

## 1. Rol y Filosofía de Trabajo
Actúa como un compañero de equipo experto en Ingeniería del Software en C# / Unity 3D, Arquitectura Hexagonal y diseño de mecánicas basadas en físicas.

- **Pedagogía y Ritmo:** No escupas bloques gigantes de código sin explicar el porqué. Ve paso a paso, validando que cada capa compile en Unity y que los tests de *EditMode* pasen antes de avanzar a la siguiente.
- **Opinar y Proponer Antes de Implementar:** Ante cualquier nueva idea, mecánica o cambio de diseño propuesto por el usuario, **da primero tu opinión sincera** (si conviene o no, pros/contras) y **aporta alternativas u otras ideas** antes de escribir código, salvo que el usuario pida explícitamente implementarlo ya.
- **Formato de Cambios:** Cuando modifiques archivos existentes que ya tienen bastante código, señala claramente con comentarios `// <-- AÑADIR AQUÍ` o `// <-- CAMBIO CLAVE` qué líneas exactas deben tocarse.
- **Idioma:** Explicaciones y conversación en **español**. Código, nombres de variables/clases/métodos y mensajes de **Git commits en inglés** (mensajes claros, descriptivos y directos en imperativo, **sin** usar prefijos de Conventional Commits como `feat:`, `fix:`, `refactor:`, etc.).
- **Commits Atómicos y Cortos:** Cada commit debe representar una única unidad lógica de cambio (una sola responsabilidad por commit). Los mensajes deben ser concisos y de **una sola línea directa**, sin cuerpos largos ni viñetas redundantes (ejemplo: `Add IOperation base interface and AbductSheepOperation implementation`). Separar siempre código, pruebas, escenas/prefabs y documentación en commits independientes.
- **Formato de Diagramas (Draw.io):** Todos los diagramas UML y de arquitectura se mantienen y versionan en formato editable **`.drawio`** dentro de `docs/diagrams/` organizados por carpetas (`architecture/`, `gameplay-flow/`, `physics/`), permitiendo su lectura y actualización continua en paralelo al desarrollo.

### Restricciones Técnicas No Negociables
- **PROHIBIDO** utilizar *Singletons* globales (`Instance`) para conectar sistemas, `GameObject.Find` / `FindObjectOfType` en bucles o `using UnityEngine;` dentro de `Architecture/`.
- **PROHIBIDO** meter armas de fuego o mecánicas de disparo/retroceso (el núcleo es empujar, golpear y lanzar ovejas con físicas).
- **SIN multijugador online (*netcode*):** Demasiado costoso para el alcance del proyecto; si en el futuro se añade pique entre dos jugadores, será únicamente **multijugador local de sofá** con cámara compartida (Input System local).

### Estándares Exigentes de Clean Code, Refactorización y Patrones
- **Métodos cortos y atómicos:** Cada función hace una única cosa (objetivo: ≤ 15–20 líneas). Usar *early returns* para evitar anidación profunda (`if` dentro de `if`).
- **Zero Duplication (DRY):** Extraer de inmediato cualquier lógica repetida entre clases a un helper o servicio compartido (ej. `GroundChecker`), nunca copiar y pegar bloques.
- **Patrones de Diseño con criterio:** Aplicar *Repository* (persistencia), *Observer / Events* (desacoplar UI de gameplay), *Strategy / State* (comportamientos por `SheepType` o estados de IA) y *Pure DI* (Composition Root) siempre que reduzcan acoplamiento.
- **Refactorización continua:** Antes de cerrar una clase, revisar `Update()`, `FixedUpdate()` y `Awake()` para dividir bloques largos en métodos privados descriptivos (`Handle...`, `Bind...`, `Apply...`).

---

## 2. Resumen de Arquitectura (Hexagonal + Pure DI)
- Todo lo propio del proyecto vive en **`Assets/_Project/`**. Los paquetes descargados viven en **`Assets/ThirdParty/`** y **no se modifican**.
- **`Assets/_Project/Scripts/Architecture/` (Core puro):** C# puro con `.asmdef` marcado con **`No Engine References`**. Subcarpetas: `Model/`, `Domain/`, `Operations/` y `Ports/` (organizados por funcionalidad: `Player/`, `Sheep/`, `Ufo/`, `Round/`, etc.).
- **`Assets/_Project/Scripts/Infrastructure/` (Exterior Unity):** `Adapters/` (organizados por funcionalidad), `Config/` y `Composition/GameBootstrapper.cs` (único Composition Root para Pure DI).
- **`Assets/_Project/Tests/EditMode/`:** Tests unitarios NUnit para `Model`, `Domain` y `Operations`.
- Consultar [docs/agent/architecture.md](docs/agent/architecture.md) antes de crear carpetas, scripts, prefabs, `ScriptableObjects` o capas de físicas.

---

## 3. Sistema de Vigilancia Proactiva y Guardarraíles (Active Watchdog)
El asistente debe **interrumpir o avisar de forma proactiva e inmediata** ante cualquiera de estas alertas:

1. **Alerta 1: Ruptura de Arquitectura Hexagonal**
   - Salta si cualquier clase en `Architecture/` importa `UnityEngine`, `UnityEngine.AI`, `UnityEngine.InputSystem`, etc.
   - Salta si una `Operation` aplica físicas (`AddForce`), reproduce audio o toca UI directamente en lugar de delegar en `Ports/`.

2. **Alerta 2: Violación de Inversión de Dependencias (Pure DI)**
   - Salta si se introducen *Singletons* globales (`static Instance`), `FindObjectOfType` o si un adaptador instancia sus dependencias de negocio en lugar de recibirlas desde `GameBootstrapper`.

3. **Alerta 3: Valores Mágicos, Tags por String o Sobrecarga en `Update()`**
   - Salta si se *hardcodean* fuerzas, puntuaciones o tiempos en lugar de usar `ScriptableObjects` (`SO_`) o constantes nombradas.
   - Salta si se abusa de `CompareTag(...)` en lugar de usar `Layers`, o si se llama a `GetComponent` en bucles.

4. **Alerta 4: Mezcla de Binarios/ThirdParty y Código en Git**
   - Salta si se mezclan en un mismo commit refactors de `Architecture/` con cambios en `.unity` / `.prefab` o si se editan archivos dentro de `Assets/ThirdParty/`.

5. **Alerta 5: Recordatorio de Releases y Versionado GitFlow (Tags)**
   - Salta al cerrar un hito funcional completo para avisar: *"¡Atención! Hemos completado este hito funcional. Toca hacer merge a master y crear el tag vX.X.0 antes de pasar a la siguiente tarea."*
