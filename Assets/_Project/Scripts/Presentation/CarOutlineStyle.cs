using System;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Presentation
{
    // 030: dữ liệu viền xe — hai material mẫu, độ rộng, màu viền theo màu xe và lưới đã làm mượt.
    // Dựng bằng menu '030 Art/Setup Car Outline'; trống thì xe không có viền.
    public sealed class CarOutlineStyle : ScriptableObject
    {
        [Serializable]
        public struct Tint
        {
            public TileColor color;
            public Color line;
        }

        [Serializable]
        public struct Smoothed
        {
            public Mesh source;
            public Mesh smooth;
        }

        [SerializeField, Tooltip("Material mẫu đánh dấu thân xe (shader Car Outline Mask).")] private Material mask = null;
        [SerializeField, Tooltip("Material mẫu vẽ viền (shader Car Outline).")] private Material line = null;
        [SerializeField, Range(0, 6), Tooltip("Độ rộng viền thường, pixel trên 1080 dòng.")] private float width = 2.4f;
        [SerializeField, Tooltip("Màu viền theo màu xe; thiếu thì dùng màu của material mẫu.")] private Tint[] tints = Array.Empty<Tint>();
        [SerializeField, Tooltip("Lưới xe đã làm mượt pháp tuyến; lưới thiếu thì dùng nguyên lưới gốc.")] private Smoothed[] meshes = Array.Empty<Smoothed>();

        public Material Mask => mask;
        public Material Line => line;
        public float Width => width;
        public bool Ready => mask != null && line != null;

        public Color TintFor(TileColor color)
        {
            foreach (var tint in tints)
            {
                if (tint.color == color) { return tint.line; }
            }

            return line != null ? line.color : Color.black;
        }

        public Mesh Smooth(Mesh source)
        {
            foreach (var pair in meshes)
            {
                if (pair.source == source && pair.smooth != null) { return pair.smooth; }
            }

            return source;
        }
    }
}
