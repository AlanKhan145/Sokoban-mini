using SokobanMini.Core;
using UnityEngine;

namespace SokobanMini.Input
{
    public class InputController : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;

        private void Update()
        {
            if (levelManager == null)
            {
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.W) || UnityEngine.Input.GetKeyDown(KeyCode.UpArrow))
            {
                levelManager.RequestMove(Vector2Int.up);
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.S) || UnityEngine.Input.GetKeyDown(KeyCode.DownArrow))
            {
                levelManager.RequestMove(Vector2Int.down);
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.A) || UnityEngine.Input.GetKeyDown(KeyCode.LeftArrow))
            {
                levelManager.RequestMove(Vector2Int.left);
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.D) || UnityEngine.Input.GetKeyDown(KeyCode.RightArrow))
            {
                levelManager.RequestMove(Vector2Int.right);
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.R))
            {
                levelManager.Restart();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.U))
            {
                levelManager.Undo();
            }
        }
    }
}
