using UnityEngine;

namespace Formula1.Race
{
    /// <summary>
    /// Identifica un coche en la carrera. RaceManager asigna RacerId o se define en el Inspector.
    /// Los checkpoints usan este componente para notificar qué coche ha pasado.
    /// </summary>
    public class RacerIdentity : MonoBehaviour
    {
        [SerializeField] private int racerId = -1;
        [SerializeField] private string displayName = "Player";

        public int RacerId => racerId;
        public string DisplayName => displayName;
        public bool IsPlayer { get; private set; }

        public void SetRacerId(int id)
        {
            racerId = id;
        }

        public void SetDisplayName(string name)
        {
            displayName = name;
        }

        public void SetIsPlayer(bool value)
        {
            IsPlayer = value;
        }
    }
}
