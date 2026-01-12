using SokobanMini.Core;
using SokobanMini.Scene;
using UnityEngine;

namespace SokobanMini.UI
{
    public class UIActionBinder : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private SceneNavigator sceneNavigator;

        public void OnUndo()
        {
            levelManager?.Undo();
        }

        public void OnRestart()
        {
            levelManager?.Restart();
        }

        public void OnNext()
        {
            levelManager?.NextLevel();
        }

        public void OnPrev()
        {
            levelManager?.PrevLevel();
        }

        public void OnLevelSelect()
        {
            sceneNavigator?.GoToLevelSelect();
        }
    }
}
