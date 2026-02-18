using UnityEngine;

namespace Formula1.Vehicle
{
    /// <summary>
    /// Añade un placeholder visual (cápsula tipo monoplaza) al coche si no hay mallas hijas.
    /// Opcional: adjuntar al mismo GameObject que VehicleController.
    /// </summary>
    [RequireComponent(typeof(VehicleController))]
    public class VehiclePlaceholderVisual : MonoBehaviour
    {
        [SerializeField] private float length = 4f;
        [SerializeField] private float width = 1.8f;

        private void Awake()
        {
            if (transform.childCount > 0) return;

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(transform);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.Euler(0, 0, 90);
            body.transform.localScale = new Vector3(width, length * 0.5f, width);
            var col = body.GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }
    }
}
