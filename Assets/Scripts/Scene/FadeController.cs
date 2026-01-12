using System.Collections;
using UnityEngine;

namespace SokobanMini.Scene
{
    public class FadeController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float duration = 0.4f;

        private void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }
        }

        public void FadeIn()
        {
            if (canvasGroup == null)
            {
                return;
            }
            StopAllCoroutines();
            StartCoroutine(FadeRoutine(1f, 0f));
        }

        public void FadeOut()
        {
            if (canvasGroup == null)
            {
                return;
            }
            StopAllCoroutines();
            StartCoroutine(FadeRoutine(0f, 1f));
        }

        private IEnumerator FadeRoutine(float from, float to)
        {
            float time = 0f;
            canvasGroup.alpha = from;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            canvasGroup.alpha = to;
        }
    }
}
