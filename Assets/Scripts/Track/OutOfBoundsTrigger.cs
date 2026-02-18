using UnityEngine;
using Formula1.Race;

namespace Formula1.Track
{
    /// <summary>
    /// Opcional: colocar en un trigger que cubra zonas fuera de pista.
    /// Cuando un coche con RacerIdentity entra, se marca la vuelta actual como inválida (anti-cut).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class OutOfBoundsTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            var identity = other.GetComponentInParent<RacerIdentity>();
            if (identity == null) return;

            if (RaceManager.Instance != null)
                RaceManager.Instance.SetInvalidLap(identity.RacerId);
        }
    }
}
