namespace Formula1.Core
{
    /// <summary>
    /// Estados de la máquina de estados del juego.
    /// Flujo: Boot → MainMenu → Loading → Countdown → Racing → Results → Restart/Exit
    /// </summary>
    public enum GameState
    {
        None,
        Boot,
        MainMenu,
        Loading,
        Countdown,
        Racing,
        Results
    }
}
