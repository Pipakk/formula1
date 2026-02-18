using UnityEngine;
using Formula1.Input;

namespace Formula1.Vehicle
{
    /// <summary>
    /// Modelo de física simcade: grip longitudinal/lateral (curvas de fricción),
    /// transferencia de peso, downforce, drag, frenada con bloqueo (ABS opcional), TCS opcional.
    /// Aplicado al Rigidbody del mismo GameObject; consume IVehicleInput y VehicleTuningData.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class SimcadePhysics : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MonoBehaviour inputProvider;
        [SerializeField] private VehicleTuningData tuning;
        [SerializeField] private Transform centerOfMass;

        private IVehicleInput _input;
        private Rigidbody _rb;

        // Estado por frame (para HUD y debug)
        private float _speed;
        private float _slipAngleDeg;
        private float _downforceN;
        private int _currentGear = 1;
        private float _rpm;

        public float Speed => _speed;
        public float SlipAngleDegrees => _slipAngleDeg;
        public float DownforceN => _downforceN;
        public int CurrentGear => _currentGear;
        public float Rpm => _rpm;
        public VehicleTuningData Tuning => tuning;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _input = inputProvider as IVehicleInput ?? GetComponent<IVehicleInput>();
            if (centerOfMass != null)
                _rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
            if (tuning == null)
                tuning = CreateDefaultTuning();
        }

        private static VehicleTuningData CreateDefaultTuning()
        {
            var t = CreateInstance<VehicleTuningData>();
            t.engineForce = 28000f;
            t.topSpeedHint = 95f;
            t.longitudinalGrip = 1.2f;
            t.lateralGrip = 1.4f;
            t.slipAnglePeak = 8f;
            t.downforceCoefficient = 80f;
            t.dragCoefficient = 0.35f;
            t.brakeForce = 12000f;
            t.maxSteerAngle = 32f;
            return t;
        }

        private void FixedUpdate()
        {
            if (tuning == null) return;

            float dt = Time.fixedDeltaTime;
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            Vector3 vel = _rb.velocity;

            _speed = vel.magnitude;
            float speedLong = Vector3.Dot(vel, forward);
            float speedLat = Vector3.Dot(vel, right);
            _slipAngleDeg = Mathf.Atan2(speedLat, Mathf.Max(Mathf.Abs(speedLong), 0.1f)) * Mathf.Rad2Deg;

            // Downforce (escale con v²)
            float vSq = _speed * _speed;
            _downforceN = tuning.downforceCoefficient * vSq;
            float extraNormalForce = _downforceN;
            float mass = _rb.mass;
            float g = 9.81f;
            float totalNormal = mass * g + extraNormalForce;

            // Drag
            Vector3 dragDir = -vel.normalized;
            float dragMag = tuning.dragCoefficient * vSq * mass * 0.01f;
            _rb.AddForce(dragDir * dragMag, ForceMode.Force);

            // Downforce como fuerza hacia abajo (más adherencia)
            _rb.AddForce(Vector3.down * extraNormalForce * 0.5f, ForceMode.Force);

            if (_input == null) return;

            float throttle = _input.Throttle;
            float brake = _input.Brake;
            float steer = _input.Steer;

            // TCS: reducir throttle si hay mucho slip longitudinal
            float slipLong = speedLong > 0.1f ? Mathf.Abs(speedLat) / Mathf.Abs(speedLong) : 0f;
            if (tuning.tcsEnabled && throttle > 0f && slipLong > tuning.tcsSlipThreshold)
                throttle *= Mathf.Clamp01(1f - (slipLong - tuning.tcsSlipThreshold) * 4f);

            // Transferencia de peso (simplificada: más peso delante al frenar, atrás al acelerar)
            float accelLong = throttle > 0f ? 1f : (brake > 0f ? -1f : 0f);
            float weightFront = tuning.staticWeightFront + accelLong * tuning.longitudinalTransfer;
            float weightRear = 1f - weightFront;
            float frontNormal = totalNormal * weightFront;
            float rearNormal = totalNormal * weightRear;

            // Fuerza motriz (solo ruedas traseras en tracción)
            float maxDriveForce = tuning.longitudinalGrip * rearNormal * 0.5f;
            float targetDrive = throttle * tuning.engineForce;
            float driveForce = Mathf.Clamp(targetDrive, -maxDriveForce * 0.3f, maxDriveForce);
            _rb.AddForce(forward * driveForce, ForceMode.Force);

            // Frenada con bloqueo simplificado
            float brakeRequest = brake * tuning.brakeForce;
            float brakeSlip = brakeRequest > 0.1f ? Mathf.Min(1f, _speed / 5f) : 0f;
            bool wouldLock = brakeSlip > tuning.lockSlipThreshold;
            if (tuning.absEnabled && wouldLock)
                brakeRequest *= tuning.lockSlipThreshold / Mathf.Max(brakeSlip, 0.01f);
            _rb.AddForce(-forward * brakeRequest, ForceMode.Force);

            // Giro: fuerza lateral (grip lateral con curva de slip)
            float steerAngle = steer * tuning.maxSteerAngle * Mathf.Deg2Rad;
            float steerSpeedFactor = Mathf.Clamp01(_speed / tuning.steerSpeedReference);
            float effectiveSteer = steerAngle * steerSpeedFactor;
            float latGrip = LateralGripFactor(Mathf.Abs(_slipAngleDeg));
            float lateralForce = -Mathf.Sign(speedLat) * tuning.lateralGrip * totalNormal * latGrip * 0.5f;
            Vector3 latDir = right * Mathf.Sign(-speedLat);
            _rb.AddForce(latDir * Mathf.Abs(lateralForce), ForceMode.Force);

            // Rotación en Y (giro del coche)
            if (_speed > 0.5f)
            {
                float turnRate = effectiveSteer * _speed * 2f;
                _rb.angularVelocity = new Vector3(_rb.angularVelocity.x, turnRate * Mathf.Deg2Rad, _rb.angularVelocity.z);
            }

            UpdateRpmAndGear(speedLong, throttle);
        }

        private float LateralGripFactor(float slipAngleDeg)
        {
            if (slipAngleDeg <= tuning.slipAnglePeak)
                return Mathf.Clamp01(slipAngleDeg / tuning.slipAnglePeak);
            float over = slipAngleDeg - tuning.slipAnglePeak;
            return Mathf.Clamp01(1f - over * tuning.slipAngleFalloff);
        }

        private void UpdateRpmAndGear(float speedLong, float throttle)
        {
            float targetSpeed = tuning.topSpeedHint;
            float t = Mathf.Clamp01(Mathf.Abs(speedLong) / Mathf.Max(targetSpeed, 1f));
            _rpm = Mathf.Lerp(tuning.idleRpm, tuning.maxRpm, t * 0.95f + throttle * 0.05f);
            _currentGear = speedLong >= 0f ? 1 + Mathf.FloorToInt(t * 7f) : 1;
            _currentGear = Mathf.Clamp(_currentGear, 1, 8);
        }

        public void SetTuning(VehicleTuningData data) => tuning = data;
        public void SetInput(IVehicleInput newInput) => _input = newInput;
    }
}
