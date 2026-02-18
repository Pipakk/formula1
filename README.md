# F1 Urban — Vertical Slice

Juego de carreras tipo Fórmula 1, circuito urbano inspirado en Mónaco. **Simcade**, objetivo 60 FPS @ 1080p en PC.

---

## Setup

1. **Unity:** Abre el proyecto con Unity 2022.3 LTS o superior (recomendado).
2. **Render pipeline:** Proyecto por defecto (Built-in) o URP; los scripts no dependen de un pipeline concreto.
3. **Input:** En *Edit > Project Settings > Input* asegura que existan:
   - **Vertical** (teclado W/S o Left Stick Y)
   - **Horizontal** (teclado A/D o Left Stick X)
   - **Jump** se usa como handbrake por defecto (Space o botón sur del mando).
   - Opcional: crea un axis/botón "Handbrake" y asígnalo en el componente `PlayerVehicleInput`.

4. **Escena de carrera (M1):**
   - Crea una escena nueva (p. ej. `Racing`).
   - Añade un GameObject vacío, nómbralo `SceneSetup`, y añade el script **RacingSceneSetup**.
   - En el Inspector, deja **Create Player If Missing** activado para que se cree automáticamente el coche del jugador y la pista greybox.
   - Añade la escena al Build Settings y ponla como escena por defecto si quieres probar solo la carrera.
   - Play: deberías ver el circuito greybox y un coche placeholder; puedes conducir de inmediato (estado Boot → Racing).

5. **Alternativa manual (sin RacingSceneSetup):**
   - Crea un GameObject con **GameStateMachine** y otro con **GameBootstrap** (asigna la referencia al StateMachine en el Inspector).
   - Crea un GameObject **Track** con **GreyboxTrackGenerator** y **TrackDefinition**.
   - Crea el jugador: GameObject con **Rigidbody** (mass ~700, drag 0.5, Freeze Rotation X/Z), **BoxCollider** (size 1.8 x 0.6 x 4), **PlayerVehicleInput**, **VehicleController** y opcional **VehiclePlaceholderVisual**.
   - En **GameBootstrap**, asigna el GameStateMachine y elige **Initial State After Boot** = Racing.

---

## Controles

| Acción     | Teclado | Mando        |
|-----------|---------|--------------|
| Acelerar  | W       | RT / R2      |
| Frenar    | S       | LT / L2      |
| Girar     | A / D   | Stick izquierdo |
| Handbrake | Space   | Jump (A / X) |

*(Los ejes Vertical/Horizontal están mapeados por defecto en Unity; el handbrake usa "Jump").*

---

## Cómo añadir una pista nueva

1. **Greybox manual:** Crea un GameObject con **GreyboxTrackGenerator**. Ajusta `Road Width`, `Wall Height` y opcionalmente materiales. El script genera el trazado en `Start()`; puedes editar los puntos en `path[]` dentro de `GreyboxTrackGenerator.cs` para cambiar el diseño.
2. **Pista propia:** Sustituye o desactiva **GreyboxTrackGenerator**. Coloca tu malla de pista con colliders. Añade un GameObject con **TrackDefinition** (nombre, vueltas, sectores). En M3 se conectarán checkpoints y sectores a esta definición.
3. **Checkpoints/sectores:** En milestones posteriores se usarán waypoints o nodos hijos del Track para definir sectores S1/S2/S3 y validación de vueltas.

---

## Cómo ajustar la física del coche

- **ScriptableObject Vehicle Tuning Data:** Right-click en Project > Create > Formula1 > Vehicle Tuning Data. Ahí puedes editar:
  - Motor (engine force, top speed hint, RPM)
  - Grip longitudinal/lateral y curva de slip (slip angle peak, falloff)
  - Transferencia de peso (static front, longitudinal/lateral transfer)
  - Aerodinámica (downforce, drag)
  - Frenos (brake force, lock threshold, ABS on/off)
  - TCS (on/off, slip threshold)
  - Dirección (max steer angle, steer speed reference)
- Asigna el asset en **RacingSceneSetup** > Player Tuning (jugador creado en runtime) o en el **SimcadePhysics** del coche en escena.
- Presets: en código existen `VehicleTuningData.CreateGripPreset()` y `CreateSpeedPreset()`; puedes crear assets desde el menú y copiar valores similares.

---

## Estructura de carpetas (Assets)

```
Assets/
  Scripts/
    Core/         EventBus, GameStateMachine, Bootstrap, States, RacingSceneSetup
    Input/        IVehicleInput, PlayerVehicleInput
    Vehicle/      VehicleController, VehiclePlaceholderVisual
    Track/        TrackDefinition, GreyboxTrackGenerator
    Race/         (M3+)
    AI/           (M4+)
    UI/           (M6+)
    Audio/        (M5+)
    Tools/        (M6+)
  Data/           ScriptableObjects (M2+)
  Scenes/
  Materials/      (opcional)
```

---

## Milestones

| Milestone | Contenido |
|-----------|-----------|
| **M1**    | Base project, estado del juego, pista greybox, coche jugador controlable |
| **M2**    | Física simcade (grip, downforce, ABS/TCS), cámara follow, HUD (velocidad, marcha, RPM) |
| **M3**    | Checkpoints, vueltas, cronómetro, sectores S1/S2/S3, anti-cut, Results al terminar |
| M4        | IA racing line, 6 bots |
| M5        | Colisiones, daño ligero, audio |
| M6        | Menú, resultados, opciones, optimizaciones |

---

## Documentación técnica

- **Decisiones técnicas:** `docs/00_DECISIONES_TECNICAS.md`
- **Plan de milestones:** descrito en el documento de especificación del vertical slice.

---

## Licencia y assets

Placeholders (greybox, cápsulas) para desarrollo. No se incluyen assets con licencia propietaria. Para un build final habría que sustituir por arte y audio propios o licenciados.
