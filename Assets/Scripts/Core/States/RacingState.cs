namespace Formula1.Core.States
{
    /// <summary>
    /// Durante la carrera. El RaceManager y los vehículos están activos.
    /// La transición a Results la dispara el RaceManager al completar vueltas (M3+).
    /// </summary>
    public class RacingState : IGameStateHandler
    {
        public GameState State => GameState.Racing;

        public void Enter()
        {
            GameEventBus.RaiseRacingStarted();
        }

        public void Tick(float deltaTime) { }

        public void Exit()
        {
            GameEventBus.RaiseRacingFinished();
        }
    }
}
