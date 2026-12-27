# Catálogo de Assets de Terceros — Sheep Yeet

Todos los paquetes externos están aislados en `Assets/ThirdParty/` y **no se modifican directamente**. Para crear variantes propias (por ejemplo, materiales de colores por `SheepType` o prefabs con físicas), se duplican o referencian dentro de `Assets/_Project/`.

---

## 1. Assets Importados y Verificados

| Categoría | Paquete | Autor | Enlace Asset Store | Ruta Local | Estado / Compatibilidad URP | Uso previsto en *Sheep Yeet* |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Ovejas y Cabras** | Animated Goat and Sheep - 3D low poly - FREE | UrsaAnimation | [Unity Asset Store](https://assetstore.unity.com/packages/3d/characters/animals/animated-goat-and-sheep-3d-low-poly-free-251910) | `Assets/ThirdParty/UrsaAnimation/LOW POLY CUBIC - Goat and Sheep Pack/` | Importado. Usar `Prefabs_URP/` y `Material_URP/` (shader URP Lit verificado). | Base para las ovejas (`SK_Sheep_cream`, `SK_Sheep_white`, `SK_Sheep_dark`) y animaciones/ragdoll. |
| **OVNI** | UFO Battleship | FlexUnit | [Unity Asset Store](https://assetstore.unity.com/packages/3d/vehicles/space/ufo-battleship-289193) | `Assets/ThirdParty/FlexUnit/UFO_Battleship/` | Importado. Usar `URP/Prefabs/` (`UFO_Color1..3`) y `URP/Materials/` (shader URP Lit verificado). | Platillo volante del rayo abductor (`P_Ufo` en `_Project/Prefabs/`). |
| **Props / Golpeo** | Funny Weapons Free - Low Poly 3D Models Pack | ithappy | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/guns/funny-weapons-free-low-poly-3d-models-pack-422982) | `Assets/ThirdParty/ithappy/Funny_Weapons_Free/` | Importado. Preconfigurado para URP por defecto (shader URP Lit verificado). | Usar únicamente props de golpeo cuerpo a cuerpo / escudo (`Toy Hammer`, `Toilet Seat`) y `Functional_Elements`. **No usar armas de fuego/disparo.** |
| **Partículas / VFX** | Cartoon FX Remaster Free | Jean Moreno (JMO) | [Unity Asset Store](https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565) | `Assets/ThirdParty/JMO Assets/Cartoon FX Remaster/` | Importado en `ThirdParty/`. | Efectos de partículas para explosiones (`ExplosiveSheep`), impactos y feedback visual. |
| **Entorno / Edificios** | Pandazole LowPoly Asset Bundle | Pandazole | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/pandazole-lowpoly-asset-bundle-226938) | `Assets/ThirdParty/Pandazole_Lowpoly_Asset_Bundle/` | Importado en `ThirdParty/`. Sus 6 materiales se convirtieron de Built-In `Standard` a `URP Lit`. | Edificios, vallas y props de entorno para el rancho/corral y el escenario. |
| **Personajes (Player)** | Creative Characters - Free Animated Pack | ithappy | [Unity Asset Store](https://assetstore.unity.com/packages/3d/characters/humanoids/creative-characters-free-animated-pack-304841) | `Assets/ThirdParty/ithappy/Creative_Characters_FREE/` | Importado en `ThirdParty/`. Preconfigurado para URP (`URP Lit` verificado) con rig Humanoid y personalizador modular. | Modelo visual modular y animaciones de caminar/correr/idle para `Player` (J1) y `Player2` (J2). |

---

## 2. Assets Opcionales (No Importados)

| Categoría | Paquete | Autor | Enlace Asset Store | Estado |
| :--- | :--- | :--- | :--- | :--- |
| **Armas (Opcional)** | Weapons FREE - Low Poly 3D Models Pack | ithappy | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/weapons/weapons-free-low-poly-3d-models-pack-260492) | No importado actualmente en el proyecto. |

---

## 3. Notas de Limpieza y Render Pipeline
- El proyecto utiliza **Universal Render Pipeline (URP)**.
- Se han eliminado las variantes `Built-In` / `Standard` y `HDRP` de `Assets/ThirdParty/` (incluida la carpeta `Render_Pipeline_Convert/` y la escena de demo `Scenes/Demonstration.unity` de `Creative_Characters_FREE/`) para dejar únicamente las versiones compatibles con URP.
- Se ha eliminado la carpeta de ejemplo `Assets/TutorialInfo/` y `Assets/Readme.asset` del template inicial de Unity.
