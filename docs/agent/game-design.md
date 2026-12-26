# Diseño de Juego, Temática y Paleta — Sheep Yeet

## 1. Identidad y Pilares
- **Identidad y Tono:** Juego 3D de humor absurdo y estilo *low-poly* colorido (referentes: *Goat Simulator* / *Flock!*).
- **Premisa:** El jugador controla a un bicho diminuto (ardilla, mapache o alienígena enano) al servicio de un OVNI gigante. **Sin armas de fuego ni barras de vida:** todo se resuelve empujando, lanzando y provocando reacciones en cadena físicas para **meter ovejas en el rayo abductor** antes de que se acabe el tiempo.
- **Escenario vertical ("arena de expulsión"):** Pendientes, precipicios, rampas, aspas de molino girando, ventiladores gigantes y trampolines.
- **"Baloncesto / Billar de ovejas" en 3D:** El OVNI se mueve por el cielo proyectando un cono de luz verde (`Trigger` con fuerza `Vector3.up` y giro). Encestar desde lejos o tras rebote contra un molino/granero multiplica la puntuación.

---

## 2. Código de Color (Lectura Inmediata en 3D)
- **Escenario (fondo calmado):** Tonos cálidos y ligeramente desaturados (verde oliva/musgo suave en el césped, madera marrón en granero y molinos). Se recomienda usar una textura de paleta (**color atlas**) en `Art/Textures/` para compartir material y mejorar rendimiento.
- **Ovejas (`SheepType`):**
  - **Normal** — Blanco crema cálido (ligera, pasa a *ragdoll* con poca gravedad al mínimo golpe).
  - **Pesada / Metálica** — Gris acero oscuro metálico (requiere más impulso o cadena de impactos).
  - **Globo / Helio** — Azul cian o rosa chicle brillante (flota girando hacia el cielo).
  - **Explosiva** — Rojo vivo o naranja intenso (genera `AddExplosionForce` en cadena).
  - **Elástica** — Amarillo lima o verde neón (rebota como pelota de pinball).
- **OVNI y Rayo Abductor:** Platillo gris plata oscuro con luces y cono de luz translúcido verde alienígena (`#39FF14`).
- **Granjero (peligro móvil):** Mono vaquero azul oscuro + camisa roja o gorra llamativa. Persigue con `NavMeshAgent` y una escoba; manda al jugador por los aires en *ragdoll* sin matarlo.
- **UI / HUD:** Blanco con borde o sombra oscura.

---

## 3. Audio y Alcance Multijugador
- **Audio cómico dinámico:** El *pitch* del balido escala según la velocidad del `Rigidbody` de la oveja.
- **Multijugador opcional futuro (solo local):** Sin *netcode* online; será local en el mismo PC en **pantalla dividida** (Input System local con `PlayerInput`) y dos modos elegibles: **Cooperativo** y **Versus 1v1**.
