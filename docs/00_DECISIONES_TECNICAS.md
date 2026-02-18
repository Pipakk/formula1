# Documento de Decisiones Técnicas — Vertical Slice F1 Urban

**Rol:** Director Técnico / Lead Gameplay Engineer  
**Alcance:** Vertical slice jugable, circuito urbano tipo Mónaco, simcade  
**Fecha:** Febrero 2025

---

## 1. Motor elegido: **Unity**

### Por qué Unity (tradeoffs)

| Criterio | Unity | Unreal | Decisión |
|----------|--------|--------|----------|
| **Físicas** | PhysX integrado, WheelCollider maduro para vehículos; fácil extender con modelo custom (grip, downforce). Documentación abundante para simcade. | Chaos Vehicles potente pero más pesado; integración custom más costosa. | Unity: iteración rápida en curva de fricción y transferencia de peso. |
| **Tooling / pipeline** | Prefabs, ScriptableObjects, Addressables opcionales. C# refactor seguro, tests con NUnit. Editor extensible (custom inspectors, gizmos). | Blueprints + C++; datos en DataAssets/DataTables. Mejor para equipos grandes con artistas en Blueprints. | Unity: data-driven con SO, menos fricción para un slice pequeño. |
| **Rendimiento target** | 60 FPS @ 1080p en gama media alcanzable con URP, LOD y pooling; profiling con Profiler y Frame Debugger. | Mejor gráfico out-of-the-box; para 1080p/60 en mid-range a veces exige más tuning. | Unity: margen suficiente para hit target sin sacrificar tiempo en optimización prematura. |
| **Equipo / curva** | Un programador puede llevar gameplay + algo de tooling. C# estándar. | Más peso en configuración y en C++ si se va a bajo nivel. | Unity: adecuado para vertical slice con entrega por fases. |

**Resumen:** Unity permite concentrarse en gameplay (física simcade, IA, carrera) y en tooling interno (gizmos, overlays, ghost lap) con menos fricción que Unreal para este alcance y equipo típico de slice.

---

## 2. Objetivo del vertical slice

### Qué SÍ incluye

- Un circuito urbano **original** inspirado en Mónaco: horquilla, túnel, puerto, chicanes, tramos estrechos, desniveles.
- **Gameplay core:** 1 jugador + 6–10 coches IA; carrera 3–5 vueltas; salida (lanzada o semáforo); posiciones, adelantamientos, colisiones.
- **Cronometraje:** tiempo por vuelta, mejor vuelta, sectores S1/S2/S3; checkpoints y control de track limits (anti-cut).
- **Vehículo simcade:** grip long/lateral, transferencia de peso, downforce, drag, frenada con bloqueo, ABS/TCS opcionales; 2 presets (Grip/Speed) + datos editables (ScriptableObject).
- **Cámara:** follow 3ª persona con damping y offset dinámico; cockpit opcional; FOV por velocidad.
- **UI/HUD:** velocidad, marcha, RPM, posición, mini leaderboard, contador de vueltas, lap time + delta, indicador de daño.
- **Daño ligero:** visual opcional; funcional (golpe fuerte → reducción de top speed o grip temporal).
- **Audio mínimo:** motor por RPM, derrapes, impactos.
- **Arquitectura:** capas (Core, Input, Vehicle, AI, Track, Race, UI, Audio, Tools); state machine (Boot → MainMenu → Loading → Countdown → Racing → Results); data-driven; eventos para desacoplar.
- **IA de carreras:** racing line (spline + target speed), lookahead, frenada anticipada, sensores (raycast), evasión y overtake simple; perfiles (aggression, skill, mistake chance); sin rubber banding por defecto.
- **Rendimiento:** 60 FPS estable; pooling, pocas allocs/frame; opciones de calidad Low/Med/High.
- **Tooling:** overlay debug (speed, slip, downforce, target IA, racing line); gizmos de pista (checkpoints, sectores, límites); ghost lap opcional.

### Qué NO incluye (fuera de scope del slice)

- Multiplayer (ni rollback ni client-server).
- Modelo de daño avanzado (deformación, piezas).
- Pit stops, neumáticos y degradación.
- Clima dinámico y trazada mojada.
- Safety car, banderas (salvo la lógica mínima para “carrera válida”).
- Más de un circuito o más de una clase de coche.
- Licencias o assets finales (se usan placeholders: greybox, cápsulas/cubos para coches).

---

## 3. Target técnico

- **Plataforma:** PC (Windows).
- **Rendimiento:** 60 FPS estable, 1080p.
- **Hardware de referencia:** gama media (equivalente a GTX 1060 / RX 580, 4 GB VRAM, 4 núcleos).
- **Estilo de conducción:** **simcade** — sensación realista (grip, peso, downforce) pero divertida y accesible (asistencia opcional, no simulación de daño compleja).

---

## 4. Riesgos técnicos y mitigación

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| **Física inestable o “flotante”** | Sensación de conducción pobre. | Modelo explícito: curvas de fricción (long/lat), transferencia de peso por eje, downforce por velocidad; tuning vía ScriptableObjects; tests unitarios para fórmulas (grip, slip angle). |
| **IA bloqueante o poco creíble** | Carreras aburridas o frustrantes. | Racing line con target speed por curva; sensores delanteros/laterales; máquina de estados simple (follow / overtake / avoid); perfiles de piloto (aggression, skill) y dificultad sin cheats; pruebas con 6–10 bots desde M4. |
| **60 FPS no alcanzado** | No cumple target. | URP; pooling de partículas/impactos; evitar alloc en Update/FixedUpdate; LOD o culling en pista; perfiles Low/Med/High; medición desde M2. |
| **Track limits y anti-cut inconsistentes** | Ventaja injusta o sensación de bug. | Checkpoints obligatorios + sectores; raycast o volumen para “fuera de pista”; penalización clara (invalidar sector/vuelta); gizmos para validar colocación de checkpoints. |
| **Estado del juego enredado** | Bugs en flujo (menú → carrera → resultados). | State machine explícita (Boot → MainMenu → Loading → Countdown → Racing → Results); un único punto de verdad; eventos entre estados; tests de flujo donde aplique. |
| **Código acoplado (“God Objects”)** | Difícil extender a más pistas/coches. | Capas definidas (Core, Vehicle, AI, Track, Race, UI, Audio, Tools); eventos para gameplay/UI/audio; configs en assets; revisión por milestone. |
| **Placeholders que frenan iteración** | Pérdida de tiempo en arte demasiado pronto. | Greybox con primitivas; coches como cápsulas/cubos; documentar “cómo añadir pista nueva” y “cómo ajustar física” en README. |

---

## 5. Siguiente paso

Cuando se indique **“GO”**, se iniciará la creación del proyecto según el **plan de milestones (M1–M6)** definido en el alcance, empezando por **M1: Base project + estado del juego + pista greybox + coche jugador controlable**.

---

*Documento vivo: se actualizará si cambian motor, target o alcance del vertical slice.*
