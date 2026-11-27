using System;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Game;
using static SqueakyLane.EditorTools.EditorAssets;

namespace SqueakyLane.EditorTools
{
    // 022: đặt importer cho mặt nạ bùn, tạo material lớp phủ và gán vào FeelConfig. Chạy lại được, không sửa scene.
    public static class MudOverlayTools
    {
        private const string Folder = "Assets/_Project/Art/VFX/Mud/";
        private const string FeelPath = "Assets/_Project/Config/FeelConfig.asset";

        [MenuItem("Tools/Squeaky Lane/022 VFX/Setup Mud Overlay")]
        public static void Build()
        {
            RequireEditMode();
            var importer = AssetImporter.GetAtPath(Folder + "mud_splat.png") as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu " + Folder + "mud_splat.png"); }
            // Mặt nạ dữ liệu: không phải màu nên đọc tuyến tính, lát lặp, có mipmap để không nhiễu khi xe nhỏ.
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = false;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();

            var shader = RequireAsset<Shader>(Folder + "CarMudOverlay.shader");
            var material = AssetDatabase.LoadAssetAtPath<Material>(Folder + "M_CarMud.mat");
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, Folder + "M_CarMud.mat");
            }

            material.shader = shader;
            material.SetTexture("_MudTex", RequireAsset<Texture2D>(Folder + "mud_splat.png"));
            EditorUtility.SetDirty(material);

            var feel = RequireAsset<FeelConfig>(FeelPath);
            var data = new SerializedObject(feel);
            data.FindProperty("mudOverlayMaterial").objectReferenceValue = material;
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(feel);
            AssetDatabase.SaveAssets();
            Debug.Log("022: đã tạo M_CarMud và gán lớp bùn phủ vào FeelConfig.");
        }
    }
}
