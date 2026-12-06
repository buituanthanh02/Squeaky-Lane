using UnityEngine;
using UnityEngine.Rendering;

namespace SqueakyLane.Presentation
{
    // 028: gắn bóng đổ phẳng cho một hình: mỗi lưới thêm một renderer con dùng chung mesh và material bóng.
    // Không Update; con đi theo cha nên xe chạy, xoay, co lại thì bóng theo.
    public static class PlanarShadow
    {
        public const string ChildName = "PlanarShadow";
        // Nhấc mặt bóng khỏi mặt bãi để không đè lên vạch.
        public const float Lift = .018f;
        private static readonly int PlaneId = Shader.PropertyToID("_SqlShadowY");

        // Vật không cao hơn mức này (thảm màu, đế phẳng) thì không cần bóng.
        private const float FlatHeight = .08f;
        private static float plane;
        public static void SetPlane(float worldY)
        {
            plane = worldY;
            Shader.SetGlobalFloat(PlaneId, worldY + Lift);
        }

        // Mọi lưới đang có dưới `root`, trừ chính các bóng (bóng tiếp đất cũ và bóng đổ) và chữ 3D.
        public static void CastChildren(Transform root, Material material)
        {
            if (root == null || material == null) { return; }
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.name == ChildName || filter.GetComponentInParent<ContactShadowView>() != null) { continue; }
                var renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || renderer.bounds.max.y <= plane + FlatHeight) { continue; }
                Cast(filter, material);
            }
        }

        public static void Cast(MeshFilter source, Material material)
        {
            if (source == null || material == null || source.sharedMesh == null || source.GetComponent<MeshRenderer>() == null) { return; }
            if (source.transform.Find(ChildName) != null) { return; }
            var item = new GameObject(ChildName, typeof(MeshFilter), typeof(MeshRenderer));
            item.layer = source.gameObject.layer;
            item.transform.SetParent(source.transform, false);
            var mesh = source.sharedMesh;
            item.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.GetComponent<MeshRenderer>();
            var materials = new Material[Mathf.Max(1, mesh.subMeshCount)];
            for (int i = 0; i < materials.Length; i++) { materials[i] = material; }
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
