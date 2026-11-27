using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SqueakyLane.Editor
{
    internal static class JuicyVfxTools
    {
        private const string TexturePath = "Assets/_Project/Art/VFX/Textures/juicy_particles.png";
        private const string MaterialPath = "Assets/_Project/Art/VFX/Materials/M_JuicyParticles.mat";
        private const string PrefabPath = "Assets/_Project/Prefabs/CoreFeel.prefab";
        private const string ConfigPath = "Assets/_Project/Config/FeelConfig.asset";
        private const int TileSize = 128;
        private const int AtlasSize = TileSize * 2;

        [MenuItem("Tools/Squeaky Lane/028 VFX/Apply Juicy Particles")]
        private static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                throw new InvalidOperationException("Thoát Play và đóng Prefab Mode trước khi chỉnh CoreFeel.");
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var config = AssetDatabase.LoadMainAssetAtPath(ConfigPath);
            var shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
            if (prefab == null || config == null || shader == null)
            {
                throw new InvalidOperationException("Thiếu CoreFeel, FeelConfig hoặc shader hạt Built-in.");
            }

            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                // Giữ các tham chiếu và tên con để Unity giữ fileID.
                var jets = FindParticle(root, "Nước");
                var bubbles = FindParticle(root, "Bọt");
                var sparkles = FindParticle(root, "Sao");
                var settings = new SerializedObject(config);
                SetFeel(settings, "water", 21, .36f, .33f, 2.65f);
                SetFeel(settings, "bubbles", 18, .43f, .46f, 1.85f);
                SetFeel(settings, "sparkles", 9, .34f, .46f, 2.25f);
                SetFeel(settings, "impact", 8, .21f, .35f, 1.45f);

                var material = BuildMaterial(shader);
                var jetRenderer = SetTile(jets, material, 0);
                jetRenderer.renderMode = ParticleSystemRenderMode.Stretch;
                jetRenderer.lengthScale = 1.32f;
                jetRenderer.velocityScale = .14f;
                SetLifetime(jets, .82f, 1f, .2f, .48f);

                SetTile(bubbles, material, 1).renderMode = ParticleSystemRenderMode.Billboard;
                SetLifetime(bubbles, .65f, 1.06f, .82f, .58f);

                SetTile(sparkles, material, 2).renderMode = ParticleSystemRenderMode.Billboard;
                SetLifetime(sparkles, .78f, 1.05f, .18f, .28f);
                var spin = sparkles.rotationOverLifetime;
                spin.enabled = true;
                spin.z = new ParticleSystem.MinMaxCurve(-2.6f, 2.6f);

                // Cùng material nên Unity xếp theo khoảng cách; ép thứ tự để bong bóng không che tia nước và sao.
                bubbles.GetComponent<ParticleSystemRenderer>().sortingOrder = 0;
                jetRenderer.sortingOrder = 1;
                sparkles.GetComponent<ParticleSystemRenderer>().sortingOrder = 2;

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool saved);
                if (!saved)
                {
                    throw new InvalidOperationException("Unity chưa lưu được CoreFeel. Chưa áp dụng FeelConfig.");
                }
                // Không ghi Undo: Test Runner hoàn tác nhóm Undo đang mở sau khi chạy và trả số cũ về asset.
                settings.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(config);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static ParticleSystem FindParticle(GameObject root, string name)
        {
            var child = root.transform.Find(name);
            if (child == null || !child.TryGetComponent(out ParticleSystem system) ||
                !child.TryGetComponent(out ParticleSystemRenderer _))
            {
                throw new InvalidOperationException("Thiếu hệ hạt CoreFeel/" + name);
            }
            return system;
        }

        private static void SetFeel(SerializedObject config, string name, int count, float lifetime,
            float size, float speed)
        {
            var group = config.FindProperty(name);
            group.FindPropertyRelative("count").intValue = count;
            group.FindPropertyRelative("lifetime").floatValue = lifetime;
            group.FindPropertyRelative("size").floatValue = size;
            group.FindPropertyRelative("speed").floatValue = speed;
        }

        private static ParticleSystemRenderer SetTile(ParticleSystem system, Material material, int tile)
        {
            var sheet = system.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Grid;
            sheet.timeMode = ParticleSystemAnimationTimeMode.Lifetime;
            sheet.animation = ParticleSystemAnimationType.WholeSheet;
            sheet.numTilesX = 2;
            sheet.numTilesY = 2;
            sheet.cycleCount = 1;
            sheet.startFrame = 0f;
            // Điểm giữa ô giữ UV cố định suốt đời hạt.
            sheet.frameOverTime = (tile + .5f) / 4f;
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }

        private static void SetLifetime(ParticleSystem system, float start, float peak, float end,
            float fadeStart)
        {
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.separateAxes = false;
            size.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, start), new Keyframe(.2f, peak), new Keyframe(1f, end)));

            var tint = new Gradient();
            tint.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, fadeStart),
                    new GradientAlphaKey(0f, 1f) });
            var color = system.colorOverLifetime;
            color.enabled = true;
            color.color = tint;
        }

        private static Material BuildMaterial(Shader shader)
        {
            var texture = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGBA32, false);
            try
            {
                var pixels = new Color32[AtlasSize * AtlasSize];
                for (int y = 0; y < TileSize; y++)
                {
                    for (int x = 0; x < TileSize; x++)
                    {
                        var point = new Vector2((x + .5f) / TileSize * 2f - 1f, (y + .5f) / TileSize * 2f - 1f);
                        pixels[(y + TileSize) * AtlasSize + x] = Water(point);
                        pixels[(y + TileSize) * AtlasSize + x + TileSize] = Bubble(point);
                        pixels[y * AtlasSize + x] = Star(point);
                    }
                }
                texture.SetPixels32(pixels);
                texture.Apply();
                byte[] png = texture.EncodeToPNG();
                if (!File.Exists(TexturePath) || !System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(TexturePath), png))
                {
                    File.WriteAllBytes(TexturePath, png);
                    AssetDatabase.ImportAsset(TexturePath, ImportAssetOptions.ForceSynchronousImport);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.maxTextureSize = AtlasSize;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            material.shader = shader;
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
            // Dự án dùng không gian màu Linear: shader nhân 2 × _TintColor nên giá trị phải bằng 0,5 SAU khi đổi sang linear.
            float neutral = PlayerSettings.colorSpace == ColorSpace.Linear ? Mathf.LinearToGammaSpace(.5f) : .5f;
            material.SetColor("_TintColor", new Color(neutral, neutral, neutral, .5f));
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssetIfDirty(material);
            return material;
        }

        private static Color Water(Vector2 p)
        {
            // Đầu tròn, đuôi nhọn, đốm phản sáng lệch sang trái.
            float y = Mathf.Abs((p.y - .05f) / .78f);
            float width = .48f * (1f + p.y * .48f);
            float distance = new Vector2(p.x / width, y).magnitude;
            float edge = Mask(distance, .96f, 1.02f);
            float shine = Ellipse(p, -.14f, .33f, .11f, .20f);
            float shade = Mathf.Lerp(.55f, 1f, Mask(distance, .7f, .96f));
            return Ink(Mathf.Lerp(shade, 1f, shine), edge * Mathf.Lerp(.82f, 1f, shine));
        }

        private static Color Bubble(Vector2 p)
        {
            float radius = p.magnitude;
            float ring = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.64f, .79f, radius));
            float highlight = Mathf.Max(Ellipse(p, -.30f, .40f, .19f, .095f),
                Ellipse(p, -.48f, .27f, .055f, .055f));
            float rim = Mathf.Lerp(.63f, .98f, Mathf.InverseLerp(-.75f, .75f, p.y));
            // Ruột đủ đục và viền sẫm hơn ruột: ruột trong suốt thì trên điện thoại chỉ còn thấy vòng dây mảnh.
            float alpha = Mathf.Max(Mathf.Lerp(.5f, rim, ring), highlight);
            float value = Mathf.Lerp(Mathf.Lerp(.97f, .8f, ring), 1f, highlight);
            return Ink(value, alpha * Mask(radius, .84f, .90f));
        }

        private static Color Star(Vector2 p)
        {
            float arms = Mathf.Sqrt(Mathf.Abs(p.x) / .77f) + Mathf.Sqrt(Mathf.Abs(p.y) / .86f);
            float body = Mask(arms, .95f, 1.04f);
            float center = .23f * Mask(p.magnitude, .06f, .40f);
            return Ink(Mathf.Lerp(.85f, 1f, Mask(arms, .52f, .95f)), Mathf.Max(body, center));
        }

        private static float Ellipse(Vector2 p, float x, float y, float width, float height)
        {
            return Mask(new Vector2((p.x - x) / width, (p.y - y) / height).magnitude, .65f, 1f);
        }

        private static float Mask(float distance, float inside, float outside)
        {
            return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inside, outside, distance));
        }

        private static Color Ink(float value, float alpha)
        {
            return new Color(value, value, value, Mathf.Clamp01(alpha));
        }
    }
}
