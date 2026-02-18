namespace Formula1.Input
{
    /// <summary>
    /// Abstracción de input para el vehículo. Permite teclado, mando o replay sin acoplar Vehicle a Unity Input.
    /// </summary>
    public interface IVehicleInput
    {
        float Throttle { get; }
        float Brake { get; }
        float Steer { get; }
        bool Handbrake { get; }
    }
}
