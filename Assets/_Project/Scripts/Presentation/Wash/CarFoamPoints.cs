using System.Collections.Generic;
using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 036: chọn chỗ đặt bọt trên thân xe: các đỉnh lưới quay về camera, cách đều nhau trên màn hình, chừa mắt xe.
    public static class CarFoamPoints
    {
        private const float Spacing = .11f, FacingMin = .15f;

        // `surface` nhận mọi điểm thấy được (cho ánh lấp lánh), `foam` nhận điểm đặt bọt; cả hai theo tọa độ của `car`.
        public static void Pick(Transform car, Renderer body, Bounds? eyes, Vector3 right, Vector3 up, Vector3 toCamera,
            float eyeClearance, int foamCount, System.Random random, List<Vector3> foam, List<Vector3> surface)
        {
            foam.Clear();
            surface.Clear();
            var filter = body != null ? body.GetComponent<MeshFilter>() : null;
            if (filter == null || filter.sharedMesh == null || !filter.sharedMesh.isReadable) { return; }

            var vertices = filter.sharedMesh.vertices;
            var normals = filter.sharedMesh.normals;
            var eyeArea = eyes.HasValue ? OnScreen(eyes.Value, right, up, eyeClearance) : new Rect(1e5f, 1e5f, 0, 0);
            var order = new int[vertices.Length];
            for (int i = 0; i < order.Length; i++) { order[i] = i; }
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int swap = order[i]; order[i] = order[j]; order[j] = swap;
            }

            var taken = new List<Vector2>(foamCount);
            foreach (int index in order)
            {
                if (index >= normals.Length) { continue; }
                var world = body.transform.TransformPoint(vertices[index]);
                if (Vector3.Dot(body.transform.TransformDirection(normals[index]), toCamera) < FacingMin) { continue; }
                var local = car.InverseTransformPoint(world);
                surface.Add(local);
                if (foam.Count >= foamCount) { continue; }
                var screen = new Vector2(Vector3.Dot(world, right), Vector3.Dot(world, up));
                if (eyeArea.Contains(screen)) { continue; }
                bool near = false;
                for (int i = 0; i < taken.Count && !near; i++) { near = (taken[i] - screen).sqrMagnitude < Spacing * Spacing; }
                if (near) { continue; }
                taken.Add(screen);
                foam.Add(local);
            }
        }

        private static Rect OnScreen(Bounds bounds, Vector3 right, Vector3 up, float margin)
        {
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = -min;
            for (int corner = 0; corner < 8; corner++)
            {
                var point = bounds.center + Vector3.Scale(bounds.extents,
                    new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1));
                var screen = new Vector2(Vector3.Dot(point, right), Vector3.Dot(point, up));
                min = Vector2.Min(min, screen);
                max = Vector2.Max(max, screen);
            }

            return Rect.MinMaxRect(min.x - margin, min.y - margin, max.x + margin, max.y + margin);
        }
    }
}
