using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Presentation;

namespace SqueakyLane.EditorTools
{
    // 030: dựng viền xe — material, lưới làm mượt pháp tuyến cho mọi xe, gắn vào UiTheme và bỏ viền cũ của material xe.
    public static class CarOutlineTools
    {
        private const string Folder = "Assets/_Project/Art/Cars/Outline";
        private const string StylePath = Folder + "/CarOutlineStyle.asset";
        private const string ThemePath = "Assets/_Project/Config/UiTheme.asset";

        [MenuItem("Tools/Squeaky Lane/030 Art/Setup Car Outline")]
        public static void Setup()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) { AssetDatabase.CreateFolder("Assets/_Project/Art/Cars", "Outline"); }
            var mask = Template(Folder + "/M_CarOutlineMask.mat", "SqueakyLane/Car Outline Mask");
            var line = Template(Folder + "/M_CarOutline.mat", "SqueakyLane/Car Outline");
            var style = AssetDatabase.LoadAssetAtPath<CarOutlineStyle>(StylePath);
            if (style == null)
            {
                style = ScriptableObject.CreateInstance<CarOutlineStyle>();
                AssetDatabase.CreateAsset(style, StylePath);
            }

            // Dựng lại lưới từ đầu để không còn lưới cũ trỏ vào xe đã đổi.
            foreach (var old in AssetDatabase.LoadAllAssetsAtPath(StylePath))
            {
                if (old is Mesh) { UnityEngine.Object.DestroyImmediate(old, true); }
            }

            var sources = new List<Mesh>();
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs/Cars" }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var view = prefab != null ? prefab.GetComponent<CarView>() : null;
                if (view == null) { continue; }
                var model = (Transform)new SerializedObject(view).FindProperty("modelRoot").objectReferenceValue;
                foreach (var filter in model.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (filter.sharedMesh != null && !sources.Contains(filter.sharedMesh)) { sources.Add(filter.sharedMesh); }
                }
            }

            var data = new SerializedObject(style);
            data.FindProperty("mask").objectReferenceValue = mask;
            data.FindProperty("line").objectReferenceValue = line;
            var meshes = data.FindProperty("meshes");
            meshes.arraySize = sources.Count;
            for (int i = 0; i < sources.Count; i++)
            {
                var smooth = Smooth(sources[i]);
                AssetDatabase.AddObjectToAsset(smooth, style);
                var pair = meshes.GetArrayElementAtIndex(i);
                pair.FindPropertyRelative("source").objectReferenceValue = sources[i];
                pair.FindPropertyRelative("smooth").objectReferenceValue = smooth;
            }

            var tints = data.FindProperty("tints");
            if (tints.arraySize == 0)
            {
                var colors = (TileColor[])Enum.GetValues(typeof(TileColor));
                tints.arraySize = colors.Length;
                for (int i = 0; i < colors.Length; i++)
                {
                    var tint = tints.GetArrayElementAtIndex(i);
                    tint.FindPropertyRelative("color").intValue = (int)colors[i];
                    tint.FindPropertyRelative("line").colorValue = DefaultTint(colors[i]);
                }
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(style);

            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);
            var themeData = new SerializedObject(theme);
            themeData.FindProperty("carOutline").objectReferenceValue = style;
            themeData.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(theme);

            // Material xe thôi vẽ viền cũ (viền phồng theo từng phần, đứt ở cạnh gấp).
            var report = new StringBuilder();
            var lit = Shader.Find("SqueakyLane/Toy Lit");
            foreach (var guid in AssetDatabase.FindAssets("M_Car_ t:Material", new[] { "Assets/_Project/Art/Cars/AssetCar" }))
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (material.shader == lit) { continue; }
                report.Append(material.name).Append(": ").Append(material.shader.name).Append(" → Toy Lit. ");
                material.shader = lit;
                EditorUtility.SetDirty(material);
            }

            // Số vòng sáng khi chạm đổi nghĩa (độ rộng cả viền) nên đặt lại theo viền mới.
            var feel = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Project/Config/FeelConfig.asset");
            var feelData = new SerializedObject(feel);
            var ringWidth = feelData.FindProperty("touchOutlineWidth");
            if (ringWidth.floatValue < 4)
            {
                report.Append("touchOutlineWidth ").Append(ringWidth.floatValue).Append(" → 5,6.");
                ringWidth.floatValue = 5.6f;
                feelData.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(feel);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("030 viền xe: " + sources.Count + " lưới. " + report);
        }

        private static Material Template(string path, string shaderName)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) { return material; }
            var shader = Shader.Find(shaderName);
            if (shader == null) { throw new InvalidOperationException("Thiếu shader " + shaderName); }
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        // Pháp tuyến của mọi đỉnh trùng vị trí được gộp theo góc mặt, nên viền liền ở cả cạnh gấp.
        public static Mesh Smooth(Mesh source)
        {
            var vertices = source.vertices;
            var triangles = source.triangles;
            var original = source.normals;
            var sum = new Dictionary<Vector3Int, Vector3>();
            for (int i = 0; i + 2 < triangles.Length; i += 3)
            {
                var face = Vector3.Cross(vertices[triangles[i + 1]] - vertices[triangles[i]],
                    vertices[triangles[i + 2]] - vertices[triangles[i]]).normalized;
                for (int k = 0; k < 3; k++)
                {
                    var a = vertices[triangles[i + k]];
                    float angle = Vector3.Angle(vertices[triangles[i + (k + 1) % 3]] - a, vertices[triangles[i + (k + 2) % 3]] - a);
                    var key = Key(a);
                    sum.TryGetValue(key, out var total);
                    sum[key] = total + face * angle;
                }
            }

            var normals = new Vector3[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                normals[i] = sum.TryGetValue(Key(vertices[i]), out var total) && total.sqrMagnitude > 0
                    ? total.normalized : i < original.Length ? original[i] : Vector3.up;
            }

            var mesh = new Mesh
            {
                name = source.name + " viền",
                indexFormat = source.indexFormat,
                vertices = vertices,
                normals = normals,
                triangles = triangles
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Vector3Int Key(Vector3 v) => Vector3Int.RoundToInt(v * 1000);

        private static Color DefaultTint(TileColor color)
        {
            switch (color)
            {
                case TileColor.Pink: return new Color(.36f, .04f, .22f);
                case TileColor.Blue: return new Color(.03f, .12f, .38f);
                case TileColor.Yellow: return new Color(.42f, .20f, .02f);
                case TileColor.Green: return new Color(.05f, .23f, .06f);
                case TileColor.Purple: return new Color(.21f, .04f, .33f);
                case TileColor.Orange: return new Color(.40f, .12f, .02f);
                default: return new Color(.17f, .13f, .25f);
            }
        }
    }
}
