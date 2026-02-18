using UnityEngine;
using UnityEngine.UI;
using Formula1.Vehicle;
using Formula1.Input;
using Formula1.Track;
using Formula1.UI;
using Formula1.Race;

namespace Formula1.Core
{
    /// <summary>
    /// Configuración de la escena de carrera (M1+M2).
    /// Crea StateMachine, Bootstrap, pista, jugador (con SimcadePhysics), cámara follow y HUD si no existen.
    /// </summary>
    public class RacingSceneSetup : MonoBehaviour
    {
        [Header("Spawn player if not found")]
        [SerializeField] private bool createPlayerIfMissing = true;
        [SerializeField] private Vector3 playerSpawnPosition = new Vector3(0f, 1f, -5f);
        [SerializeField] private float playerMass = 700f;
        [SerializeField] private VehicleTuningData playerTuning;

        [Header("Camera & HUD")]
        [SerializeField] private bool createCameraIfMissing = true;
        [SerializeField] private bool createHUDIfMissing = true;

        private void Awake()
        {
            if (FindFirstObjectByType<GameStateMachine>() == null)
            {
                var go = new GameObject("GameStateMachine");
                go.AddComponent<GameStateMachine>();
            }

            if (FindFirstObjectByType<GameBootstrap>() == null)
            {
                var go = new GameObject("GameBootstrap");
                go.AddComponent<GameBootstrap>();
            }

            TrackDefinition trackDef = null;
            if (FindFirstObjectByType<GreyboxTrackGenerator>() == null)
            {
                var trackGo = new GameObject("Track");
                trackGo.AddComponent<GreyboxTrackGenerator>();
                trackDef = trackGo.AddComponent<TrackDefinition>();
            }
            else
                trackDef = FindFirstObjectByType<TrackDefinition>();

            if (FindFirstObjectByType<RaceManager>() == null)
            {
                var raceGo = new GameObject("RaceManager");
                var rm = raceGo.AddComponent<RaceManager>();
                if (trackDef != null) rm.SetTrack(trackDef, 16);
            }

            VehicleController player = FindFirstObjectByType<VehicleController>();
            if (createPlayerIfMissing && player == null)
                player = CreatePlayerVehicle();

            if (createCameraIfMissing && player != null && FindFirstObjectByType<FollowCamera>() == null)
                CreateFollowCamera(player.transform);

            if (createHUDIfMissing && player != null && FindFirstObjectByType<RacingHUD>() == null)
                CreateRacingHUD(player);
        }

        private VehicleController CreatePlayerVehicle()
        {
            var go = new GameObject("Player");
            go.transform.position = playerSpawnPosition;

            var rb = go.AddComponent<Rigidbody>();
            rb.mass = playerMass;
            rb.drag = 0.1f;
            rb.angularDrag = 3f;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            var bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(1.8f, 0.6f, 4f);
            bc.center = new Vector3(0, 0, 0);

            go.AddComponent<PlayerVehicleInput>();
            go.AddComponent<VehicleController>();
            var simcade = go.AddComponent<SimcadePhysics>();
            if (playerTuning != null) simcade.SetTuning(playerTuning);
            go.AddComponent<VehiclePlaceholderVisual>();

            var identity = go.AddComponent<RacerIdentity>();
            identity.SetRacerId(0);
            identity.SetIsPlayer(true);
            var rm = RaceManager.Instance;
            if (rm != null) rm.RegisterRacer(identity);

            return go.GetComponent<VehicleController>();
        }

        private void CreateFollowCamera(Transform target)
        {
            var camGo = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera");
            if (Camera.main == null)
                camGo.AddComponent<Camera>();
            if (camGo.GetComponent<AudioListener>() == null)
                camGo.AddComponent<AudioListener>();
            camGo.tag = "MainCamera";
            var follow = camGo.GetComponent<FollowCamera>();
            if (follow == null) follow = camGo.AddComponent<FollowCamera>();
            follow.SetTarget(target);
        }

        private void CreateRacingHUD(VehicleController player)
        {
            var canvasGo = new GameObject("RacingHUD_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            var panel = new GameObject("HUD_Panel");
            panel.transform.SetParent(canvasGo.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var speedLabel = CreateHUDText(panel.transform, "Speed", "0", new Vector2(80, 160));
            var gearLabel = CreateHUDText(panel.transform, "Gear", "D1", new Vector2(80, 120));
            var rpmLabel = CreateHUDText(panel.transform, "RPM", "0", new Vector2(80, 80));
            var positionLabel = CreateHUDText(panel.transform, "Position", "P1", new Vector2(80, 40));
            var lapLabel = CreateHUDText(panel.transform, "Lap", "Lap 1/3", new Vector2(80, 0));
            var lapTimeLabel = CreateHUDText(panel.transform, "LapTime", "--:--.---", new Vector2(400, 40));
            var deltaLabel = CreateHUDText(panel.transform, "Delta", "", new Vector2(400, 0));

            var hud = canvasGo.AddComponent<RacingHUD>();
            hud.Configure(player, speedLabel, gearLabel, rpmLabel);
            hud.ConfigureRaceUI(positionLabel, lapLabel, lapTimeLabel, deltaLabel);
        }

        private static Text CreateHUDText(Transform parent, string name, string defaultText, Vector2 position)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(200, 40);
            var text = go.AddComponent<Text>();
            text.text = defaultText;
            var font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font != null) text.font = font;
            text.fontSize = 24;
            text.color = Color.white;
            return text;
        }
    }
}
