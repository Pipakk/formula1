using UnityEngine;

namespace Formula1.Core.States
{
    /// <summary>
    /// Estado inicial: carga de servicios, inicialización. Al terminar pasa a MainMenu o directamente a Loading/Racing en el slice.
    /// </summary>
    public class BootState : IGameStateHandler
    {
        public GameState State => GameState.Boot;

        public void Enter()
        {
            // Inicialización mínima: calidad, tiempo, etc.
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            GameEventBus.RaiseBootFinished();
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
