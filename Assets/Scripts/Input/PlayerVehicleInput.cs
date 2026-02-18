using UnityEngine;

namespace Formula1.Input
{
    /// <summary>
    /// Lee input de teclado y mando (Unity Input Manager / Input System) y expone Throttle, Brake, Steer.
    /// Nombres por defecto: Vertical (W/S o stick), Horizontal (A/D o stick), Handbrake (Space o botón).
    /// </summary>
    public class PlayerVehicleInput : MonoBehaviour, IVehicleInput
    {
        [Header("Input axes (Input Manager)")]
        [SerializeField] private string throttleBrakeAxis = "Vertical";
        [SerializeField] private string steerAxis = "Horizontal";
        [SerializeField] private string handbrakeButton = "Jump";

        [Header("Invert")]
        [SerializeField] private bool invertThrottle;
        [SerializeField] private bool invertSteer;

        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float Steer { get; private set; }
        public bool Handbrake { get; private set; }

        private void Update()
        {
            float rawThrottleBrake = Input.GetAxisRaw(throttleBrakeAxis);
            if (rawThrottleBrake > 0f)
            {
                Throttle = invertThrottle ? -rawThrottleBrake : rawThrottleBrake;
                Brake = 0f;
            }
            else
            {
                Throttle = 0f;
                Brake = invertThrottle ? rawThrottleBrake : -rawThrottleBrake;
            }

            float rawSteer = Input.GetAxisRaw(steerAxis);
            Steer = invertSteer ? -rawSteer : rawSteer;

            Handbrake = Input.GetButton(handbrakeButton);
        }
    }
}
