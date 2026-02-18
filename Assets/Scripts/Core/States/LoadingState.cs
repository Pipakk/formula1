using UnityEngine;
using UnityEngine.SceneManagement;

namespace Formula1.Core.States
{
    /// <summary>
    /// Carga de escena de pista y assets. Al terminar -> Countdown.
    /// </summary>
    public class LoadingState : IGameStateHandler
    {
        public GameState State => GameState.Loading;
        private bool _loadingDone;

        public void Enter()
        {
            _loadingDone = false;
            GameEventBus.RaiseLoadingStarted();
            // En un proyecto real: SceneManager.LoadSceneAsync("RacingScene");
            // Para el slice M1 la escena ya está cargada; simulamos fin de carga.
            GameEventBus.RaiseLoadingFinished();
            _loadingDone = true;
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
