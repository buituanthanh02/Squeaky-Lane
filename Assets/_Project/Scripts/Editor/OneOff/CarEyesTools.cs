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
    // 029: đưa bộ mắt đã duyệt (phiếu 029-d) vào game: chép hình, tạo material, dựng lưới mắt ôm sát kính
    // của từng xe và gán vào CarCatalog + FeelConfig. Ô kính nằm trong CarCatalog: ô còn trống được điền số đo,
    // ô đã có giữ nguyên, nên chỉnh số trong catalog rồi chạy lại là dựng lại lưới.
    public static class CarEyesTools
    {
        private const string Draft = "Logs/029-art/eyes/";
        private const string Art = "Assets/_Project/Art/Cars/Eyes";
        private const string CatalogPath = "Assets/_Project/Config/CarCatalog.asset";
        private const string FeelPath = "Assets/_Project/Config/FeelConfig.asset";

        // Khung vẽ chung của các lớp mắt: hình thang ô kính nằm trong khung 512×256 này.
        private const float Width = 512, Height = 256, GlassTop = 20, GlassBottom = 236, TopHalfPixels = 180, BottomHalfPixels = 236;
        private const int Columns = 24, Rows = 14;
        // Mắt nổi trên vỏ một chút; đỉnh ra quá CoveredAcross nằm ngoài phần hình nhìn thấy.
        private const float Lift = .022f, CoveredAcross = 1.05f;

        private static readonly string[] Layers = { "eye_white", "eye_mask", "eye_iris", "lid_open", "lid_squint", "lid_lower", "lid_closed" };
        private static readonly string[] Slots = { "_White", "_Mask", "_Iris", "_LidOpen", "_LidSquint", "_LidLower", "_LidClosed" };

        [MenuItem("Tools/Squeaky Lane/029 Art/Apply Car Eyes")]
        public static void Apply()
        {
            RequireEditMode();
            var catalog = RequireAsset<CarCatalog>(CatalogPath);
            var feel = RequireAsset<FeelConfig>(FeelPath);
            EnsureFolder(Art);
            foreach (var layer in Layers)
            {
                var target = Art + "/" + layer + ".png";
                if (File.Exists(target)) { continue; }
                if (!File.Exists(Draft + layer + ".png")) { throw new InvalidOperationException("Thiếu hình " + Draft + layer + ".png"); }
                File.Copy(Draft + layer + ".png", target);
            }

            AssetDatabase.Refresh();
            foreach (var layer in Layers) { Import(Art + "/" + layer + ".png"); }
            var material = BuildMaterial();

            var data = new SerializedObject(catalog);
            var entries = data.FindProperty("entries");
            int built = 0;
            for (int i = 0; i < entries.arraySize; i++)
            {
                var item = entries.GetArrayElementAtIndex(i);
                var color = (TileColor)item.FindPropertyRelative("color").intValue;
                var entry = catalog.Find(color);
                foreach (var truck in new[] { false, true })
                {
                    var glass = truck ? entry.truckGlass : entry.carGlass;
                    if (!glass.IsSet && !Measured(color, truck, out glass)) { continue; }
                    var prefab = truck ? entry.truckPrefab : entry.carPrefab;
                    var shape = Bake(prefab, glass, Art + "/eyes_" + color.ToString().ToLowerInvariant() + (truck ? "_truck" : "") + ".asset");
                    Write(item.FindPropertyRelative(truck ? "truckGlass" : "carGlass"), glass);
                    item.FindPropertyRelative(truck ? "truckEyes" : "carEyes").objectReferenceValue = shape;
                    built++;
                }
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            var settings = new SerializedObject(feel);
            settings.FindProperty("carEyesMaterial").objectReferenceValue = material;
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            Debug.Log("029: đã dựng " + built + " lưới mắt, gán CarCatalog và FeelConfig.");
        }

        // 040: lưới mắt cho xe cẩu (model Tripo): số đo kính trước trong gốc prefab CraneTruck, mí cùng màu xe vàng.
        [MenuItem("Tools/Squeaky Lane/040 Art/Apply Crane Eyes")]
        public static void ApplyCrane()
        {
            RequireEditMode();
            var theme = RequireAsset<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            var prefab = theme.CraneTruckPrefab;
            var glass = Shape(new Vector2(.45f, 1.05f), new Vector2(.575f, .75f), .31f, .36f, 1, 1, .12f, .08f, "#F7CA2B");
            var shape = Bake(prefab, glass, Art + "/eyes_crane.asset", prefab.GetComponentInChildren<MeshFilter>(true).name);
            var data = new SerializedObject(theme);
            data.FindProperty("craneEyes").objectReferenceValue = shape;
            data.FindProperty("craneEyeLid").colorValue = glass.lid;
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(theme);
            AssetDatabase.SaveAssetIfDirty(shape);
        }

        // Số đo trên lưới thân (gốc prefab): giữa mép kính trên/dưới, nửa ngang, rồi nới cho mắt đọc được trên điện thoại.
        private static bool Measured(TileColor color, bool truck, out CarCatalog.Windshield glass)
        {
            glass = default;
            if (truck)
            {
                // Sáu xe tải cùng một lưới; chỉ khác màu sơn. Màu mí lấy theo đầu xe SAU chiếu sáng (không phải colormap).
                var lids = new Dictionary<TileColor, string>
                {
                    { TileColor.Blue, "#0A86F5" }, { TileColor.Green, "#1AC957" }, { TileColor.Orange, "#F76A05" },
                    { TileColor.Pink, "#F70A86" }, { TileColor.Purple, "#9C30EE" }, { TileColor.Yellow, "#F7C205" },
                };
                if (!lids.TryGetValue(color, out var paint)) { return false; }
                // 036: xe tải đồ chơi dựng bằng khối, kính đo sẵn trong ToyTruckTools (thay số đo xe Kenney cũ).
                if (!ColorUtility.TryParseHtmlString(paint, out var lid)) { return false; }
                glass = ToyTruckTools.Windshield(lid);
                return true;
            }

            switch (color)
            {
                case TileColor.Blue: glass = Shape(new Vector2(.122f, .328f), new Vector2(.276f, .132f), .207f, .290f, 1.17f, 1.17f, .22f, .13f, "#0A86F0"); return true;
                case TileColor.Green: glass = Shape(new Vector2(.122f, .336f), new Vector2(.278f, .111f), .214f, .242f, 1.17f, 1.17f, .22f, -.06f, "#55BA24"); return true;
                case TileColor.Orange: glass = Shape(new Vector2(.063f, .364f), new Vector2(.242f, .170f), .207f, .270f, 1.17f, 1.17f, .22f, .12f, "#F78A00"); return true;
                case TileColor.Pink: glass = Shape(new Vector2(.154f, .316f), new Vector2(.306f, .131f), .219f, .280f, 1.17f, 1.17f, .22f, .12f, "#E85AA6"); return true;
                case TileColor.Purple: glass = Shape(new Vector2(.135f, .318f), new Vector2(.311f, .109f), .210f, .239f, 1.17f, 1.17f, .22f, -.06f, "#A528D0"); return true;
                case TileColor.Yellow: glass = Shape(new Vector2(.073f, .438f), new Vector2(.295f, .194f), .231f, .290f, 1.17f, 1.17f, .22f, .1f, "#F7CA2B"); return true;
                default: return false;
            }
        }

        // top/bottom là (x, y) ở giữa kính; extendUp/extendDown tính theo chiều dài mặt kính.
        private static CarCatalog.Windshield Shape(Vector2 top, Vector2 bottom, float topHalf, float bottomHalf,
            float widenTop, float widenBottom, float extendUp, float extendDown, string paint)
        {
            if (!ColorUtility.TryParseHtmlString(paint, out var lid)) { throw new ArgumentException(paint); }
            var from = new Vector3(top.x, top.y, 0);
            var to = new Vector3(bottom.x, bottom.y, 0);
            return new CarCatalog.Windshield
            {
                top = Vector3.LerpUnclamped(from, to, -extendUp), bottom = Vector3.LerpUnclamped(from, to, 1 + extendDown),
                topHalf = topHalf * widenTop, bottomHalf = bottomHalf * widenBottom, lid = lid,
            };
        }

        private static void Write(SerializedProperty target, CarCatalog.Windshield glass)
        {
            target.FindPropertyRelative("top").vector3Value = glass.top;
            target.FindPropertyRelative("bottom").vector3Value = glass.bottom;
            target.FindPropertyRelative("topHalf").floatValue = glass.topHalf;
            target.FindPropertyRelative("bottomHalf").floatValue = glass.bottomHalf;
            target.FindPropertyRelative("lid").colorValue = glass.lid;
        }

        // Lưới ô vuông trải khung vẽ lên mặt kính, uốn mượt theo vỏ xe (EyeRelief); lưu trong không gian của lưới thân.
        private static Mesh Bake(GameObject prefab, CarCatalog.Windshield glass, string path, string bodyName = "body")
        {
            MeshFilter body = null;
            foreach (var filter in prefab.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.name == bodyName) { body = filter; break; }
            }

            if (body == null || body.sharedMesh == null) { throw new InvalidOperationException(prefab.name + " thiếu lưới body"); }
            var toRoot = Matrix4x4.identity;
            for (var node = body.transform; node != null && node != prefab.transform; node = node.parent)
            {
                toRoot = Matrix4x4.TRS(node.localPosition, node.localRotation, node.localScale) * toRoot;
            }

            var points = body.sharedMesh.vertices;
            for (int i = 0; i < points.Length; i++) { points[i] = toRoot.MultiplyPoint3x4(points[i]); }
            var faces = body.sharedMesh.triangles;
            var slope = glass.bottom - glass.top;
            var normal = new Vector3(-slope.y, slope.x, 0).normalized;
            var toBody = toRoot.inverse;
            var vertices = new Vector3[(Columns + 1) * (Rows + 1)];
            var uv = new Vector2[vertices.Length];
            var flats = new Vector3[Rows + 1, Columns + 1];
            var covered = new bool[Rows + 1, Columns + 1];
            for (int row = 0; row <= Rows; row++)
            {
                for (int column = 0; column <= Columns; column++)
                {
                    float x = Width * column / Columns, y = Height * row / Rows;
                    float down = (y - GlassTop) / (GlassBottom - GlassTop);
                    float clamped = Mathf.Clamp01(down);
                    float across = (x - Width * .5f) / Mathf.Lerp(TopHalfPixels, BottomHalfPixels, clamped);
                    flats[row, column] = Vector3.LerpUnclamped(glass.top, glass.bottom, down)
                        + new Vector3(0, 0, across * Mathf.Lerp(glass.topHalf, glass.bottomHalf, clamped));
                    covered[row, column] = row > 0 && row < Rows && Mathf.Abs(across) <= CoveredAcross;
                    uv[row * (Columns + 1) + column] = new Vector2(x / Width, 1 - y / Height);
                }
            }

            var offsets = EyeRelief.Offsets(points, faces, flats, covered, normal);
            for (int row = 0; row <= Rows; row++)
            {
                for (int column = 0; column <= Columns; column++)
                {
                    var point = flats[row, column] + normal * (offsets[row, column] + Lift);
                    vertices[row * (Columns + 1) + column] = toBody.MultiplyPoint3x4(point);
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

            // Giữ asset cũ (cùng GUID) và chỉ thay hình.
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool created = mesh == null;
            if (created) { mesh = new Mesh(); }
            mesh.Clear();
            mesh.name = Path.GetFileNameWithoutExtension(path);
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            if (created) { AssetDatabase.CreateAsset(mesh, path); }
            else { EditorUtility.SetDirty(mesh); }
            return mesh;
        }

        private static Material BuildMaterial()
        {
            var shader = Shader.Find("SqueakyLane/Car Eyes");
            if (shader == null) { throw new InvalidOperationException("Thiếu shader SqueakyLane/Car Eyes"); }
            var path = Art + "/CarEyes.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            for (int i = 0; i < Layers.Length; i++) { material.SetTexture(Slots[i], RequireAsset<Texture2D>(Art + "/" + Layers[i] + ".png")); }
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void Import(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu hình " + path); }
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            // Giữ đúng tỉ lệ 512×256 và 192×224 của các lớp.
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }
    }
}
