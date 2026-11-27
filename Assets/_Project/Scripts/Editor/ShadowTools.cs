using UnityEditor;
using UnityEngine;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;

namespace SqueakyLane.EditorTools
{
    // 028: tạo material bóng đổ phẳng (một lần) và gán vào UiTheme. Màu, độ dài, hướng bóng chỉnh trên material.
    public static class ShadowTools
    {
        public const string MaterialPath = "Assets/_Project/Art/Shaders/M_PlanarShadow.mat";

        [MenuItem("Tools/Squeaky Lane/028 Art/Setup Shadows")]
        public static void Setup()
        {
            RequireEditMode();
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                var shader = RequireAsset<Shader>("Assets/_Project/Art/Shaders/PlanarShadow.shader");
                material = new Material(shader) { enableInstancing = true };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            var theme = new SerializedObject(RequireAsset<UiTheme>(UiThemePath));
            theme.FindProperty("planarShadowMaterial").objectReferenceValue = material;
            theme.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(theme.targetObject);
            AssetDatabase.SaveAssetIfDirty(theme.targetObject);
            Debug.Log("028: bóng đổ đã gán vào UiTheme. Chỉnh màu, độ dài, hướng trên " + MaterialPath);
        }
    }
}
