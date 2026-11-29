using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;

namespace SqueakyLane.EditorTools
{
    // 029: dựng phố một lối ra từ atlas hình (tools/make-town-atlas.py): material, LaneTheme và bật trong UiTheme.
    // Chạy lại được: giữ số đo và màu đã chỉnh trong LaneTheme, chỉ cập nhật hình.
    public static class LaneTownTools
    {
        private const string Folder = "Assets/_Project/Art/Town";
        private const string AtlasPath = Folder + "/town_atlas.png";
        private const string ThemePath = "Assets/_Project/Config/LaneTheme.asset";

        [Serializable]
        private struct Cell { public float x, y, w, h; public Rect Rect => new Rect(x, y, w, h); }
        [Serializable]
        private struct Entry { public string name, group; public float width, aspect, x, y, w, h; }
        [Serializable]
        private sealed class Atlas { public Cell shadow; public Entry[] props = null; }

        [MenuItem("Tools/Squeaky Lane/029 Art/Build Lane Town")]
        public static void Build()
        {
            RequireEditMode();
            var json = File.ReadAllText(Folder + "/town_atlas.json");
            var atlas = JsonUtility.FromJson<Atlas>(json);
            if (atlas == null || atlas.props == null || atlas.props.Length == 0) { throw new InvalidOperationException("town_atlas.json trống."); }

            AssetDatabase.ImportAsset(AtlasPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(AtlasPath) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu " + AtlasPath); }
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            var texture = RequireAsset<Texture2D>(AtlasPath);

            var ground = Material(Folder + "/LaneGround.mat", "SqueakyLane/Town Ground");
            var props = Material(Folder + "/LaneProps.mat", "Sprites/Default");
            props.mainTexture = texture;
            // Vẽ trước các hiệu ứng trong suốt khác (bọt, vệt) để không che chúng.
            props.renderQueue = 2900;
            EditorUtility.SetDirty(props);

            var theme = AssetDatabase.LoadAssetAtPath<LaneTheme>(ThemePath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<LaneTheme>();
                AssetDatabase.CreateAsset(theme, ThemePath);
            }

            var camera = RequireAsset<CameraConfig>("Assets/_Project/Config/CameraConfig.asset");
            var data = new SerializedObject(theme);
            data.FindProperty("viewTilt").floatValue = camera.TiltDegrees;
            data.FindProperty("groundMaterial").objectReferenceValue = ground;
            data.FindProperty("propMaterial").objectReferenceValue = props;
            data.FindProperty("shadowUv").rectValue = atlas.shadow.Rect;
            var list = data.FindProperty("props");
            list.arraySize = atlas.props.Length;
            for (int i = 0; i < atlas.props.Length; i++)
            {
                var source = atlas.props[i];
                var item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("name").stringValue = source.name;
                item.FindPropertyRelative("group").enumValueIndex = (int)Enum.Parse(typeof(PropGroup), source.group);
                item.FindPropertyRelative("uv").rectValue = new Rect(source.x, source.y, source.w, source.h);
                item.FindPropertyRelative("width").floatValue = source.width;
                item.FindPropertyRelative("aspect").floatValue = source.aspect;
            }

            data.ApplyModifiedPropertiesWithoutUndo();

            var ui = new SerializedObject(RequireAsset<UiTheme>(UiThemePath));
            ui.FindProperty("laneTheme").objectReferenceValue = theme;
            // Đang dùng phố 3D thì giữ nguyên: menu này chỉ cập nhật đường, màu và tranh.
            var style = ui.FindProperty("sceneStyle");
            if (style.enumValueIndex != (int)SceneStyle.Lane3D) { style.enumValueIndex = (int)SceneStyle.Lane; }
            ui.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            Debug.Log($"029: phố một lối ra dùng {atlas.props.Length} vật trang trí.");
        }

        private static Material Material(string path, string shaderName)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) { return material; }
            var shader = Shader.Find(shaderName);
            if (shader == null) { throw new InvalidOperationException("Thiếu shader " + shaderName); }
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
