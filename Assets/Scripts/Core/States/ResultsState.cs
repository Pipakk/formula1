namespace Formula1.Core.States
{
    /// <summary>
    /// Pantalla de resultados. Opciones: Restart (-> Loading) o Exit.
    /// </summary>
    public class ResultsState : IGameStateHandler
    {
        public GameState State => GameState.Results;

        public void Enter()
        {
            GameEventBus.RaiseResultsRequested();
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
