using UnityEngine;
using Formula1.Core.States;

namespace Formula1.Core
{
    /// <summary>
    /// Punto de entrada del juego. Debe existir en la primera escena (o en una escena Boot).
    /// Inicializa la state machine, registra estados y hace la transición inicial.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameStateMachine stateMachine;
        [SerializeField] private GameState initialStateAfterBoot = GameState.Racing;

        private void Awake()
        {
            if (stateMachine == null)
                stateMachine = FindFirstObjectByType<GameStateMachine>();

            if (stateMachine == null)
            {
                Debug.LogError("[GameBootstrap] GameStateMachine no encontrado.");
                return;
            }

            RegisterStates();
            stateMachine.TransitionTo(GameState.Boot);
        }

        private void OnEnable()
        {
            GameEventBus.OnGameBootFinished += OnBootFinished;
        }

        private void OnDisable()
        {
            GameEventBus.OnGameBootFinished -= OnBootFinished;
        }

        private void RegisterStates()
        {
            stateMachine.Register(new BootState());
            stateMachine.Register(new MainMenuState());
            stateMachine.Register(new LoadingState());
            stateMachine.Register(new CountdownState(stateMachine, this));
            stateMachine.Register(new RacingState());
            stateMachine.Register(new ResultsState());
        }

        private void OnBootFinished()
        {
            stateMachine.TransitionTo(initialStateAfterBoot);
        }
    }
}
