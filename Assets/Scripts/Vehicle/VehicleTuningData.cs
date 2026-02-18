using UnityEngine;

namespace Formula1.Vehicle
{
    /// <summary>
    /// Datos de tuning del vehículo (data-driven). Presets Grip / Speed y parámetros editables.
    /// Crear asset: Right-click > Create > Formula1 > Vehicle Tuning Data.
    /// </summary>
    [CreateAssetMenu(fileName = "VehicleTuning", menuName = "Formula1/Vehicle Tuning Data")]
    public class VehicleTuningData : ScriptableObject
    {
        [Header("Engine")]
        [Tooltip("Fuerza máxima de tracción (N) aplicada al eje trasero")]
        public float engineForce = 28000f;
        [Tooltip("Velocidad máxima aproximada (m/s) sin downforce/drag exactos")]
        public float topSpeedHint = 95f;
        [Tooltip("RPM máximas para HUD (simuladas)")]
        public float maxRpm = 15000f;
        [Tooltip("RPM de idle")]
        public float idleRpm = 3000f;

        [Header("Grip (curva de fricción simplificada)")]
        [Tooltip("Coeficiente de fricción longitudinal máximo (aceleración/frenada)")]
        [Range(0.5f, 2f)]
        public float longitudinalGrip = 1.2f;
        [Tooltip("Coeficiente de fricción lateral máximo (curvas)")]
        [Range(0.5f, 2f)]
        public float lateralGrip = 1.4f;
        [Tooltip("Ángulo de deriva (grados) donde el grip lateral empieza a caer (peak)")]
        [Range(2f, 15f)]
        public float slipAnglePeak = 8f;
        [Tooltip("Pendiente de caída del grip tras el pico (más alto = más punta)")]
        [Range(0.02f, 0.2f)]
        public float slipAngleFalloff = 0.08f;

        [Header("Weight transfer (fracción por eje)")]
        [Tooltip("Distribución estática del peso: 0.5 = 50% delante")]
        [Range(0.4f, 0.6f)]
        public float staticWeightFront = 0.45f;
        [Tooltip("Transferencia longitudinal al frenar/acelerar (0..1)")]
        [Range(0.1f, 0.4f)]
        public float longitudinalTransfer = 0.25f;
        [Tooltip("Transferencia lateral en curva (0..1)")]
        [Range(0.1f, 0.35f)]
        public float lateralTransfer = 0.2f;

        [Header("Aerodynamics")]
        [Tooltip("Downforce por unidad de velocidad al cuadrado (N/(m/s)^2)")]
        public float downforceCoefficient = 80f;
        [Tooltip("Drag por unidad de velocidad al cuadrado")]
        public float dragCoefficient = 0.35f;

        [Header("Brakes")]
        public float brakeForce = 12000f;
        [Tooltip("Slip ratio (0..1) donde se considera bloqueo")]
        [Range(0.1f, 0.3f)]
        public float lockSlipThreshold = 0.18f;
        [Tooltip("ABS: limita slip para no bloquear")]
        public bool absEnabled = true;

        [Header("TCS (Traction Control)")]
        public bool tcsEnabled = true;
        [Tooltip("Slip longitudinal máximo permitido antes de cortar gas")]
        [Range(0.05f, 0.25f)]
        public float tcsSlipThreshold = 0.12f;

        [Header("Steering")]
        public float maxSteerAngle = 32f;
        [Tooltip("Velocidad (m/s) a la que el ángulo de giro está al 100%")]
        public float steerSpeedReference = 15f;

        /// <summary>
        /// Preset tipo "Grip": más agarre, menos velocidad punta.
        /// </summary>
        public static VehicleTuningData CreateGripPreset()
        {
            var data = CreateInstance<VehicleTuningData>();
            data.name = "Preset_Grip";
            data.longitudinalGrip = 1.35f;
            data.lateralGrip = 1.5f;
            data.slipAnglePeak = 9f;
            data.downforceCoefficient = 95f;
            data.dragCoefficient = 0.38f;
            data.topSpeedHint = 88f;
            data.maxSteerAngle = 34f;
            return data;
        }

        /// <summary>
        /// Preset tipo "Speed": menos agarre, más velocidad punta.
        /// </summary>
        public static VehicleTuningData CreateSpeedPreset()
        {
            var data = CreateInstance<VehicleTuningData>();
            data.name = "Preset_Speed";
            data.longitudinalGrip = 1.1f;
            data.lateralGrip = 1.25f;
            data.slipAnglePeak = 7f;
            data.downforceCoefficient = 65f;
            data.dragCoefficient = 0.30f;
            data.topSpeedHint = 102f;
            data.maxSteerAngle = 30f;
            return data;
        }
    }
}
