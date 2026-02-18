using UnityEngine;
using Formula1.Race;

namespace Formula1.Track
{
    /// <summary>
    /// Trigger que marca un checkpoint de la pista. Al pasar un coche con RacerIdentity se notifica al RaceManager.
    /// checkpointIndex: orden en el circuito (0 = línea de meta, 1, 2, ...).
    /// completingSector: al pasar este checkpoint se completa este sector (0=S1, 1=S2, 2=S3); -1 = no completa sector.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private int checkpointIndex;
        [Tooltip("Sector que se completa al pasar (0=S1, 1=S2, 2=S3). -1 = ninguno")]
        [SerializeField] private int completingSector = -1;

        public int CheckpointIndex => checkpointIndex;
        public int CompletingSector => completingSector;

        public void SetCheckpointData(int index, int completingSectorId)
        {
            checkpointIndex = index;
            completingSector = completingSectorId;
        }

        private void OnTriggerEnter(Collider other)
        {
            var identity = other.GetComponentInParent<RacerIdentity>();
            if (identity == null) return;

            var manager = RaceManager.Instance;
            if (manager != null)
                manager.OnCheckpointPassed(identity.RacerId, checkpointIndex, completingSector);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = completingSector >= 0 ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 3f);
        }
    }
}
