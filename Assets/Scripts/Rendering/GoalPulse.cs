using UnityEngine;

namespace SokobanMini.Rendering
{
    public class GoalPulse : MonoBehaviour
    {
        public float PulseSpeed = 2f;
        public float PulseScale = 0.08f;
        private Vector3 baseScale;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        private void Update()
        {
            float pulse = 1f + Mathf.Sin(Time.time * PulseSpeed) * PulseScale;
            transform.localScale = baseScale * pulse;
        }
    }
}
