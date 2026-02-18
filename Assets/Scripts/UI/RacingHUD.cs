using UnityEngine;
using UnityEngine.UI;
using Formula1.Vehicle;
using Formula1.Race;

namespace Formula1.UI
{
    /// <summary>
    /// HUD de carrera: velocidad, marcha, RPM. Opcional: posición, vuelta (cuando exista RaceManager en M3).
    /// Asignar referencia al vehículo del jugador. Usa UnityEngine.UI.Text (opcional: sustituir por TextMeshPro).
    /// </summary>
    public class RacingHUD : MonoBehaviour
    {
        [Header("Vehicle reference")]
        [SerializeField] private VehicleController playerVehicle;

        [Header("Speed")]
        [SerializeField] private Text speedText;
        [SerializeField] private string speedFormat = "{0:0}";
        [SerializeField] private bool speedAsKmh = true;
        [SerializeField] private float speedScale = 3.6f;

        [Header("Gear")]
        [SerializeField] private Text gearText;
        [SerializeField] private string gearFormat = "D{0}";

        [Header("RPM")]
        [SerializeField] private Text rpmText;
        [SerializeField] private Image rpmBar;
        [SerializeField] private string rpmFormat = "{0:0}";
        [SerializeField] private float rpmBarMax = 15000f;

        [Header("Position / Lap / Times (M3)")]
        [SerializeField] private Text positionText;
        [SerializeField] private Text lapText;
        [SerializeField] private Text lapTimeText;
        [SerializeField] private Text deltaText;

        private SimcadePhysics _simcade;
        private Race.RaceManager _raceManager;

        private void Awake()
        {
            if (playerVehicle == null)
                playerVehicle = FindFirstObjectByType<VehicleController>();
            if (playerVehicle != null)
                _simcade = playerVehicle.GetComponent<SimcadePhysics>();
        }

        /// <summary>
        /// Asignar referencias en runtime (p. ej. desde RacingSceneSetup).
        /// </summary>
        public void Configure(VehicleController vehicle, Text speed = null, Text gear = null, Text rpm = null)
        {
            playerVehicle = vehicle;
            if (speed != null) speedText = speed;
            if (gear != null) gearText = gear;
            if (rpm != null) rpmText = rpm;
            _simcade = vehicle != null ? vehicle.GetComponent<SimcadePhysics>() : null;
        }

        public void ConfigureRaceUI(Text position = null, Text lap = null, Text lapTime = null, Text delta = null)
        {
            if (position != null) positionText = position;
            if (lap != null) lapText = lap;
            if (lapTime != null) lapTimeText = lapTime;
            if (delta != null) deltaText = delta;
            _raceManager = FindFirstObjectByType<RaceManager>();
        }

        private void Update()
        {
            if (playerVehicle == null) return;

            float speed = playerVehicle.CurrentSpeed;
            if (speedAsKmh) speed *= speedScale;
            if (speedText != null)
                speedText.text = string.Format(speedFormat, speed);

            if (_simcade != null)
            {
                if (gearText != null)
                    gearText.text = string.Format(gearFormat, _simcade.CurrentGear);
                if (rpmText != null)
                    rpmText.text = string.Format(rpmFormat, (int)_simcade.Rpm);
                if (rpmBar != null && _simcade.Tuning != null && rpmBarMax > 0f)
                    rpmBar.fillAmount = Mathf.Clamp01(_simcade.Rpm / rpmBarMax);
            }
            else
            {
                if (gearText != null) gearText.text = "1";
                if (rpmText != null) rpmText.text = "-";
                if (rpmBar != null) rpmBar.fillAmount = Mathf.Clamp01(speed / 100f);
            }

            if (_raceManager != null && playerVehicle != null)
            {
                var identity = playerVehicle.GetComponent<RacerIdentity>();
                int racerId = identity != null ? identity.RacerId : _raceManager.PlayerRacerId;
                int pos = _raceManager.GetPosition(racerId);
                int currentLap = _raceManager.GetCurrentLap(racerId);
                int totalLaps = _raceManager.TotalLaps;
                float lastLap = _raceManager.GetLastLapTime(racerId);
                float bestLap = _raceManager.GetBestLapTime(racerId);
                float currentElapsed = _raceManager.GetCurrentLapElapsed(racerId);

                if (positionText != null)
                    positionText.text = "P" + pos;
                if (lapText != null)
                    lapText.text = $"Lap {Mathf.Min(currentLap + 1, totalLaps)}/{totalLaps}";
                if (lapTimeText != null)
                    lapTimeText.text = FormatTime(currentElapsed);
                if (deltaText != null)
                {
                    if (bestLap > 0f && currentLap > 0f)
                    {
                        float delta = currentElapsed - bestLap;
                        deltaText.text = (delta >= 0 ? "+" : "") + FormatTime(delta);
                        deltaText.color = delta >= 0f ? Color.red : Color.green;
                    }
                    else
                        deltaText.text = "";
                }
            }
            else
            {
                if (positionText != null) positionText.text = "P1";
                if (lapText != null) lapText.text = "Lap 1";
                if (lapTimeText != null) lapTimeText.text = "--:--.---";
                if (deltaText != null) deltaText.text = "";
            }
        }

        private static string FormatTime(float seconds)
        {
            if (seconds < 0f) return "--:--.---";
            int m = (int)(seconds / 60f);
            float s = seconds - m * 60f;
            return $"{m:0}:{s:00.000}";
        }
    }
}
