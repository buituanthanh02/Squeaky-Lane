using System.Collections.Generic;
using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 036: lớp vệt sáng quét qua thân xe vừa sạch. Mỗi phần lưới của xe có một renderer phủ đi kèm, dựng lần đầu cần tới.
    public sealed class CarShine
    {
        public const string ChildName = "036 Shine";
        private const float From = -1.7f, To = 1.9f;
        private static readonly int PositionId = Shader.PropertyToID("_T"), CentreId = Shader.PropertyToID("_Centre");

        private readonly List<Renderer> overlays = new List<Renderer>(8);
        private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        private Renderer built;
        private float age, duration;

        public bool Playing => duration > 0;

        public void Play(Renderer[] parts, Material material, float seconds)
        {
            if (parts == null || parts.Length == 0 || material == null || seconds <= 0) { return; }
            // Đổi màu là đổi cả hình xe: lớp phủ cũ đã mất theo hình cũ thì dựng lại.
            if (built != parts[0] || overlays.Count == 0 || overlays[0] == null) { Build(parts, material); }
            age = 0;
            duration = seconds;
        }

        public void Advance(Vector3 carPosition, float seconds)
        {
            if (duration <= 0) { return; }
            age += seconds;
            if (age >= duration) { Stop(); return; }
            block.SetFloat(PositionId, Mathf.Lerp(From, To, age / duration));
            block.SetVector(CentreId, carPosition + Vector3.up * .1f);
            for (int i = 0; i < overlays.Count; i++)
            {
                if (overlays[i] == null) { continue; }
                overlays[i].SetPropertyBlock(block);
                overlays[i].enabled = true;
            }
        }

        public void Stop()
        {
            duration = 0;
            for (int i = 0; i < overlays.Count; i++) { if (overlays[i] != null) { overlays[i].enabled = false; } }
        }

        private void Build(Renderer[] parts, Material material)
        {
            foreach (var old in overlays) { if (old != null) { UnityObjects.Release(old.gameObject); } }
            overlays.Clear();
            built = parts[0];
            foreach (var part in parts)
            {
                var source = part != null ? part.GetComponent<MeshFilter>() : null;
                if (source == null || source.sharedMesh == null) { continue; }
                var item = new GameObject(ChildName, typeof(MeshFilter), typeof(MeshRenderer));
                item.layer = part.gameObject.layer;
                item.transform.SetParent(part.transform, false);
                item.GetComponent<MeshFilter>().sharedMesh = source.sharedMesh;
                var renderer = item.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.enabled = false;
                overlays.Add(renderer);
            }
        }
    }
}
