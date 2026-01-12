using UnityEngine;
using UnityEngine.SceneManagement;

namespace SokobanMini.Scene
{
    public class SceneNavigator : MonoBehaviour
    {
        [SerializeField] private string gameSceneName = "Game";
        [SerializeField] private string levelSelectSceneName = "LevelSelect";

        public void GoToGame()
        {
            SceneManager.LoadScene(gameSceneName);
        }

        public void GoToLevelSelect()
        {
            SceneManager.LoadScene(levelSelectSceneName);
        }
    }
}
