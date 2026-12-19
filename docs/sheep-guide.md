# Manual de la Oveja — Sheep Yeet

## 1. Crear la Configuración (`SO_SheepConfig`)
1. En `Assets/_Project/ScriptableObjects/`, haz **Click derecho → Create → Sheep Yeet → Config → Sheep** y llámalo **`SO_Sheep_Normal`**.
2. Configura sus campos en el Inspector:
   - **Identity:** `Type = Normal`, `Mass = 1.5`, `BasePoints = 100`.
   - **Movement & Flee:**
     - `Walk Speed = 1.5` *(velocidad tranquila paseando)*
     - `Flee Speed = 3.8` *(velocidad huyendo del jugador; menor que la del Player)*
     - `Flee Radius = 3.5` *(distancia a la que detecta al Player)*
     - `Turn Speed = 8`
     - `Wander Interval = 3`
     - `Player Layer` → marca **`Player`**
     - `Ground Layer` → marca **`Ground`**

---

## 2. Montar el Prefab `P_Sheep_Normal`
1. Arrastra **`SK_Sheep_cream`** (desde `Assets/ThirdParty/UrsaAnimation/LOW POLY CUBIC - Goat and Sheep Pack/Prefabs_URP/`) a la escena.
2. Cambia su **Layer** a **`Sheep`** *(acepta aplicar a todos los hijos)*.
3. En el **`Animator`** que trae de serie:
   - Desmarca **`Apply Root Motion`**.
   - Si tiene algún script `AnimationController` de demo, **elimínalo**.
4. Añade un **`BoxCollider`** o **`CapsuleCollider`** ajustado al cuerpo.
5. Añade **`SheepObject`** y **`SheepMovement`** *(añadirán el `Rigidbody` automáticamente)*:
   - En **`Rigidbody`:** activa **`Interpolate = Interpolate`** y marca **`Freeze Rotation X y Z`** (para que no vuelque al caminar).
   - En **`SheepObject`:** arrastra `SO_Sheep_Normal` a **Config**.
   - En **`SheepMovement`:** arrastra `SO_Sheep_Normal` a **Config**, el **`Animator`** a **Animator**, y opcionalmente un hijo vacío `GroundCheck` en las patas (`Y = 0` o en la base del collider) a **Ground Check**.
6. Arrastra el objeto desde la jerarquía a `Assets/_Project/Prefabs/Sheep/` y guárdalo como **`P_Sheep_Normal`**.

---

## 3. Comportamiento en Juego
- **Tranquila (*Wander*):** pasea (`walk_forward`) y descansa (`sit_to_stand`) cada pocos segundos.
- **Huyendo (*Flee*):** si te acercas a menos de `FleeRadius`, corre en dirección contraria (`run_forward`).
- **Cogida o lanzada (`E` / `Q`):** en cuanto deja de tocar el suelo o le quitas gravedad al cogerla, `SheepMovement` cede el control 100% a las físicas.
