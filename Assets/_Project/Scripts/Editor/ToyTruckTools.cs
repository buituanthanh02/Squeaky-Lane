using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 036: xe tải thùng hở dựng bằng khối bo tròn (người làm chọn bản "thùng hở thon" 01/12), thay xe Kenney cũ.
    // Màu không tô phẳng: mỗi đỉnh lấy một điểm trên dải tối → sáng theo hướng mặt và độ cao (nóc sáng, hông vừa,
    // gầm tối), giống mảng vẽ tay trên ảnh màu của xe con. Dải thân của mỗi màu trích từ chính xe con cùng màu.
    // Bề ngang 0,76 (xe con 0,78), cabin cao 0,37, mép thùng 0,21; đầu xe là +x như prefab xe con.
    public static class ToyTruckTools
    {
        private const string Folder = "Assets/_Project/Art/Cars/Truck";
        private const string PaintFolder = "Assets/_Project/Art/Cars/Paint";
        private const string CatalogPath = "Assets/_Project/Config/CarCatalog.asset";
        private const int AtlasWidth = 128, AtlasRows = 8;
        // Hàng trên ảnh dải màu. Hàng 4–5 rơi vào vùng "mặt nắp" của shader Toy Lit nên chỉ dùng cho màu đỏ cố định.
        private const int Dark = 0, Tire = 1, White = 2, Glass = 3, Red = 4, Yellow = 6, Body = 7;
        private const float GlassAngle = 28;
        private static readonly Vector3 GlassCenter = new Vector3(.99f, .235f, 0), GlassSize = new Vector3(.07f, .26f, .60f);
        private static readonly float[] WheelX = { .95f, -.62f, -1.0f };
        private const float WheelY = -.17f, WheelZ = .27f;

        // Dải thân tối → sáng, lấy từ màu đỉnh của xe con cùng màu (phần trăm 4, 20, 42, 65, 85, 98 theo độ sáng).
        private static readonly Dictionary<TileColor, string> BodyRamps = new Dictionary<TileColor, string>
        {
            { TileColor.Blue, "052252,093a9a,044aba,0a6fd9,37b3f2,7cd5fc" },
            { TileColor.Green, "052600,0e3802,2c6711,459319,62c629,9de954" },
            { TileColor.Orange, "7c1d03,b23002,d04a01,e37201,f89408,fbb627" },
            { TileColor.Pink, "63112e,8b2245,a32f60,bb3e7a,dc509f,f892d3" },
            { TileColor.Purple, "300f55,58198a,68229f,822db4,b93dd9,dc6af0" },
            { TileColor.Yellow, "af5309,be6c0c,cc8212,eaab0c,f3c01a,fde764" },
        };

        private static readonly string[] SharedRamps =
        {
            "15151c,2b2b36,3a3a46", "17171d,2a2a33,44444f", "9fa3c2,c9cce0,eeeff7,ffffff", "1a3f8a,2f78c8,6cc0f0,d8f1ff",
            "a01e1e,e04040", "a01e1e,e04040", "c98a0a,f3bd10,ffe35a,fff6c0",
        };

        [MenuItem("Tools/Squeaky Lane/036 Art/Build Toy Truck")]
        public static void Build()
        {
            RequireEditMode();
            var catalog = RequireAsset<CarCatalog>(CatalogPath);
            EnsureFolder(Folder);
            var body = SaveMesh(BuildBody(), Folder + "/ToyTruck_Body.asset");
            var wheel = SaveMesh(BuildWheel(), Folder + "/ToyTruck_Wheel.asset");

            var data = new SerializedObject(catalog);
            var entries = data.FindProperty("entries");
            int built = 0;
            for (int i = 0; i < entries.arraySize; i++)
            {
                var item = entries.GetArrayElementAtIndex(i);
                var color = (TileColor)item.FindPropertyRelative("color").intValue;
                var entry = catalog.Find(color);
                if (entry == null || entry.material == null || entry.truckPrefab == null || !BodyRamps.ContainsKey(color)) { continue; }
                var name = color.ToString().ToLowerInvariant();
                var atlas = SaveAtlas(color, Folder + "/truck_" + name + ".png");
                var material = SaveMaterial(entry.material, atlas, PaintFolder + "/M_TruckPaint_" + name + ".mat");
                item.FindPropertyRelative("truckMaterial").objectReferenceValue = material;
                WriteGlass(item.FindPropertyRelative("truckGlass"));
                RebuildPrefab(AssetDatabase.GetAssetPath(entry.truckPrefab), body, wheel, material);
                built++;
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            // Mắt: ô kính mới đã ghi vào catalog, dựng lại lưới mắt ôm kính bằng công cụ 029.
            CarEyesTools.Apply();
            Debug.Log("036: đã dựng xe tải đồ chơi cho " + built + " màu.");
        }

        // Ô kính trong không gian gốc prefab, cùng cách đo của CarEyesTools (giữa mép trên/dưới, nửa ngang đã nới).
        public static CarCatalog.Windshield Windshield(Color lid)
        {
            var turn = Quaternion.Euler(0, 0, GlassAngle);
            var top = GlassCenter + turn * new Vector3(GlassSize.x * .5f, GlassSize.y * .5f, 0);
            var bottom = GlassCenter + turn * new Vector3(GlassSize.x * .5f, -GlassSize.y * .5f, 0);
            return new CarCatalog.Windshield
            {
                top = Vector3.LerpUnclamped(top, bottom, -.22f), bottom = Vector3.LerpUnclamped(top, bottom, 1.13f),
                topHalf = .25f, bottomHalf = .29f, lid = lid,
            };
        }

        private static void WriteGlass(SerializedProperty target)
        {
            var glass = Windshield(target.FindPropertyRelative("lid").colorValue);
            target.FindPropertyRelative("top").vector3Value = glass.top;
            target.FindPropertyRelative("bottom").vector3Value = glass.bottom;
            target.FindPropertyRelative("topHalf").floatValue = glass.topHalf;
            target.FindPropertyRelative("bottomHalf").floatValue = glass.bottomHalf;
        }

        // Thay hình trong prefab: giữ gốc, collider, CarView, lớp bùn; con của Visual thành thân + 6 bánh "wheel-*".
        private static void RebuildPrefab(string path, Mesh body, Mesh wheel, Material material)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var view = root.GetComponent<CarView>();
                var visual = view != null ? new SerializedObject(view).FindProperty("modelRoot").objectReferenceValue as Transform : null;
                if (visual == null) { throw new InvalidOperationException(path + " thiếu modelRoot"); }
                for (int i = visual.childCount - 1; i >= 0; i--) { Object.DestroyImmediate(visual.GetChild(i).gameObject); }
                visual.localPosition = Vector3.zero;
                visual.localRotation = Quaternion.identity;
                visual.localScale = Vector3.one;
                Part(visual, "body", body, material, Vector3.zero);
                string[] rows = { "front", "middle", "back" };
                for (int i = 0; i < WheelX.Length; i++)
                {
                    Part(visual, "wheel-" + rows[i] + "-left", wheel, material, new Vector3(WheelX[i], WheelY, -WheelZ));
                    Part(visual, "wheel-" + rows[i] + "-right", wheel, material, new Vector3(WheelX[i], WheelY, WheelZ));
                }

                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void Part(Transform parent, string name, Mesh mesh, Material material, Vector3 position)
        {
            var item = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            item.layer = parent.gameObject.layer;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.GetComponent<MeshFilter>().sharedMesh = mesh;
            item.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Mesh BuildBody()
        {
            var b = new Builder();
            // Gầm, capô, cabin, cửa sổ hông, đèn nóc, gương, lưới tản nhiệt, đèn pha, cản.
            b.Box(new Vector3(-.22f, -.20f, 0), new Vector3(2.3f, .07f, .52f), .03f, Dark);
            b.Box(new Vector3(1.08f, -.04f, 0), new Vector3(.46f, .32f, .76f), .15f, Body);
            b.Box(new Vector3(.70f, .08f, 0), new Vector3(.64f, .58f, .76f), .19f, Body);
            foreach (float z in new[] { .385f, -.385f }) { b.Box(new Vector3(.66f, .245f, z), new Vector3(.30f, .15f, .02f), .05f, Glass); }
            b.Box(new Vector3(.62f, .385f, 0), new Vector3(.16f, .04f, .40f), .02f, Yellow, bias: .45f);
            foreach (float z in new[] { .40f, -.40f }) { b.Box(new Vector3(.92f, .16f, z), new Vector3(.06f, .09f, .05f), .02f, Body); }
            b.Box(new Vector3(1.31f, -.04f, 0), new Vector3(.03f, .12f, .32f), .02f, Dark);
            foreach (float z in new[] { .25f, -.25f }) { b.Box(new Vector3(1.30f, -.03f, z), new Vector3(.05f, .09f, .11f), .04f, Yellow, bias: .6f); }
            b.Box(new Vector3(1.33f, -.17f, 0), new Vector3(.10f, .09f, .76f), .04f, White, bias: -.1f);
            // Thùng hở: sàn, bốn thành màu sơn, nẹp trắng trên mép, lòng thùng tối.
            b.Box(new Vector3(-.48f, -.11f, 0), new Vector3(1.62f, .16f, .78f), .07f, Body);
            b.Box(new Vector3(-1.25f, .05f, 0), new Vector3(.08f, .28f, .78f), .04f, Body);
            foreach (float z in new[] { .355f, -.355f }) { b.Box(new Vector3(-.48f, .05f, z), new Vector3(1.62f, .28f, .07f), .035f, Body); }
            b.Box(new Vector3(.30f, .05f, 0), new Vector3(.08f, .28f, .78f), .04f, Body);
            foreach (float z in new[] { .355f, -.355f }) { b.Box(new Vector3(-.48f, .195f, z), new Vector3(1.6f, .03f, .08f), .015f, White, bias: .1f); }
            b.Box(new Vector3(-.48f, -.02f, 0), new Vector3(1.5f, .02f, .64f), .01f, Dark, bias: .2f);
            // Ba thùng hàng có băng dính.
            b.Box(new Vector3(-.95f, .09f, -.05f), new Vector3(.38f, .24f, .46f), .07f, Yellow);
            b.Box(new Vector3(-.95f, .215f, -.05f), new Vector3(.08f, .01f, .48f), .004f, White);
            b.Box(new Vector3(-.43f, .11f, .05f), new Vector3(.40f, .28f, .46f), .07f, White, turn: 10);
            b.Box(new Vector3(-.43f, .25f, .05f), new Vector3(.08f, .01f, .48f), .004f, Yellow, turn: 10);
            b.Box(new Vector3(.05f, .07f, -.05f), new Vector3(.30f, .20f, .40f), .07f, Yellow);
            // Kính chắn gió nghiêng (mắt dán lên đây) và vè bánh màu sơn.
            b.Box(GlassCenter, GlassSize, .05f, Glass, turn: GlassAngle);
            foreach (float x in WheelX)
            {
                foreach (float z in new[] { .345f, -.345f }) { b.Box(new Vector3(x, -.07f, z), new Vector3(.40f, .11f, .08f), .04f, Body, bias: -.05f); }
            }

            return b.ToMesh("ToyTruck_Body");
        }

        // Một bánh nằm giữa gốc, trục quay theo z (CarBody quay quanh trục "lùi" của xe): lốp, mâm trắng, tâm tối.
        private static Mesh BuildWheel()
        {
            var b = new Builder();
            b.Disc(Vector3.zero, .155f, .15f, Tire, 0);
            b.Disc(Vector3.zero, .08f, .16f, White, .3f);
            b.Disc(Vector3.zero, .03f, .17f, Dark, 0);
            return b.ToMesh("ToyTruck_Wheel");
        }

        private static Texture2D SaveAtlas(TileColor color, string path)
        {
            var texture = new Texture2D(AtlasWidth, AtlasRows, TextureFormat.RGB24, false);
            for (int row = 0; row < AtlasRows; row++)
            {
                var keys = (row == Body ? BodyRamps[color] : SharedRamps[row]).Split(',');
                var points = new Color[keys.Length];
                for (int i = 0; i < keys.Length; i++) { ColorUtility.TryParseHtmlString("#" + keys[i], out points[i]); }
                for (int x = 0; x < AtlasWidth; x++)
                {
                    float f = x / (AtlasWidth - 1f) * (points.Length - 1);
                    int a = Mathf.Min(points.Length - 2, (int)f);
                    texture.SetPixel(x, row, Color.Lerp(points[a], points[a + 1], f - a));
                }
            }

            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // Chép material xe con cùng màu (giữ số bóng/viền sáng kiểu E), chỉ đổi ảnh màu.
        private static Material SaveMaterial(Material source, Texture2D atlas, string path)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(source);
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.CopyPropertiesFromMaterial(source);
            }

            material.mainTexture = atlas;
            EditorUtility.SetDirty(material);
            return material;
        }

        // Giữ asset cũ (cùng GUID) khi dựng lại.
        private static Mesh SaveMesh(Mesh built, string path)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                AssetDatabase.CreateAsset(built, path);
                return built;
            }

            mesh.Clear();
            mesh.indexFormat = built.indexFormat;
            mesh.SetVertices(built.vertices);
            mesh.SetNormals(built.normals);
            mesh.SetUVs(0, built.uv);
            mesh.SetTriangles(built.triangles, 0);
            mesh.RecalculateBounds();
            Object.DestroyImmediate(built);
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        private sealed class Builder
        {
            private static readonly Vector3[] Faces = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<Vector3> normals = new List<Vector3>();
            private readonly List<Vector2> uv = new List<Vector2>();
            private readonly List<int> triangles = new List<int>();

            // Độ sáng như xe con: theo hướng mặt, cao dần thì sáng dần, giữa nóc sáng hơn mép.
            private static float Shade(Vector3 normal, float height, float across, float bias)
            {
                return Mathf.Clamp01(.40f + .45f * normal.y + .22f * (height - .5f) + (normal.y > .8f ? .10f * (1 - across) : 0) + bias);
            }

            private static float Row(int row) => (row + .5f) / AtlasRows;

            // Hộp bo tròn: lưới dày ở dải bo, thưa ở mặt phẳng; đỉnh ép lên khối cầu góc để pháp tuyến mượt.
            public void Box(Vector3 center, Vector3 size, float radius, int row, float turn = 0, float bias = 0)
            {
                var rotation = Quaternion.Euler(0, 0, turn);
                var half = size * .5f;
                radius = Mathf.Min(radius, Mathf.Min(half.x, Mathf.Min(half.y, half.z)));
                var limit = half - Vector3.one * radius;
                int steps = radius < .02f ? 1 : 3;
                foreach (var face in Faces)
                {
                    var u = Mathf.Abs(face.y) > .5f ? Vector3.right : Vector3.up;
                    var w = Vector3.Cross(face, u);
                    var us = Stops(Vector3.Dot(Abs(u), half), radius, steps);
                    var ws = Stops(Vector3.Dot(Abs(w), half), radius, steps);
                    int start = vertices.Count;
                    foreach (float a in us)
                    {
                        foreach (float c in ws)
                        {
                            var p = Vector3.Scale(face, half) + u * a + w * c;
                            var inner = new Vector3(Mathf.Clamp(p.x, -limit.x, limit.x), Mathf.Clamp(p.y, -limit.y, limit.y), Mathf.Clamp(p.z, -limit.z, limit.z));
                            var offset = p - inner;
                            var normal = offset.sqrMagnitude > 1e-10f ? offset.normalized : face;
                            var local = inner + normal * radius;
                            var worldNormal = rotation * normal;
                            vertices.Add(center + rotation * local);
                            normals.Add(worldNormal);
                            uv.Add(new Vector2(Shade(worldNormal, (local.y + half.y) / size.y, Mathf.Abs(local.z) / half.z, bias), Row(row)));
                        }
                    }

                    int across = ws.Count;
                    for (int i = 0; i < us.Count - 1; i++)
                    {
                        for (int j = 0; j < across - 1; j++)
                        {
                            int a = start + i * across + j, b = a + across;
                            Quad(a, b, b + 1, a + 1, rotation * face);
                        }
                    }
                }
            }

            // Đĩa trụ theo trục z: hai mặt đĩa và vành; vành sáng phía trên, tối phía dưới.
            public void Disc(Vector3 center, float radius, float width, int row, float bias)
            {
                const int Segments = 22;
                foreach (float side in new[] { -1f, 1f })
                {
                    var normal = Vector3.forward * side;
                    int hub = vertices.Count;
                    Add(center + normal * width * .5f, normal, new Vector2(Mathf.Clamp01(.55f + bias), Row(row)));
                    for (int k = 0; k <= Segments; k++)
                    {
                        float angle = k * Mathf.PI * 2 / Segments;
                        Add(center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, side * width * .5f), normal,
                            new Vector2(Mathf.Clamp01(.35f + .25f * Mathf.Sin(angle) + bias), Row(row)));
                    }

                    for (int k = 0; k < Segments; k++) { Triangle(hub, hub + 1 + k, hub + 2 + k, normal); }
                }

                int ring = vertices.Count;
                for (int k = 0; k <= Segments; k++)
                {
                    float angle = k * Mathf.PI * 2 / Segments;
                    var radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
                    var shade = new Vector2(Mathf.Clamp01(.3f + .4f * radial.y + bias), Row(row));
                    Add(center + radial * radius + Vector3.back * width * .5f, radial, shade);
                    Add(center + radial * radius + Vector3.forward * width * .5f, radial, shade);
                }

                for (int k = 0; k < Segments; k++)
                {
                    int a = ring + k * 2;
                    float angle = (k + .5f) * Mathf.PI * 2 / Segments;
                    Quad(a, a + 1, a + 3, a + 2, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0));
                }
            }

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                if (vertices.Count > 65000) { mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; }
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateBounds();
                return mesh;
            }

            // Mốc trên một cạnh mặt: dày trong dải bo hai đầu, một đoạn phẳng ở giữa.
            private static List<float> Stops(float half, float radius, int steps)
            {
                var stops = new List<float>();
                for (int i = 0; i <= steps; i++) { stops.Add(-half + radius * i / steps); }
                for (int i = steps; i >= 0; i--)
                {
                    float value = half - radius * i / steps;
                    if (value > stops[stops.Count - 1] + 1e-5f) { stops.Add(value); }
                }

                return stops;
            }

            private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

            private void Add(Vector3 position, Vector3 normal, Vector2 coordinate)
            {
                vertices.Add(position);
                normals.Add(normal);
                uv.Add(coordinate);
            }

            private void Quad(int a, int b, int c, int d, Vector3 facing)
            {
                Triangle(a, b, c, facing);
                Triangle(a, c, d, facing);
            }

            // Thứ tự đỉnh theo hướng mặt cần quay ra, để khỏi phải nhớ chiều kim đồng hồ cho từng mặt.
            private void Triangle(int a, int b, int c, Vector3 facing)
            {
                if (Vector3.Dot(Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]), facing) < 0) { (b, c) = (c, b); }
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
            }
        }
    }
}
