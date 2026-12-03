using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 040: dải cầu vồng đi theo đầu gậy. Uốn ảnh dải (ngang = chiều chạy, dọc = bảy màu) theo các điểm đã đi qua;
    // mỗi điểm mờ và thon dần theo tuổi rồi biến mất. Danh sách dùng lại, không cấp phát mỗi khung.
    public sealed class RainbowTrail : MaskableGraphic
    {
        private struct Mark
        {
            public Vector2 At;
            public float Born;
        }

        private readonly List<Mark> marks = new List<Mark>(256);
        private Texture texture;
        private float width, life = 1, now;

        public override Texture mainTexture => texture != null ? texture : s_WhiteTexture;
        public bool IsEmpty => marks.Count == 0;

        public void Setup(Texture ribbon, float ribbonWidth, float seconds)
        {
            texture = ribbon;
            width = ribbonWidth;
            life = Mathf.Max(.05f, seconds);
            raycastTarget = false;
            SetMaterialDirty();
        }

        public void Clear()
        {
            marks.Clear();
            SetVerticesDirty();
        }

        public void Add(Vector2 at, float time)
        {
            marks.Add(new Mark { At = at, Born = time });
        }

        public void Advance(float time)
        {
            now = time;
            int dead = 0;
            while (dead < marks.Count && now - marks[dead].Born >= life)
            {
                dead++;
            }

            marks.RemoveRange(0, dead);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (marks.Count < 2)
            {
                return;
            }

            for (int i = 0; i < marks.Count; i++)
            {
                var ahead = marks[Mathf.Min(i + 1, marks.Count - 1)].At - marks[Mathf.Max(i - 1, 0)].At;
                var side = new Vector2(-ahead.y, ahead.x).normalized;
                float left = Mathf.Clamp01(1 - (now - marks[i].Born) / life);
                var half = side * (width * .5f * Mathf.Lerp(.25f, 1, left));
                var tint = color;
                tint.a *= left;
                vh.AddVert(marks[i].At + half, tint, new Vector2(.5f, 1));
                vh.AddVert(marks[i].At - half, tint, new Vector2(.5f, 0));
                if (i > 0)
                {
                    int v = i * 2;
                    vh.AddTriangle(v - 2, v, v + 1);
                    vh.AddTriangle(v - 2, v + 1, v - 1);
                }
            }
        }
    }
}
