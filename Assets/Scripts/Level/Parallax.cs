using UnityEngine;

namespace Unchikun.Level
{
    public class Parallax : MonoBehaviour
    {
        public Transform CameraTransform;
        public float Factor = 0.5f;
        private Vector3 _origin;

        private void Start()
        {
            _origin = transform.position;
            if (CameraTransform == null && Camera.main != null) CameraTransform = Camera.main.transform;
        }

        private void LateUpdate()
        {
            if (CameraTransform == null) return;
            float dx = CameraTransform.position.x * Factor;
            transform.position = new Vector3(_origin.x + dx, _origin.y, _origin.z);
        }
    }
}
