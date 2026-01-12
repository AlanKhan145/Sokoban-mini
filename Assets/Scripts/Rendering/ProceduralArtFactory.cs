using UnityEngine;

namespace SokobanMini.Rendering
{
    public class ProceduralArtFactory : MonoBehaviour
    {
        [SerializeField] private int pixelsPerUnit = 32;
        [SerializeField] private int tileSize = 32;

        public Sprite FloorSprite { get; private set; }
        public Sprite WallSprite { get; private set; }
        public Sprite GoalSprite { get; private set; }
        public Sprite CrateSprite { get; private set; }
        public Sprite PlayerSprite { get; private set; }

        private void Awake()
        {
            Generate();
        }

        public void Generate()
        {
            FloorSprite = CreateFloor();
            WallSprite = CreateWall();
            GoalSprite = CreateGoal();
            CrateSprite = CreateCrate();
            PlayerSprite = CreatePlayer();
        }

        private Sprite CreateFloor()
        {
            Color baseColor = new Color(0.92f, 0.91f, 0.95f, 1f);
            return CreateSoftTile(baseColor, new Color(0.97f, 0.97f, 0.99f, 1f), new Color(0.88f, 0.86f, 0.93f, 1f));
        }

        private Sprite CreateWall()
        {
            Color baseColor = new Color(0.66f, 0.74f, 0.85f, 1f);
            return CreateOutlinedTile(baseColor, new Color(0.80f, 0.88f, 0.98f, 1f), new Color(0.47f, 0.56f, 0.70f, 1f));
        }

        private Sprite CreateGoal()
        {
            Texture2D tex = CreateTexture();
            Color baseColor = new Color(0.96f, 0.87f, 0.66f, 1f);
            Color ringColor = new Color(0.97f, 0.74f, 0.41f, 1f);
            Fill(tex, baseColor);
            int center = tileSize / 2;
            int radius = tileSize / 3;
            for (int y = 0; y < tileSize; y++)
            {
                for (int x = 0; x < tileSize; x++)
                {
                    int dx = x - center;
                    int dy = y - center;
                    int dist = dx * dx + dy * dy;
                    if (dist < radius * radius && dist > (radius - 4) * (radius - 4))
                    {
                        tex.SetPixel(x, y, ringColor);
                    }
                }
            }
            tex.Apply();
            return ToSprite(tex);
        }

        private Sprite CreateCrate()
        {
            Texture2D tex = CreateTexture();
            Color baseColor = new Color(0.83f, 0.63f, 0.39f, 1f);
            Color highlight = new Color(0.93f, 0.79f, 0.55f, 1f);
            Color border = new Color(0.63f, 0.44f, 0.24f, 1f);
            Fill(tex, baseColor);
            DrawBorder(tex, border);
            DrawInset(tex, highlight, 4);
            tex.Apply();
            return ToSprite(tex);
        }

        private Sprite CreatePlayer()
        {
            Texture2D tex = CreateTexture();
            Color baseColor = new Color(0.67f, 0.87f, 0.77f, 1f);
            Color eyeColor = new Color(0.18f, 0.25f, 0.35f, 1f);
            Fill(tex, Color.clear);
            int center = tileSize / 2;
            int radius = tileSize / 3;
            for (int y = 0; y < tileSize; y++)
            {
                for (int x = 0; x < tileSize; x++)
                {
                    int dx = x - center;
                    int dy = y - center;
                    if (dx * dx + dy * dy <= radius * radius)
                    {
                        tex.SetPixel(x, y, baseColor);
                    }
                }
            }

            tex.SetPixel(center - 4, center + 2, eyeColor);
            tex.SetPixel(center + 4, center + 2, eyeColor);
            tex.Apply();
            return ToSprite(tex);
        }

        private Sprite CreateSoftTile(Color baseColor, Color highlight, Color shadow)
        {
            Texture2D tex = CreateTexture();
            Fill(tex, baseColor);
            DrawInset(tex, highlight, 2);
            DrawShadow(tex, shadow);
            tex.Apply();
            return ToSprite(tex);
        }

        private Sprite CreateOutlinedTile(Color baseColor, Color highlight, Color border)
        {
            Texture2D tex = CreateTexture();
            Fill(tex, baseColor);
            DrawBorder(tex, border);
            DrawInset(tex, highlight, 2);
            tex.Apply();
            return ToSprite(tex);
        }

        private Texture2D CreateTexture()
        {
            Texture2D tex = new Texture2D(tileSize, tileSize, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private void Fill(Texture2D tex, Color color)
        {
            for (int y = 0; y < tex.height; y++)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    tex.SetPixel(x, y, color);
                }
            }
        }

        private void DrawBorder(Texture2D tex, Color color)
        {
            int max = tex.width - 1;
            for (int i = 0; i < tex.width; i++)
            {
                tex.SetPixel(i, 0, color);
                tex.SetPixel(i, max, color);
                tex.SetPixel(0, i, color);
                tex.SetPixel(max, i, color);
            }
        }

        private void DrawInset(Texture2D tex, Color color, int inset)
        {
            int max = tex.width - inset - 1;
            for (int y = inset; y <= max; y++)
            {
                for (int x = inset; x <= max; x++)
                {
                    if (x == inset || y == inset)
                    {
                        tex.SetPixel(x, y, color);
                    }
                }
            }
        }

        private void DrawShadow(Texture2D tex, Color color)
        {
            int max = tex.width - 1;
            for (int i = 0; i < tex.width; i++)
            {
                tex.SetPixel(i, 0, color);
                tex.SetPixel(max, i, color);
            }
        }

        private Sprite ToSprite(Texture2D tex)
        {
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }
    }
}
