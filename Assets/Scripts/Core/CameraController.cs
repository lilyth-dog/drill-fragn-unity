using UnityEngine;

namespace DrillFragn.Core
{
    public class CameraController : MonoBehaviour
    {
        public float moveSpeed = 10f;
        public float zoomSpeed = 5f;
        public float minZoom = 2f;
        public float maxZoom = 20f;

        private Camera cam;

        private void Start()
        {
            cam = GetComponent<Camera>();
        }

        private void Update()
        {
            HandleMovement();
            HandleZoom();
        }

        private void HandleMovement()
        {
            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");

            Vector3 move = new Vector3(x, y, 0) * moveSpeed * Time.deltaTime;
            transform.Translate(move, Space.World);
        }

        private void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                cam.orthographicSize -= scroll * zoomSpeed;
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
            }
        }
    }
}
