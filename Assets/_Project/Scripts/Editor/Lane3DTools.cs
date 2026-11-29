using UnityEditor;
using UnityEngine;
using SqueakyLane.Presentation;

namespace SqueakyLane.EditorTools
{
    // 029: tạo hai material của bản thử phố 3D và gắn vào LaneTheme. Material đã có thì giữ nguyên số đã chỉnh.
    public static class Lane3DTools
    {
        private const string Folder = "Assets/_Project/Art/Town";

        [MenuItem("Tools/Squeaky Lane/029 Art/Build Lane 3D")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("Thoát Play rồi chạy lại."); return; }
            var theme = AssetDatabase.LoadAssetAtPath<LaneTheme>("Assets/_Project/Config/LaneTheme.asset");
            var ui = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            if (theme == null || ui == null || ui.CityPropMaterial == null)
            {
                Debug.LogError("Thiếu LaneTheme, UiTheme hoặc material phố cũ (chạy 016 Toy/City Setup).");
                return;
            }

            var solid = LoadOrCreate("M_TownSolid", "SqueakyLane/Town Solid");
            solid.mainTexture = ui.CityPropMaterial.mainTexture;
            EditorUtility.SetDirty(solid);
            var shadow = LoadOrCreate("M_TownShadow", "SqueakyLane/Town Shadow");
            var data = new SerializedObject(theme);
            data.FindProperty("solidMaterial").objectReferenceValue = solid;
            data.FindProperty("solidShadowMaterial").objectReferenceValue = shadow;
            data.ApplyModifiedPropertiesWithoutUndo();
            var style = new SerializedObject(ui);
            style.FindProperty("sceneStyle").enumValueIndex = (int)SceneStyle.Lane3D;
            style.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            Debug.Log("029: phố 3D là khung cảnh mặc định. Đổi qua lại trong bảng DEV > Hiển thị.");
        }

        private static Material LoadOrCreate(string name, string shader)
        {
            string path = Folder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) { return material; }
            material = new Material(Shader.Find(shader)) { name = name };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
