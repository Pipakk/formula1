# Milestone M1: Base project + estado del juego + pista greybox + coche jugador controlable

## Objetivo

Tener un proyecto Unity con arquitectura base, máquina de estados, pista greybox tipo Mónaco y un coche controlable por el jugador.

---

## Qué se implementa

- **Core:** EventBus, GameState, IGameStateHandler, GameStateMachine, estados (Boot, MainMenu, Loading, Countdown, Racing, Results), GameBootstrap.
- **Input:** IVehicleInput, PlayerVehicleInput (teclado + mando).
- **Vehicle:** VehicleController (movimiento simple con Rigidbody), VehiclePlaceholderVisual (cápsula).
- **Track:** TrackDefinition (nombre, vueltas, sectores), GreyboxTrackGenerator (trazado cerrado con segmentos y muros: recta, curvas, túnel, puerto, chicanes, horquilla, desnivel).
- **Setup:** RacingSceneSetup que crea StateMachine, Bootstrap, pista y jugador si no existen.

---

## Archivos creados

```
Assets/Scripts/
  Core/
    GameEventBus.cs
    GameState.cs
    IGameStateHandler.cs
    GameStateMachine.cs
    GameBootstrap.cs
    RacingSceneSetup.cs
    States/
      BootState.cs
      MainMenuState.cs
      LoadingState.cs
      CountdownState.cs
      RacingState.cs
      ResultsState.cs
  Input/
    IVehicleInput.cs
    PlayerVehicleInput.cs
    InputAxisNames.cs
  Vehicle/
    VehicleController.cs
    VehiclePlaceholderVisual.cs
  Track/
    TrackDefinition.cs
    GreyboxTrackGenerator.cs
docs/
  00_DECISIONES_TECNICAS.md
  MILESTONE_M1.md
README.md
.gitignore
```

---

## Cómo probarlo

1. Abrir el proyecto en Unity.
2. Crear escena nueva (File > New Scene).
3. Crear GameObject vacío, añadir componente **RacingSceneSetup**.
4. Guardar escena (p. ej. `Racing`) y añadirla a Build Settings.
5. Play.
6. Comprobar: se crean GameStateMachine, GameBootstrap, Track (greybox) y Player (cápsula). El flujo pasa de Boot a Racing; el coche responde a W/S (acelerar/frenar) y A/D (girar). El coche debe circular sobre el circuito sin atravesar el suelo.

---

## Posibles bugs y cómo depurar

| Problema | Causa probable | Solución |
|----------|-----------------|----------|
| El coche no se mueve | Input no configurado o eje invertido | Revisar Project Settings > Input (Vertical, Horizontal). Revisar PlayerVehicleInput en el jugador. |
| El coche atraviesa el suelo | Colliders en la pista desactivados o sin Rigidbody | GreyboxTrackGenerator crea cubos con Collider por defecto. Asegurar que el jugador tiene Rigidbody y Collider. |
| No aparece la pista | GreyboxTrackGenerator en otro GameObject o desactivado | Comprobar que hay un GameObject con GreyboxTrackGenerator y que está activo; el track se genera en Start(). |
| Error "GameStateMachine not found" | Bootstrap ejecutado antes que RacingSceneSetup o sin StateMachine en escena | RacingSceneSetup crea el StateMachine en su Awake; asegurar que el GameObject con RacingSceneSetup está activo al inicio. |
| El coche se vuelca | Rotación libre en Rigidbody | En el Rigidbody del jugador: Constraints > Freeze Rotation X y Z. |

---

## Siguiente paso

**M2:** Física simcade (grip, downforce, transferencia de peso), cámara follow y HUD básico (velocidad, marcha, RPM).
