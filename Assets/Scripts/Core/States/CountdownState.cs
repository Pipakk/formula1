using System.Collections;
using UnityEngine;

namespace Formula1.Core.States
{
    /// <summary>
    /// Cuenta atrás 3-2-1-GO. Al terminar -> Racing y RaiseCountdownFinished.
    /// </summary>
    public class CountdownState : IGameStateHandler
    {
        public GameState State => GameState.Countdown;

        private const int CountdownSeconds = 3;
        private GameStateMachine _machine;
        private MonoBehaviour _runner;

        public CountdownState(GameStateMachine machine, MonoBehaviour runner)
        {
            _machine = machine;
            _runner = runner;
        }

        public void Enter()
        {
            GameEventBus.RaiseCountdownStarted();
            _runner.StartCoroutine(CountdownRoutine());
        }

        private IEnumerator CountdownRoutine()
        {
            for (int i = CountdownSeconds; i >= 1; i--)
            {
                GameEventBus.RaiseCountdownTick(i);
                yield return new WaitForSeconds(1f);
            }
            GameEventBus.RaiseCountdownTick(0); // GO
            GameEventBus.RaiseCountdownFinished();
            _machine.TransitionTo(GameState.Racing);
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
