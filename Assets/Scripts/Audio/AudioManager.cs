using UnityEngine;

namespace SokobanMini.Audio
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip moveClip;
        [SerializeField] private AudioClip pushClip;
        [SerializeField] private AudioClip undoClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private bool audioEnabled = true;

        private void Awake()
        {
            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
            }
        }

        public void ToggleAudio(bool enabled)
        {
            audioEnabled = enabled;
        }

        public void PlayMove() => PlayClip(moveClip, 0.3f, 440f);
        public void PlayPush() => PlayClip(pushClip, 0.4f, 360f);
        public void PlayUndo() => PlayClip(undoClip, 0.25f, 520f);
        public void PlayWin() => PlayClip(winClip, 0.5f, 660f);

        private void PlayClip(AudioClip clip, float volume, float freq)
        {
            if (!audioEnabled || source == null)
            {
                return;
            }

            if (clip == null)
            {
                clip = GenerateBeep(freq, 0.08f);
            }
            source.PlayOneShot(clip, volume);
        }

        private AudioClip GenerateBeep(float frequency, float duration)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * 0.25f;
            }
            AudioClip clip = AudioClip.Create("beep", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
