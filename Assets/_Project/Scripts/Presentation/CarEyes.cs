using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: đôi mắt dán lên kính chắn gió của một xe trong bãi. Chỉ hiện khi đầu xe quay về phía người chơi.
    // Đứng yên thì liếc quanh và chớp; đang chạy thì nheo lại. Không biết luật chơi: chỉ nhìn xe đi hay đứng.
    public sealed class CarEyes : MonoBehaviour
    {
        // Ô kính của một dáng xe, trong không gian của lưới thân (đầu xe là +x).
        [System.Serializable]
        public struct Windshield
        {
            [Tooltip("Điểm giữa mép trên và mép dưới ô kính.")] public Vector3 top, bottom;
            [Tooltip("Nửa bề ngang ô kính ở mép trên và mép dưới.")] public float topHalf, bottomHalf;
            [Tooltip("Màu mí (màu sơn quanh kính).")] public Color paint;
        }

        // Khung vẽ chung của các lớp mắt (phiếu 029-d): hình thang ô kính nằm trong khung này.
        private const float Width = 512, Height = 256, GlassTop = 20, GlassBottom = 236, TopHalfPixels = 180, BottomHalfPixels = 236;
        private const int Columns = 24, Rows = 14;
        private const float Lift = .02f, Reach = .25f, Depth = .07f;
        private const float LowerHidden = 20, LowerBlink = -17, LowerSquint = -36;

        private static readonly int PaintId = Shader.PropertyToID("_Paint"), LookId = Shader.PropertyToID("_Look"),
            LidId = Shader.PropertyToID("_Lid"), FadeId = Shader.PropertyToID("_Fade");
        private static readonly Vector2[] Glances = { Vector2.zero, new Vector2(-37, -1), new Vector2(37, -1), new Vector2(0, -31) };

        private Transform car;
        private MeshRenderer decal;
        private Mesh mesh;
        private MaterialPropertyBlock block;
        private FeelConfig feel;
        private Vector3 towardViewer, lastPosition;
        private Color paint;
        private System.Random random;
        private Vector2 look, lookFrom, lookTo;
        private float lookAge, lookWait, blinkWait, blink = -1, squint, hold;
        private bool placed;

        // Xem thử và test tự bơm thời gian thì tắt nhịp theo khung hình.
        public bool Manual { get; set; }
        public float Squint => squint;
        public bool Shown => decal != null && decal.enabled;

        public static CarEyes Attach(Transform car, MeshFilter body, Material material, Windshield glass,
            Vector3 towardViewer, FeelConfig feel, int seed)
        {
            var item = new GameObject("029 Eyes", typeof(MeshFilter), typeof(MeshRenderer));
            item.layer = body.gameObject.layer;
            item.transform.SetParent(body.transform, false);
            var eyes = item.AddComponent<CarEyes>();
            eyes.car = car;
            eyes.feel = feel;
            eyes.towardViewer = new Vector3(towardViewer.x, 0, towardViewer.z).normalized;
            eyes.paint = glass.paint;
            eyes.random = new System.Random(seed * 7919 + 29);
            eyes.block = new MaterialPropertyBlock();
            eyes.mesh = BuildMesh(body.sharedMesh, glass);
            item.GetComponent<MeshFilter>().sharedMesh = eyes.mesh;
            eyes.decal = item.GetComponent<MeshRenderer>();
            eyes.decal.sharedMaterial = material;
            eyes.decal.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            eyes.decal.receiveShadows = false;
            eyes.lookWait = eyes.Between(.1f, feel.EyeLookInterval.y);
            eyes.blinkWait = eyes.Between(.4f, feel.EyeBlinkInterval.y);
            eyes.Advance(0);
            return eyes;
        }

        private void LateUpdate()
        {
            if (!Manual)
            {
                Advance(Time.deltaTime);
            }
        }

        private void OnDestroy()
        {
            UnityObjects.Release(mesh);
        }

        public void Advance(float seconds)
        {
            if (car == null || decal == null)
            {
                return;
            }

            Watch(seconds);
            float facing = Mathf.InverseLerp(.6f, .92f, Vector3.Dot(car.right, towardViewer));
            decal.enabled = facing > 0;
            bool moving = hold > 0;
            squint = Mathf.MoveTowards(squint, moving ? 1 : 0, seconds / Mathf.Max(.01f, feel.EyeSquintSeconds));
            Glance(seconds, moving);
            Blink(seconds, moving);
            Paint(facing);
        }

        // Xe đang đi hay đứng, đọc từ vị trí. Nhảy chỗ (Hoàn tác, cổng dịch chuyển) không tính là chạy.
        private void Watch(float seconds)
        {
            var position = car.position;
            float step = placed ? (position - lastPosition).magnitude : 0;
            lastPosition = position;
            placed = true;
            if (seconds <= 0)
            {
                return;
            }

            hold = step > .25f * seconds && step < .8f ? feel.EyeSquintHoldSeconds : Mathf.Max(0, hold - seconds);
        }

        private void Glance(float seconds, bool moving)
        {
            lookWait -= seconds;
            if (!moving && lookWait <= 0)
            {
                lookWait = Between(feel.EyeLookInterval.x, feel.EyeLookInterval.y);
                int roll = random.Next(100);
                lookFrom = look;
                lookTo = Glances[roll < 34 ? 0 : roll < 60 ? 1 : roll < 86 ? 2 : 3];
                lookAge = 0;
            }

            lookAge += seconds;
            float t = Mathf.SmoothStep(0, 1, lookAge / Mathf.Max(.01f, feel.EyeLookSeconds));
            look = Vector2.Lerp(lookFrom, lookTo, t);
        }

        private void Blink(float seconds, bool moving)
        {
            if (blink >= 0)
            {
                blink += seconds / Mathf.Max(.01f, feel.EyeBlinkSeconds);
                if (blink >= 1)
                {
                    blink = -1;
                }

                return;
            }

            blinkWait -= seconds;
            if (!moving && squint <= 0 && blinkWait <= 0)
            {
                blinkWait = Between(feel.EyeBlinkInterval.x, feel.EyeBlinkInterval.y);
                blink = 0;
            }
        }

        private void Paint(float facing)
        {
            float closing = blink < 0 || squint > 0 ? 0 : 1 - Mathf.Abs(blink * 2 - 1);
            float upper, kind, lower;
            if (closing > .5f)
            {
                kind = 2;
                upper = Mathf.Lerp(-90, 0, (closing - .5f) * 2);
                lower = LowerHidden;
            }
            else if (closing > 0)
            {
                kind = 0;
                upper = Mathf.Lerp(0, 51, closing * 2);
                lower = Mathf.Lerp(LowerHidden, LowerBlink, closing * 2);
            }
            else
            {
                // Sụp mí: mí mở hạ xuống nửa đường rồi đổi sang hình mí nheo.
                kind = squint > .5f ? 1 : 0;
                upper = squint > .5f ? Mathf.Lerp(-14, 6, squint * 2 - 1) : Mathf.Lerp(0, 40, squint * 2);
                lower = Mathf.Lerp(LowerHidden, LowerSquint, squint);
            }

            var gaze = Vector2.Lerp(look, new Vector2(0, 3), squint);
            block.SetColor(PaintId, paint);
            block.SetVector(LookId, new Vector4(gaze.x, gaze.y, 0, 0));
            block.SetVector(LidId, new Vector4(upper, kind, lower, 0));
            block.SetFloat(FadeId, facing);
            decal.SetPropertyBlock(block);
        }

        private float Between(float low, float high) => low + (float)random.NextDouble() * (high - low);

        // Lưới ô vuông trải khung vẽ lên mặt kính; mỗi đỉnh được ép sát vỏ xe để mắt cong theo kính.
        private static Mesh BuildMesh(Mesh body, Windshield glass)
        {
            var slope = glass.bottom - glass.top;
            var normal = new Vector3(-slope.y, slope.x, 0).normalized;
            var points = body.vertices;
            var faces = body.triangles;
            var vertices = new Vector3[(Columns + 1) * (Rows + 1)];
            var uv = new Vector2[vertices.Length];
            for (int row = 0; row <= Rows; row++)
            {
                for (int column = 0; column <= Columns; column++)
                {
                    float x = Width * column / Columns, y = Height * row / Rows;
                    float down = (y - GlassTop) / (GlassBottom - GlassTop);
                    float clamped = Mathf.Clamp01(down);
                    float across = (x - Width * .5f) / Mathf.Lerp(TopHalfPixels, BottomHalfPixels, clamped);
                    var flat = Vector3.LerpUnclamped(glass.top, glass.bottom, down)
                        + new Vector3(0, 0, across * Mathf.Lerp(glass.topHalf, glass.bottomHalf, clamped));
                    int index = row * (Columns + 1) + column;
                    vertices[index] = Press(points, faces, flat, normal) + normal * Lift;
                    uv[index] = new Vector2(x / Width, 1 - y / Height);
                }
            }

            var triangles = new List<int>(Columns * Rows * 6);
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    int a = row * (Columns + 1) + column, b = a + 1, c = a + Columns + 1, d = c + 1;
                    triangles.AddRange(new[] { a, b, c, b, d, c });
                }
            }

            var result = new Mesh { name = "029 Eyes", hideFlags = HideFlags.DontSave };
            result.vertices = vertices;
            result.uv = uv;
            result.SetTriangles(triangles, 0);
            result.RecalculateBounds();
            return result;
        }

        // Bắn tia từ ngoài vào theo pháp tuyến kính; không trúng gần mặt phẳng kính thì giữ điểm phẳng.
        private static Vector3 Press(Vector3[] points, int[] faces, Vector3 flat, Vector3 normal)
        {
            var origin = flat + normal * Reach;
            var direction = -normal;
            float nearest = Reach + Depth;
            bool hit = false;
            for (int i = 0; i < faces.Length; i += 3)
            {
                var a = points[faces[i]];
                var edge1 = points[faces[i + 1]] - a;
                var edge2 = points[faces[i + 2]] - a;
                var p = Vector3.Cross(direction, edge2);
                float determinant = Vector3.Dot(edge1, p);
                if (determinant > -1e-8f && determinant < 1e-8f)
                {
                    continue;
                }

                var s = origin - a;
                float u = Vector3.Dot(s, p) / determinant;
                if (u < 0 || u > 1)
                {
                    continue;
                }

                var q = Vector3.Cross(s, edge1);
                float v = Vector3.Dot(direction, q) / determinant;
                if (v < 0 || u + v > 1)
                {
                    continue;
                }

                float distance = Vector3.Dot(edge2, q) / determinant;
                if (distance > Reach - Depth && distance < nearest)
                {
                    nearest = distance;
                    hit = true;
                }
            }

            return hit ? origin + direction * nearest : flat;
        }
    }
}
