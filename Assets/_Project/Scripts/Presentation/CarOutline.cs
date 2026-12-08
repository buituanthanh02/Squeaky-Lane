using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SqueakyLane.Core.Model;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    // 030: viền của một xe. Mỗi phần lưới có một renderer con dùng lưới đã làm mượt với hai material (đánh dấu thân,
    // vẽ viền); xe đang được chạm thêm một vòng sáng bên ngoài. Material riêng cho từng xe, tạo một lần, hủy cùng xe.
    public sealed class CarOutline
    {
        public const string ChildName = "CarOutline";
        private const int RingQueue = (int)RenderQueue.Geometry + 2;
        private static readonly int RefId = Shader.PropertyToID("_Ref"), ColorId = Shader.PropertyToID("_Color"),
            WidthId = Shader.PropertyToID("_Width");

        private readonly CarOutlineStyle style;
        private readonly Material mask, line, ring;
        private readonly Material[] normal, highlighted;
        private readonly List<MeshRenderer> shells = new List<MeshRenderer>(5);
        // 042: viền chỉ bật lúc được chọn (bánh xe) — lúc thường gần như không thấy mà tốn lượt vẽ.
        private readonly List<MeshRenderer> onlyHighlighted = new List<MeshRenderer>(4);
        public bool Highlighted { get; private set; }

        public CarOutline(CarOutlineStyle settings, int carIndex)
        {
            style = settings;
            // Bit 3–7: 31 giá trị, xe cạnh nhau khác giá trị nên viền vẫn tách hai xe.
            float stencil = (carIndex % 31 + 1) << 3;
            mask = Copy(style.Mask, stencil);
            line = Copy(style.Line, stencil);
            ring = Copy(style.Line, stencil);
            line.SetFloat(WidthId, style.Width);
            ring.renderQueue = RingQueue;
            normal = new[] { mask, line };
            highlighted = new[] { mask, ring, line };
        }

        public void Build(IReadOnlyList<Renderer> sources, TileColor color, string quietPrefix = null)
        {
            line.SetColor(ColorId, style.TintFor(color));
            shells.Clear();
            onlyHighlighted.Clear();
            for (int i = 0; i < sources.Count; i++)
            {
                var source = sources[i] != null ? sources[i].GetComponent<MeshFilter>() : null;
                if (source == null || source.sharedMesh == null) { continue; }
                var child = source.transform.Find(ChildName);
                if (child == null)
                {
                    var item = new GameObject(ChildName, typeof(MeshFilter), typeof(MeshRenderer));
                    item.layer = source.gameObject.layer;
                    item.transform.SetParent(source.transform, false);
                    child = item.transform;
                }

                child.GetComponent<MeshFilter>().sharedMesh = style.Smooth(source.sharedMesh);
                var shell = child.GetComponent<MeshRenderer>();
                shell.sharedMaterials = Highlighted ? highlighted : normal;
                shell.shadowCastingMode = ShadowCastingMode.Off;
                shell.receiveShadows = false;
                shells.Add(shell);
                bool quiet = quietPrefix != null && source.name.StartsWith(quietPrefix, System.StringComparison.Ordinal);
                if (quiet) { onlyHighlighted.Add(shell); }
                shell.enabled = !quiet || Highlighted;
            }
        }

        public void Highlight(bool on, Color color, float width)
        {
            on &= width > 0;
            if (on)
            {
                ring.SetColor(ColorId, color);
                ring.SetFloat(WidthId, width);
            }

            if (on == Highlighted) { return; }
            Highlighted = on;
            foreach (var shell in shells)
            {
                if (shell != null) { shell.sharedMaterials = on ? highlighted : normal; }
            }

            foreach (var shell in onlyHighlighted)
            {
                if (shell != null) { shell.enabled = on; }
            }
        }

        public void Dispose()
        {
            Release(mask);
            Release(line);
            Release(ring);
        }

        private static Material Copy(Material template, float stencil)
        {
            var copy = new Material(template) { hideFlags = HideFlags.DontSave };
            copy.SetFloat(RefId, stencil);
            return copy;
        }
    }
}
