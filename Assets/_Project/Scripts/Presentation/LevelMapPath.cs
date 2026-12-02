using System;
using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 034-e: tâm con đường vẽ sẵn trong ảnh bản đồ Chọn màn (file saga_path.json do tools/stitch-saga-map.py tách từ ảnh).
    // Tọa độ trong ảnh: x tính theo bề ngang (0..1), y tính bằng pixel ảnh từ ĐÁY lên.
    // Nút màn xếp cách đều theo chiều dài đường giữa `firstFromBottom` và `lastFromBottom`.
    public sealed class LevelMapPath
    {
        [Serializable]
        private sealed class Tile
        {
            public string name = "";
            public int height = 0;
        }

        [Serializable]
        private sealed class Data
        {
            public int width = 0;
            public int height = 0;
            public int step = 1;
            public float firstFromBottom = 0;
            public float lastFromBottom = 0;
            public float[] centreTopToBottom = null;
            public Tile[] tiles = null;
        }

        private readonly int step;
        private readonly float[] centreTopToBottom;
        private readonly Vector2[] samples;      // (x theo pixel ảnh, y từ đáy), từ nút đầu tới nút cuối
        private readonly float[] along;          // chiều dài tích lũy tới từng mẫu

        public int Width { get; }
        public int Height { get; }
        public int[] TileHeights { get; }
        public float Length => along[along.Length - 1];

        private LevelMapPath(Data data)
        {
            Width = data.width;
            Height = data.height;
            step = Mathf.Max(1, data.step);
            centreTopToBottom = data.centreTopToBottom;
            TileHeights = new int[data.tiles != null ? data.tiles.Length : 0];
            for (int i = 0; i < TileHeights.Length; i++) { TileHeights[i] = data.tiles[i].height; }

            float first = Mathf.Clamp(data.firstFromBottom, 0, Height);
            float last = Mathf.Clamp(data.lastFromBottom, first + 1, Height);
            int count = Mathf.Max(2, Mathf.CeilToInt((last - first) / step) + 1);
            samples = new Vector2[count];
            along = new float[count];
            for (int i = 0; i < count; i++)
            {
                float y = Mathf.Lerp(first, last, (float)i / (count - 1));
                samples[i] = new Vector2(CentreAt(y) * Width, y);
                if (i > 0) { along[i] = along[i - 1] + (samples[i] - samples[i - 1]).magnitude; }
            }
        }

        public static LevelMapPath Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) { return null; }
            var data = JsonUtility.FromJson<Data>(json);
            if (data == null || data.width <= 0 || data.height <= 0 || data.centreTopToBottom == null || data.centreTopToBottom.Length < 2) { return null; }
            return new LevelMapPath(data);
        }

        // Tâm đường (0..1 theo bề ngang) ở độ cao y pixel tính từ đáy ảnh.
        public float CentreAt(float yFromBottom)
        {
            float row = (Height - Mathf.Clamp(yFromBottom, 0, Height)) / step;
            int a = Mathf.Clamp(Mathf.FloorToInt(row), 0, centreTopToBottom.Length - 1);
            int b = Mathf.Min(a + 1, centreTopToBottom.Length - 1);
            return Mathf.Lerp(centreTopToBottom[a], centreTopToBottom[b], row - a);
        }

        // Điểm ở `fraction` (0..1) chiều dài đường: x theo 0..1 bề ngang, y pixel từ đáy ảnh.
        public Vector2 PointAt(float fraction)
        {
            float target = Mathf.Clamp01(fraction) * Length;
            int hi = Array.BinarySearch(along, target);
            if (hi < 0) { hi = ~hi; }
            if (hi <= 0) { return new Vector2(samples[0].x / Width, samples[0].y); }
            if (hi >= along.Length) { hi = along.Length - 1; }
            float span = along[hi] - along[hi - 1];
            float t = span > 0 ? (target - along[hi - 1]) / span : 0;
            var point = Vector2.Lerp(samples[hi - 1], samples[hi], t);
            return new Vector2(point.x / Width, point.y);
        }
    }
}
