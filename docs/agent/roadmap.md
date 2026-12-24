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
- **Estado actual:** Prototipo jugable en `develop` (tag `v0.0.1` en `master`) con jugador, mando Xbox, corral con puntuación, 5 variantes de ovejas y 3 variantes de cabras con etiquetas en español para testeo.
- **Paso actual:** Ajustar variantes pendientes antes de pasar al evento del OVNI.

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
   - Añadir barra/slider de carga o fuerza para golpes melee (similar al de lanzamiento), además de ajustar rotaciones de agarre y sonidos por arma (`BaseballBat`, `FryingPan`, `ToyHammer`).
