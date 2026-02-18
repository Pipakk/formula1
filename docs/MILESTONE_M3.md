# Milestone M3: Checkpoints + vueltas + cronómetro + sectores

## Objetivo

Sistema de checkpoints a lo largo de la pista, validación de orden (anti-cut), vueltas completadas, tiempos por vuelta y por sector (S1/S2/S3), mejor vuelta, clasificación y transición a pantalla de resultados al completar las vueltas.

---

## Qué se implementa

- **CheckpointTrigger:** Trigger en un collider; tiene checkpointIndex y completingSector (0=S1, 1=S2, 2=S3). Al entrar un coche con RacerIdentity notifica a RaceManager.
- **GreyboxTrackGenerator:** Crea automáticamente 16 checkpoints a lo largo del path (línea de meta = 0, S1 termina en 5, S2 en 10, S3 en 0).
- **RaceManager:** Registro de corredores (RacerIdentity), OnCheckpointPassed con validación de orden (solo se avanza si es el siguiente checkpoint esperado). Tiempos de sector, vuelta, mejor vuelta; clasificación por vueltas y checkpoints; al completar el jugador TotalLaps dispara Results.
- **RacerIdentity:** Componente en cada coche con RacerId (jugador = 0). Se registra en RaceManager al crear el jugador.
- **OutOfBoundsTrigger (opcional):** Marca vuelta inválida si el coche entra en una zona “fuera de pista”.
- **RacingHUD:** Conectado a RaceManager: posición (P1…), vuelta (Lap 1/3), tiempo de vuelta actual, delta respecto a mejor vuelta (verde/rojo).

---

## Archivos creados / modificados

```
Assets/Scripts/
  Race/
    RacerIdentity.cs    (nuevo)
    RaceManager.cs      (nuevo)
  Track/
    CheckpointTrigger.cs   (nuevo)
    OutOfBoundsTrigger.cs (nuevo)
    GreyboxTrackGenerator.cs (modificado: CreateCheckpoints)
  UI/
    RacingHUD.cs        (modificado: posición, vuelta, tiempo, delta)
  Core/
    RacingSceneSetup.cs (modificado: RaceManager, RacerIdentity, HUD race UI)
docs/
  MILESTONE_M3.md
```

---

## Cómo probarlo

1. Escena con **RacingSceneSetup**. Play.
2. Conducir por el circuito pasando los checkpoints en orden. El HUD muestra Lap 1/3, posición P1, tiempo de vuelta y delta.
3. Completar 3 vueltas (cruzar la línea de meta 3 veces). Debe pasar a pantalla de resultados (estado Results).
4. Cortar por el interior sin pasar un checkpoint: no se avanza el siguiente checkpoint (anti-cut).

---

## Posibles bugs

| Problema | Causa | Solución |
|----------|--------|----------|
| No cuenta vueltas | Checkpoints no generados o jugador sin RacerIdentity | Comprobar que el Track tiene hijo Checkpoints y que el jugador tiene RacerIdentity (RacingSceneSetup lo añade). |
| No pasa a Results | RaceManager no existe o TotalLaps distinto | Asegurar que hay RaceManager en escena y TrackDefinition con TotalLaps = 3 (o el valor deseado). |
| Delta siempre vacío | Aún no hay mejor vuelta | El delta se muestra cuando hay al menos una vuelta válida completada con best lap. |
| Trigger no detecta | Collider del coche en otro layer o sin Rigidbody | El coche debe tener Rigidbody; el checkpoint es trigger. GetComponentInParent busca RacerIdentity en el coche. |

---

## Siguiente paso

**M4:** IA con racing line (spline + target speed), 6 bots, lookahead, frenada anticipada, sensores y overtake básico.
