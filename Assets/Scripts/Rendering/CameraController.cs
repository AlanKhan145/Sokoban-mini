using System.Collections;
using UnityEngine;

namespace SokobanMini.Rendering
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float padding = 2f;
        [SerializeField] private float damp = 8f;
        private Vector3 targetPosition;
        private float targetSize;
        private Coroutine shakeRoutine;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }
        }

        public void FrameBoard(int width, int height, float tileSize, Vector3 origin)
        {
            float worldWidth = width * tileSize;
            float worldHeight = height * tileSize;
            targetPosition = origin + new Vector3((worldWidth - tileSize) * 0.5f, (worldHeight - tileSize) * 0.5f, -10f);

            float aspect = (float)Screen.width / Screen.height;
            targetSize = Mathf.Max(worldHeight * 0.5f, (worldWidth * 0.5f) / aspect) + padding;
        }

        public void Shake(float duration, float magnitude)
        {
            if (targetCamera == null)
            {
                return;
            }

            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
            }
            shakeRoutine = StartCoroutine(ShakeRoutine(duration, magnitude));
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
            {
                return;
            }

            targetCamera.transform.position = Vector3.Lerp(targetCamera.transform.position, targetPosition, Time.deltaTime * damp);
            targetCamera.orthographicSize = Mathf.Lerp(targetCamera.orthographicSize, targetSize, Time.deltaTime * damp);
        }

        private IEnumerator ShakeRoutine(float duration, float magnitude)
        {
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                Vector3 offset = new Vector3(Random.Range(-magnitude, magnitude), Random.Range(-magnitude, magnitude), 0f);
                targetCamera.transform.position = targetPosition + offset;
                yield return null;
            }
            targetCamera.transform.position = targetPosition;
        }
    }
}
