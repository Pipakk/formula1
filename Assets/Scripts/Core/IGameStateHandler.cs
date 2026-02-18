namespace Formula1.Core
{
    /// <summary>
    /// Contrato para cada estado de la state machine.
    /// Entrada y salida explícitas para evitar lógica oculta.
    /// </summary>
    public interface IGameStateHandler
    {
        GameState State { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
