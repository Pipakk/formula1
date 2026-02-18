namespace Formula1.Core.States
{
    /// <summary>
    /// Menú principal. En el slice puede ser mínimo; al pulsar "Carrera" se hace TransitionTo(Loading).
    /// </summary>
    public class MainMenuState : IGameStateHandler
    {
        public GameState State => GameState.MainMenu;

        public void Enter()
        {
            // UI mostrará menú; escuchar input para "Start Race" -> Loading
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
