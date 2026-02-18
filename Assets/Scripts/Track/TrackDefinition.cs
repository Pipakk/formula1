using UnityEngine;

namespace Formula1.Track
{
    /// <summary>
    /// Datos de definición de un circuito (nombre, vueltas totales, etc.).
    /// Data-driven; en el futuro puede ser ScriptableObject.
    /// </summary>
    public class TrackDefinition : MonoBehaviour
    {
        [SerializeField] private string trackName = "Porto Marina";
        [SerializeField] private int totalLaps = 3;
        [SerializeField] private int sectorCount = 3;

        public string TrackName => trackName;
        public int TotalLaps => totalLaps;
        public int SectorCount => sectorCount;
    }
}
