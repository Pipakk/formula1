using UnityEngine;

namespace Formula1.Vehicle
{
    /// <summary>
    /// Cámara en tercera persona: follow con damping, offset dinámico por velocidad y FOV por velocidad.
    /// Asignar target al vehículo del jugador.
    /// </summary>
    public class FollowCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Follow")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 3f, -8f);
        [SerializeField] private float positionDamping = 6f;
        [SerializeField] private float rotationDamping = 4f;

        [Header("Dynamic offset (by speed)")]
        [SerializeField] private bool useDynamicOffset = true;
        [SerializeField] private float speedForMaxOffset = 60f;
        [SerializeField] private Vector3 offsetAtSpeed = new Vector3(0f, 4f, -12f);

        [Header("FOV by speed")]
        [SerializeField] private bool useDynamicFov = true;
        [SerializeField] private float fovMin = 55f;
        [SerializeField] private float fovMax = 72f;
        [SerializeField] private float speedForMaxFov = 70f;

        [Header("Cockpit (optional)")]
        [SerializeField] private Transform cockpitCameraAnchor;
        [SerializeField] private bool useCockpitView;

        private Camera _cam;
        private Rigidbody _targetRb;
        private VehicleController _targetVehicle;
        private float _currentFov;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam != null) _currentFov = _cam.fieldOfView;
            if (target != null)
            {
                _targetRb = target.GetComponent<Rigidbody>();
                _targetVehicle = target.GetComponent<VehicleController>();
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float speed = 0f;
            if (_targetVehicle != null) speed = _targetVehicle.CurrentSpeed;
            else if (_targetRb != null) speed = _targetRb.velocity.magnitude;

            Vector3 desiredOffset = offset;
            if (useDynamicOffset && speedForMaxOffset > 0f)
            {
                float t = Mathf.Clamp01(speed / speedForMaxOffset);
                desiredOffset = Vector3.Lerp(offset, offsetAtSpeed, t);
            }

            Vector3 worldOffset = target.rotation * desiredOffset;
            Vector3 desiredPosition = target.position + worldOffset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, positionDamping * Time.deltaTime);

            Quaternion desiredRotation = Quaternion.LookRotation(target.position + target.forward * 2f - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationDamping * Time.deltaTime);

            if (useDynamicFov && _cam != null && speedForMaxFov > 0f)
            {
                float t = Mathf.Clamp01(speed / speedForMaxFov);
                _currentFov = Mathf.Lerp(fovMin, fovMax, t);
                _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, _currentFov, 4f * Time.deltaTime);
            }

            if (useCockpitView && cockpitCameraAnchor != null)
            {
                transform.position = cockpitCameraAnchor.position;
                transform.rotation = cockpitCameraAnchor.rotation;
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                _targetRb = target.GetComponent<Rigidbody>();
                _targetVehicle = target.GetComponent<VehicleController>();
            }
        }
    }
}
