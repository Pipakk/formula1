using UnityEngine;

namespace Formula1.Track
{
    /// <summary>
    /// Genera en runtime un circuito urbano tipo Mónaco (greybox) con primitivas.
    /// Incluye: rectas, horquilla, túnel, zona puerto (más ancha), chicanes, tramo estrecho y desniveles.
    /// Colocar en un GameObject vacío en la escena; al Start() genera el circuito como hijos.
    /// </summary>
    public class GreyboxTrackGenerator : MonoBehaviour
    {
        [Header("Dimensions")]
        [SerializeField] private float roadWidth = 12f;
        [SerializeField] private float wallHeight = 2f;
        [SerializeField] private float tunnelHeight = 4f;

        [Header("Materials (optional)")]
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material wallMaterial;

        private void Start()
        {
            Generate();
        }

        [ContextMenu("Generate Track")]
        public void Generate()
        {
            ClearChildren();

            float halfWidth = roadWidth * 0.5f;

            // Puntos del trazado (X, 0, Z) en un circuito cerrado inspirado en Mónaco
            // Origen: línea de meta. Sentido antihorario.
            Vector3[] path =
            {
                new Vector3(0, 0, 0),           // Meta
                new Vector3(0, 0, 80),          // Recta inicial
                new Vector3(40, 0, 120),        // Curva suave derecha
                new Vector3(100, 0, 100),       // Hacia túnel
                new Vector3(140, 0, 60),        // Entrada túnel (elevación -2)
                new Vector3(140, -2, 20),       // Túnel
                new Vector3(140, -2, -40),      // Salida túnel
                new Vector3(140, 0, -80),       // Subida
                new Vector3(100, 0, -120),      // Puerto (zona abierta)
                new Vector3(40, 0, -140),       // Curva puerto
                new Vector3(-20, 0, -120),      // Chicane entrada
                new Vector3(-60, 0, -80),       // Chicane salida
                new Vector3(-100, 0, -40),      // Tramo estrecho
                new Vector3(-120, 0, 20),       // Horquilla entrada
                new Vector3(-80, 0, 60),        // Horquilla cerrada
                new Vector3(-40, 0, 40),        // Vuelta a meta
            };

            for (int i = 0; i < path.Length; i++)
            {
                Vector3 a = path[i];
                Vector3 b = path[(i + 1) % path.Length];
                CreateSegment(a, b, halfWidth, i == 4 || i == 5 || i == 6);
            }

            CreateWallsAlongPath(path, halfWidth);
            CreateCheckpoints(path);
        }

        /// <summary>
        /// Crea checkpoints a lo largo del path. S1 termina en índice 5, S2 en 10, S3 en línea de meta (0).
        /// </summary>
        private void CreateCheckpoints(Vector3[] path)
        {
            var checkpointsRoot = new GameObject("Checkpoints");
            checkpointsRoot.transform.SetParent(transform);

            int s1End = 5, s2End = 10;
            for (int i = 0; i < path.Length; i++)
            {
                int completingSector = -1;
                if (i == s1End) completingSector = 0;
                else if (i == s2End) completingSector = 1;
                else if (i == 0) completingSector = 2;

                var cp = new GameObject($"Checkpoint_{i}");
                cp.transform.SetParent(checkpointsRoot.transform);
                cp.transform.position = path[i] + Vector3.up * 1f;

                var col = cp.AddComponent<BoxCollider>();
                col.isTrigger = true;
                col.size = new Vector3(14f, 3f, 4f);

                var trigger = cp.AddComponent<CheckpointTrigger>();
                trigger.SetCheckpointData(i, completingSector);
            }
        }

        private void CreateSegment(Vector3 a, Vector3 b, float halfWidth, bool isTunnel)
        {
            Vector3 dir = (b - a).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, dir);
            float len = Vector3.Distance(a, b);

            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "RoadSegment";
            road.transform.SetParent(transform);
            road.transform.position = (a + b) * 0.5f;
            road.transform.localScale = new Vector3(roadWidth, 0.3f, len);
            road.transform.rotation = Quaternion.LookRotation(dir);
            if (roadMaterial != null)
            {
                var r = road.GetComponent<Renderer>();
                if (r) r.sharedMaterial = roadMaterial;
            }
            road.isStatic = true;

            float h = isTunnel ? tunnelHeight : wallHeight;
            CreateWallStrip(a, b, halfWidth, h, isTunnel);
        }

        private void CreateWallStrip(Vector3 a, Vector3 b, float halfWidth, float height, bool isTunnel)
        {
            Vector3 dir = (b - a).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, dir);
            float len = Vector3.Distance(a, b);

            for (int side = -1; side <= 1; side += 2)
            {
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = isTunnel ? "TunnelWall" : "Wall";
                wall.transform.SetParent(transform);
                Vector3 offset = right * (side * (halfWidth + 0.5f));
                wall.transform.position = (a + b) * 0.5f + offset + Vector3.up * (height * 0.5f);
                wall.transform.localScale = new Vector3(1f, height, len + 0.5f);
                wall.transform.rotation = Quaternion.LookRotation(dir);
                if (wallMaterial != null)
                {
                    var r = wall.GetComponent<Renderer>();
                    if (r) r.sharedMaterial = wallMaterial;
                }
                wall.isStatic = true;
            }
        }

        private void CreateWallsAlongPath(Vector3[] path, float halfWidth)
        {
            // Esquinas: pequeños muros de cierre (opcional, ya tenemos strips por segmento)
        }

        private void ClearChildren()
        {
            while (transform.childCount > 0)
            {
                var child = transform.GetChild(0).gameObject;
                if (Application.isPlaying)
                    Destroy(child);
                else
                    DestroyImmediate(child);
            }
        }
    }
}
