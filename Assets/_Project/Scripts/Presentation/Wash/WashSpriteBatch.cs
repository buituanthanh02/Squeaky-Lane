using UnityEngine;

namespace SqueakyLane.Presentation
{
    // Thứ tự khớp ô trong atlas 4 × 2 (tools/make-wash-art.py).
    public enum WashSprite { Foam, Bubble, Streak, Drop, Mist, Glint, Star, Ring }

    // Thứ tự vẽ: lớp sau đè lớp trước. Glow vẽ bằng material cộng sáng.
    public enum WashLayer { Mist, Water, Foam, Bubble, Star, Glow }

    // Một hình hiệu ứng đang sống. Follow khác null thì Position là tọa độ trong Follow.
    public struct WashParticle
    {
        public WashSprite Sprite;
        public WashLayer Layer;
        public Transform Follow;
        public Vector3 Position, Velocity;
        public Color32 Color;
        public float Born, Life, Size, EndSize, Angle, Spin, Gravity, Drag, Lift, FadeIn;
        // Align: quay theo chiều bay; Stretch: kéo dài theo chiều đó. Pop: phồng quá cỡ rồi về. Twinkle: cỡ theo hình sin.
        public float Stretch;
        public bool Align, Pop, Twinkle;
        // Lượt rửa sinh ra hình này, để bọt của đúng xe đó bung ra lúc sạch.
        public int Owner;
    }

    // 036: vẽ mọi hình hiệu ứng rửa xe bằng một lưới động quay về camera: hai lượt vẽ, không sinh object hay material lúc chơi.
    public sealed class WashSpriteBatch
    {
        // Hình vẽ trong 112/128 px mỗi ô nên tấm vuông phải to hơn cỡ hình cần thấy.
        private const float CellScale = 128f / 112f;
        // Sống lâu hơn số này nghĩa là chờ người gọi bung ra (bọt trên xe).
        public const float Held = 600;

        private readonly WashParticle[] items;
        private readonly Vector3[] vertices;
        private readonly Vector2[] uvs;
        private readonly Color32[] colors;
        private readonly int[] solid, glow;
        private readonly Mesh mesh;
        private int count;

        public WashSpriteBatch(int capacity)
        {
            items = new WashParticle[capacity];
            vertices = new Vector3[capacity * 4];
            uvs = new Vector2[capacity * 4];
            colors = new Color32[capacity * 4];
            solid = new int[capacity * 6];
            glow = new int[capacity * 6];
            mesh = new Mesh { name = "036 Wash Sprites", hideFlags = HideFlags.HideAndDontSave };
            mesh.MarkDynamic();
        }

        public Mesh Mesh => mesh;
        public int Count => count;
        public int Capacity => items.Length;
        public WashParticle this[int index] { get => items[index]; set => items[index] = value; }

        public bool Add(in WashParticle particle)
        {
            if (count >= items.Length) { return false; }
            items[count++] = particle;
            return true;
        }

        public void Clear()
        {
            count = 0;
            if (mesh != null) { mesh.Clear(); }
        }

        public void Dispose() => UnityObjects.Release(mesh);

        // Bỏ hình hết đời; giữ thứ tự sinh để hình mới đè lên hình cũ cùng lớp.
        public void Expire(float now)
        {
            int kept = 0;
            for (int i = 0; i < count; i++)
            {
                if (now - items[i].Born > items[i].Life || (items[i].Follow == null && (object)items[i].Follow != null)) { continue; }
                items[kept++] = items[i];
            }

            count = kept;
        }

        public void Draw(float now, Vector3 right, Vector3 up, Vector3 toCamera)
        {
            int quads = 0, solidCount = 0, glowCount = 0;
            for (int layer = 0; layer <= (int)WashLayer.Glow; layer++)
            {
                for (int i = 0; i < count; i++)
                {
                    if ((int)items[i].Layer != layer || !Quad(items[i], now, right, up, toCamera, quads * 4)) { continue; }
                    if (layer == (int)WashLayer.Glow) { Triangles(glow, ref glowCount, quads * 4); }
                    else { Triangles(solid, ref solidCount, quads * 4); }
                    quads++;
                }
            }

            mesh.Clear();
            if (quads == 0) { return; }
            mesh.SetVertices(vertices, 0, quads * 4);
            mesh.SetUVs(0, uvs, 0, quads * 4);
            mesh.SetColors(colors, 0, quads * 4);
            mesh.subMeshCount = 2;
            mesh.SetTriangles(solid, 0, solidCount, 0, false);
            mesh.SetTriangles(glow, 0, glowCount, 1, false);
            // Hình nằm quanh bãi; một khung bao lớn cố định khỏi phải tính lại mỗi khung.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 200);
        }

        private static void Triangles(int[] indices, ref int used, int first)
        {
            indices[used++] = first; indices[used++] = first + 1; indices[used++] = first + 2;
            indices[used++] = first; indices[used++] = first + 2; indices[used++] = first + 3;
        }

        private bool Quad(in WashParticle p, float now, Vector3 right, Vector3 up, Vector3 toCamera, int first)
        {
            float age = now - p.Born;
            if (age < 0 || age > p.Life) { return false; }
            float u = p.Life >= Held ? 0 : age / Mathf.Max(.0001f, p.Life);
            var position = p.Position;
            position += p.Drag > 0 ? p.Velocity * ((1 - Mathf.Exp(-p.Drag * age)) / p.Drag) : p.Velocity * age;
            position.y -= .5f * p.Gravity * age * age;
            if (p.Follow != null) { position = p.Follow.TransformPoint(position); }

            float appear = p.FadeIn > 0 ? Mathf.Clamp01(age / p.FadeIn) : 1;
            float size = p.Twinkle ? p.Size * Mathf.Sin(Mathf.PI * u) : Mathf.Lerp(p.Size, p.EndSize, u);
            if (p.Pop) { size *= appear * (1.7f - .7f * appear); }
            float alpha = (p.Pop ? 1 : appear) * (u > .65f ? (1 - u) / .35f : 1);

            float angle = (p.Angle + p.Spin * age) * Mathf.Deg2Rad;
            if (p.Align)
            {
                var velocity = p.Velocity;
                velocity.y -= p.Gravity * age;
                angle = Mathf.Atan2(Vector3.Dot(velocity, up), Vector3.Dot(velocity, right));
            }

            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle), half = size * .5f * CellScale;
            var axisX = (right * cos + up * sin) * (half * (p.Align ? p.Stretch : 1));
            var axisY = (up * cos - right * sin) * half;
            // Kéo về phía camera trực giao: không dời trên màn hình, chỉ để hình nổi trên thân xe.
            position += toCamera * p.Lift;
            vertices[first] = position - axisX - axisY;
            vertices[first + 1] = position - axisX + axisY;
            vertices[first + 2] = position + axisX + axisY;
            vertices[first + 3] = position + axisX - axisY;

            int cell = (int)p.Sprite;
            float x = cell % 4 * .25f, y = cell < 4 ? .5f : 0;
            uvs[first] = new Vector2(x, y);
            uvs[first + 1] = new Vector2(x, y + .5f);
            uvs[first + 2] = new Vector2(x + .25f, y + .5f);
            uvs[first + 3] = new Vector2(x + .25f, y);

            var color = p.Color;
            color.a = (byte)Mathf.RoundToInt(color.a * Mathf.Clamp01(alpha));
            colors[first] = colors[first + 1] = colors[first + 2] = colors[first + 3] = color;
            return true;
        }
    }
}
