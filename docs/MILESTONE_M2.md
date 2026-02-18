# Milestone M2: Física simcade + cámara + HUD básico

## Objetivo

Sustituir el movimiento simple del coche por un modelo simcade (grip longitudinal/lateral, transferencia de peso, downforce, drag, ABS/TCS), añadir cámara en tercera persona con offset y FOV dinámicos, y HUD con velocidad, marcha y RPM.

---

## Qué se implementa

- **VehicleTuningData (ScriptableObject):** Parámetros editables (motor, grip, slip angle, peso, downforce, drag, frenos, ABS, TCS, dirección). Presets Grip/Speed vía código (CreateGripPreset / CreateSpeedPreset).
- **SimcadePhysics:** Curvas de fricción (long/lat), transferencia de peso (acelerar/frenar/girar), downforce por v², drag, frenada con bloqueo y ABS opcional, TCS opcional. Expone Speed, SlipAngleDegrees, DownforceN, CurrentGear, Rpm para HUD/debug.
- **VehicleController:** Si existe SimcadePhysics, delega en él; si no, mantiene movimiento simple (M1).
- **FollowCamera:** Seguimiento con damping, offset dinámico por velocidad, FOV por velocidad, opción cockpit.
- **RacingHUD:** Velocidad (km/h), marcha, RPM (y barra opcional); placeholders posición/vuelta para M3. Método `Configure()` para asignar referencias en runtime.
- **RacingSceneSetup:** Añade SimcadePhysics al jugador, crea cámara follow y Canvas+HUD si no existen; opción de asignar VehicleTuningData al jugador.

---

## Archivos creados / modificados

```
Assets/Scripts/
  Vehicle/
    VehicleTuningData.cs   (nuevo)
    SimcadePhysics.cs     (nuevo)
    VehicleController.cs  (modificado: delega en SimcadePhysics)
    FollowCamera.cs       (nuevo)
  UI/
    RacingHUD.cs          (nuevo)
  Core/
    RacingSceneSetup.cs   (modificado: Simcade, cámara, HUD)
docs/
  MILESTONE_M2.md
```

---

## Cómo probarlo

1. Abrir la escena de carrera con **RacingSceneSetup**.
2. Play: el jugador usa **SimcadePhysics**; la cámara sigue al coche con más distancia a alta velocidad y FOV más abierto; el HUD muestra velocidad, marcha y RPM.
3. Crear un **Vehicle Tuning Data:** Right-click en Project > Create > Formula1 > Vehicle Tuning Data. Ajustar valores (p. ej. downforce, grip) y asignarlo en **RacingSceneSetup** > Player Tuning para el jugador generado en runtime.
4. Opcional: en la Main Camera, ajustar **FollowCamera** (offset, offset at speed, FOV min/max, speed for max FOV).

---

## Posibles bugs

| Problema | Causa | Solución |
|----------|--------|----------|
| Coche muy resbaladizo o que no gira | Tuning con poco lateral grip o steer | Subir lateralGrip, maxSteerAngle o steerSpeedReference en VehicleTuningData. |
| Coche se da la vuelta | Rotación X/Z no congelada | Rigidbody Constraints: Freeze Rotation X y Z. |
| HUD en blanco o sin números | Text sin fuente o RacingHUD sin referencias | RacingSceneSetup asigna textos con Configure(); si usas HUD manual, asignar Player Vehicle y los Text en el Inspector. |
| Cámara no sigue | Target no asignado | FollowCamera debe tener Target = jugador; RacingSceneSetup lo asigna si crea la cámara. |

---

## Siguiente paso

**M3:** Checkpoints, vueltas, cronómetro (tiempo por vuelta, mejor vuelta, sectores S1/S2/S3) y anti-cheat de track limits.
