using UnityEngine;
using Formula1.Input;

namespace Formula1.Vehicle
{
    /// <summary>
    /// Controlador del vehículo. Si existe SimcadePhysics, delega en él; si no, usa movimiento simple (M1 fallback).
    /// Expone CurrentSpeed, IsPlayerControlled y referencia para cámara/HUD.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MonoBehaviour inputProvider;
        [SerializeField] private Transform centerOfMass;

        private IVehicleInput _input;

        [Header("M1 Fallback (solo si no hay SimcadePhysics)")]
        [SerializeField] private float motorForce = 1500f;
        [SerializeField] private float brakeForce = 2000f;
        [SerializeField] private float maxSteerAngle = 35f;
        [SerializeField] private float topSpeed = 80f;

        private Rigidbody _rb;
        private SimcadePhysics _simcade;
        private bool _isPlayerControlled = true;

        public float CurrentSpeed => _simcade != null ? _simcade.Speed : (_rb != null ? _rb.velocity.magnitude : 0f);
        public bool IsPlayerControlled => _isPlayerControlled;
        public SimcadePhysics Simcade => _simcade;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _simcade = GetComponent<SimcadePhysics>();
            if (centerOfMass != null && _rb != null)
                _rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
            if (_input == null)
                _input = inputProvider as IVehicleInput ?? GetComponent<IVehicleInput>();
        }

        private void FixedUpdate()
        {
            if (_simcade != null) return;

            if (_input == null || !_isPlayerControlled) return;
            float throttle = _input.Throttle, brake = _input.Brake, steer = _input.Steer;
            Vector3 forward = transform.forward;
            float speed = Vector3.Dot(_rb.velocity, forward);
            if (throttle > 0f && speed < topSpeed)
                _rb.AddForce(forward * (motorForce * throttle), ForceMode.Acceleration);
            if (brake > 0f)
                _rb.AddForce(-forward * (brakeForce * brake), ForceMode.Acceleration);
            float steerAngle = maxSteerAngle * steer;
            if (Mathf.Abs(speed) > 0.5f)
                transform.Rotate(0f, steerAngle * Time.fixedDeltaTime * Mathf.Clamp(speed / 10f, 0.5f, 2f), 0f);
        }

        public void SetPlayerControlled(bool value) => _isPlayerControlled = value;
        public void SetInput(IVehicleInput newInput) => _input = newInput;
    }
}
