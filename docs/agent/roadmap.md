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
   - Hacer la embestida más fuerte (o variable).
   - **Detalle técnico detectado:** cuando el Player está quieto se nota el empujón, pero cuando está en movimiento casi no se nota (causa probable: `PlayerMovement.FixedUpdate()` está sobrescribiendo `rb.linearVelocity` justo después del golpe, igual que pasaba con `SheepMovement` antes de añadir `Stun`!).
2. **Oveja Pesada (`Heavy`):**
   - Darle una vuelta de diseño para que aporte algo divertido en vez de ser solo un estorbo pesado (por ejemplo: que no se la pueda llevar el OVNI o que al lanzarla aplaste/empuje a otras).
3. **Cabra Embiste Ovejas (`ChargeSheepGoat`):**
   - Volverla aún más loca/agresiva en ciertos momentos (menor cooldown o ráfagas de embestidas seguidas).
4. **Ovejas pendientes de ajuste fino:** `Bouncy` (rebotona) y `Balloon` (globo).
