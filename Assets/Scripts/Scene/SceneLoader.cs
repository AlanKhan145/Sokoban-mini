using UnityEngine;
using UnityEngine.SceneManagement;

namespace SokobanMini.Scene
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string targetScene = "LevelSelect";
        [SerializeField] private float delay = 0.1f;

        private void Start()
        {
            if (!string.IsNullOrEmpty(targetScene))
            {
                Invoke(nameof(LoadTarget), delay);
            }
        }

        private void LoadTarget()
        {
            SceneManager.LoadScene(targetScene);
        }
    }
}
