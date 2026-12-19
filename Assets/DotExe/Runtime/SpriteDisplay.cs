using System;
using System.Collections.Generic;
using UnityEngine;

namespace DotExe
{
    // Pool SpriteRenderers and atlas slices. One unit is one pixel in the artwork.
    internal sealed class SpriteDisplay : IDisplay, IDisposable
    {
        private readonly Transform parent;
        private readonly Camera camera;
        private readonly Dictionary<(Sheet, int, int, int, int), Sprite> sprites =
            new Dictionary<(Sheet, int, int, int, int), Sprite>();
        private readonly List<SpriteRenderer> layers = new List<SpriteRenderer>(256);
        private readonly Dictionary<Sheet, Texture2D> textures = new Dictionary<Sheet, Texture2D>();
        private int cursor, previousCount;
        private Rect safeArea;
        private int pixelWidth, pixelHeight;
        public Layout View { get; private set; }

        public SpriteDisplay(Transform parent)
        {
            this.parent = parent;
            camera = new GameObject("Relay camera").AddComponent<Camera>();
            camera.transform.SetParent(parent);
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = Layout.Height * 0.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(9, 13, 38, 255);
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.gameObject.AddComponent<AudioListener>();
            foreach (Sheet sheet in Enum.GetValues(typeof(Sheet)))
            {
                var texture = Resources.Load<Texture2D>("Art/" + sheet);
                if (!texture) throw new InvalidOperationException($"Missing art sheet {sheet}.");
                texture.filterMode = FilterMode.Point;
                textures.Add(sheet, texture);
            }
            Resize();
        }

        public void Resize()
        {
            if (Screen.width == pixelWidth && Screen.height == pixelHeight && safeArea == Screen.safeArea)
                return;
            pixelWidth = Math.Max(1, Screen.width);
            pixelHeight = Math.Max(1, Screen.height);
            safeArea = Screen.safeArea;
            float aspect = (float)pixelWidth / pixelHeight;
            int width = Mathf.Clamp(Mathf.RoundToInt(Layout.Height * aspect), 400, 640);
            float ratio = width / (Layout.Height * aspect);
            float w = Mathf.Min(1, ratio);
            float h = Mathf.Min(1, 1 / ratio);
            camera.rect = new Rect((1 - w) / 2, (1 - h) / 2, w, h);
            camera.transform.position = new Vector3(width / 2f, -Layout.Height / 2f, -10);
            Vector2 min = ToGame(safeArea.min);
            Vector2 max = ToGame(safeArea.max);
            View = new Layout(width, Mathf.Max(0, Mathf.CeilToInt(min.x)),
                Mathf.Min(width, Mathf.FloorToInt(max.x)), Mathf.Min(Layout.Height, Mathf.FloorToInt(min.y)));
        }

        public Vector2 ToGame(Vector2 position)
        {
            Vector3 world = camera.ScreenToWorldPoint(new Vector3(position.x, position.y, 10));
            return new Vector2(world.x, -world.y);
        }

        public void Blit(Sheet sheet, int x, int y, int u, int v, int width, int height,
            uint tint, bool flip, int drawWidth, int drawHeight)
        {
            if (drawWidth == 0) drawWidth = width;
            if (drawHeight == 0) drawHeight = height;
            if (x >= View.Width || y >= Layout.Height || x + drawWidth <= 0 || y + drawHeight <= 0) return;
            var key = (sheet, u, v, width, height);
            if (!sprites.TryGetValue(key, out Sprite sprite))
            {
                var texture = textures[sheet];
                sprite = Sprite.Create(texture, new Rect(u, texture.height - v - height, width, height),
                    new Vector2(0, 1), 1, 0, SpriteMeshType.FullRect);
                sprites.Add(key, sprite);
            }
            if (cursor == layers.Count)
            {
                var layer = new GameObject("Sprite " + cursor).AddComponent<SpriteRenderer>();
                layer.transform.SetParent(parent);
                layer.sortingOrder = cursor;
                layers.Add(layer);
            }
            SpriteRenderer target = layers[cursor];
            if (cursor >= previousCount) target.enabled = true;
            cursor++;
            if (target.sprite != sprite) target.sprite = sprite;
            target.flipX = flip;
            target.transform.localPosition = new Vector3(flip ? x + drawWidth : x, -y, 0);
            target.transform.localScale = new Vector3((float)drawWidth / width, (float)drawHeight / height, 1);
            target.color = new Color32((byte)(tint >> 24), (byte)(tint >> 16), (byte)(tint >> 8), (byte)tint);
        }

        public void EndFrame()
        {
            for (int i = cursor; i < previousCount; i++) layers[i].enabled = false;
            previousCount = cursor;
            cursor = 0;
        }

        public void Dispose()
        {
            foreach (Sprite sprite in sprites.Values) UnityEngine.Object.Destroy(sprite);
        }
    }
}
