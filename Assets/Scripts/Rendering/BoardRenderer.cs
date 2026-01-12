using System.Collections;
using System.Collections.Generic;
using SokobanMini.Core;
using UnityEngine;

namespace SokobanMini.Rendering
{
    public class BoardRenderer : MonoBehaviour
    {
        [SerializeField] private ProceduralArtFactory artFactory;
        [SerializeField] private Transform boardRoot;
        [SerializeField] private float tileSize = 1f;
        [SerializeField] private float moveDuration = 0.1f;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private ParticleSystem winParticles;

        private readonly List<GameObject> spawnedTiles = new List<GameObject>();
        private readonly Dictionary<Vector2Int, Transform> crateMap = new Dictionary<Vector2Int, Transform>();
        private Transform playerTransform;

        public void RenderLevel(LevelData data, GameState state)
        {
            ClearBoard();
            if (artFactory == null)
            {
                Debug.LogWarning("BoardRenderer missing ProceduralArtFactory.");
                return;
            }

            if (boardRoot == null)
            {
                boardRoot = transform;
            }

            for (int y = 0; y < data.Height; y++)
            {
                for (int x = 0; x < data.Width; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (!data.Floors.Contains(pos))
                    {
                        continue;
                    }

                    if (data.Walls.Contains(pos))
                    {
                        SpawnTile(pos, artFactory.WallSprite, "Wall");
                    }
                    else
                    {
                        SpawnTile(pos, artFactory.FloorSprite, "Floor");
                        if (data.Goals.Contains(pos))
                        {
                            GameObject goal = SpawnTile(pos, artFactory.GoalSprite, "Goal");
                            GoalPulse pulse = goal.AddComponent<GoalPulse>();
                            pulse.PulseSpeed = 2f;
                        }
                    }
                }
            }

            foreach (Vector2Int crate in data.Crates)
            {
                Transform crateTf = SpawnEntity(crate, artFactory.CrateSprite, "Crate");
                crateMap[crate] = crateTf;
            }

            playerTransform = SpawnEntity(data.PlayerStart, artFactory.PlayerSprite, "Player");

            if (cameraController != null)
            {
                cameraController.FrameBoard(data.Width, data.Height, tileSize, boardRoot.position);
            }
        }

        public void AnimateMove(MoveRecord record, GameState state)
        {
            if (record.Pushed)
            {
                if (crateMap.TryGetValue(record.CrateBefore, out Transform crateTf))
                {
                    crateMap.Remove(record.CrateBefore);
                    crateMap[record.CrateAfter] = crateTf;
                    StartCoroutine(MoveRoutine(crateTf, GridToWorld(record.CrateAfter), moveDuration, 0.08f));
                }

                if (cameraController != null)
                {
                    cameraController.Shake(0.08f, 0.05f);
                }
            }

            if (playerTransform != null)
            {
                StartCoroutine(MoveRoutine(playerTransform, GridToWorld(record.PlayerAfter), moveDuration, 0f));
            }
        }

        public void AnimateUndo(MoveRecord record, GameState state)
        {
            if (record.Pushed)
            {
                if (crateMap.TryGetValue(record.CrateAfter, out Transform crateTf))
                {
                    crateMap.Remove(record.CrateAfter);
                    crateMap[record.CrateBefore] = crateTf;
                    StartCoroutine(MoveRoutine(crateTf, GridToWorld(record.CrateBefore), moveDuration, 0f));
                }
            }

            if (playerTransform != null)
            {
                StartCoroutine(MoveRoutine(playerTransform, GridToWorld(record.PlayerBefore), moveDuration, 0f));
            }
        }

        public void PlayWinEffects()
        {
            if (winParticles != null)
            {
                winParticles.Play();
            }
        }

        private GameObject SpawnTile(Vector2Int pos, Sprite sprite, string name)
        {
            GameObject tile = new GameObject(name);
            tile.transform.SetParent(boardRoot, false);
            tile.transform.localPosition = GridToWorld(pos);
            SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = name == "Goal" ? 1 : 0;
            spawnedTiles.Add(tile);
            return tile;
        }

        private Transform SpawnEntity(Vector2Int pos, Sprite sprite, string name)
        {
            GameObject entity = new GameObject(name);
            entity.transform.SetParent(boardRoot, false);
            entity.transform.localPosition = GridToWorld(pos);
            SpriteRenderer renderer = entity.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 2;
            return entity.transform;
        }

        private Vector3 GridToWorld(Vector2Int pos)
        {
            return new Vector3(pos.x * tileSize, pos.y * tileSize, 0f);
        }

        private IEnumerator MoveRoutine(Transform target, Vector3 to, float duration, float bounce)
        {
            Vector3 from = target.localPosition;
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                target.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            target.localPosition = to;
            if (bounce > 0f)
            {
                Vector3 bouncePos = to + new Vector3(0f, bounce, 0f);
                float bounceTime = 0f;
                while (bounceTime < 0.08f)
                {
                    bounceTime += Time.deltaTime;
                    float t = Mathf.Clamp01(bounceTime / 0.08f);
                    target.localPosition = Vector3.Lerp(to, bouncePos, Mathf.Sin(t * Mathf.PI));
                    yield return null;
                }
                target.localPosition = to;
            }
        }

        private void ClearBoard()
        {
            for (int i = 0; i < spawnedTiles.Count; i++)
            {
                if (spawnedTiles[i] != null)
                {
                    Destroy(spawnedTiles[i]);
                }
            }
            spawnedTiles.Clear();

            foreach (KeyValuePair<Vector2Int, Transform> pair in crateMap)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value.gameObject);
                }
            }
            crateMap.Clear();

            if (playerTransform != null)
            {
                Destroy(playerTransform.gameObject);
                playerTransform = null;
            }
        }
    }
}
