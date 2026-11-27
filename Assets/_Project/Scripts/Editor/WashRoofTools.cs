using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using static SqueakyLane.EditorTools.EditorAssets;

namespace SqueakyLane.EditorTools
{
    internal static class WashRoofTools
    {
        private const string Art = "Assets/_Project/Art/Mechanics/WashRoof";
        private const string PrefabFolder = "Assets/_Project/Prefabs/Mechanics/Toy";
        private const string PrefabPath = PrefabFolder + "/WashRoof_0.prefab";
        private const string CatalogPath = "Assets/_Project/Config/MechanicCatalog.asset";
        private const string BubblePath = "Assets/_Project/Art/VFX/Materials/M_Bubble.mat";
        private const string PreviewPath = "Logs/023-washroof/preview.png";
        private const float RoofEdge = .49f;
        private const float RoofTop = .936f;
        private const float PostOffset = .45f;
        private const float PostRadius = .045f;
        private const float FadedAlpha = .25f;
        private const int RoofSamples = 64;
        private const int PaletteWidth = 128;
        private const int PaletteRows = 8;
        private const int TriangleLimit = 2500;

        // Hàng đầu của atlas dành cho sọc mái, mỗi hàng còn lại cho một màu phẳng.
        private enum Ink { Stripe, Aqua, Glint, Purple, Pink, Post, Floor, Wet }
        private static readonly Vector3[] Doors = { Vector3.forward, Vector3.back, Vector3.right, Vector3.left };
        private static readonly string[] DoorNames = { "N", "S", "E", "W" };

        [MenuItem("Tools/Squeaky Lane/023 VFX/Create Wash Roof")]
        public static void CreateWashRoof()
        {
            RequireEditMode();
            var catalog = RequireAsset<MechanicCatalog>(CatalogPath);
            var bubbles = RequireAsset<Material>(BubblePath);
            using var serializedCatalog = new SerializedObject(catalog);
            FindWashEntry(serializedCatalog).Dispose();
            EnsureFolder(Art);
            EnsureFolder(PrefabFolder);

            var atlas = SavePalette();
            var solid = SaveMaterial("M_WashRoof", "SqueakyLane/Toy Lit", atlas);
            var faded = SaveMaterial("M_WashRoof_Faded", "Standard", atlas);
            var roof = SaveMesh(BuildRoof());
            var baseMesh = SaveMesh(BuildBase());
            var idleBubbles = SaveIdleBubble(bubbles);

            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("WashRoof_0");
                SceneManager.MoveGameObjectToScene(root, scene);
                BuildPrefab(root, roof, baseMesh, solid, faded, bubbles, idleBubbles);
                ValidatePrefab(root);

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                if (!SameHierarchy(prefab, root))
                {
                    if (prefab == null)
                    {
                        RequireFreePath(PrefabPath);
                    }
                    prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                }
                if (prefab == null)
                {
                    throw new InvalidOperationException("Không lưu được " + PrefabPath);
                }
                ValidatePrefab(prefab);
                RenderPreview(prefab);

                // Đọc mục mới nhất sau khi asset import, chỉ đổi đúng tham chiếu WashStation/0.
                serializedCatalog.Update();
                using var entry = FindWashEntry(serializedCatalog);
                if (entry.objectReferenceValue != prefab)
                {
                    entry.objectReferenceValue = prefab;
                    // Không ghi vào Undo: nếu không, lần hoàn tác sau đó (kể cả của bộ test) trả catalog về trạm cũ.
                    serializedCatalog.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(catalog);
                    AssetDatabase.SaveAssetIfDirty(catalog);
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
            Debug.Log("Đã tạo mái trạm rửa và ảnh " + PreviewPath);
        }

        private static SerializedProperty FindWashEntry(SerializedObject catalog)
        {
            var entries = catalog.FindProperty("entries");
            SerializedProperty found = null;
            for (int i = 0; i < entries.arraySize; i++)
            {
                var item = entries.GetArrayElementAtIndex(i);
                if (item.FindPropertyRelative("kind").intValue != (int)MechanicKind.WashStation ||
                    item.FindPropertyRelative("variant").intValue != 0)
                {
                    continue;
                }
                if (found != null)
                {
                    throw new InvalidOperationException("MechanicCatalog trùng WashStation/0.");
                }
                found = item.FindPropertyRelative("prefab");
            }
            return found ?? throw new InvalidOperationException("MechanicCatalog thiếu WashStation/0.");
        }

        private static void BuildPrefab(GameObject root, Mesh roof, Mesh baseMesh, Material solid, Material faded, Material bubbles,
            Material idleBubbles)
        {
            root.AddComponent<MechanicView>().Configure(MechanicKind.WashStation);
            root.AddComponent<WashStationView>();
            var canopy = AddMesh(Child(root.transform, "Canopy and Curtains"), roof, solid);
            AddMesh(Child(root.transform, "Posts and Wet Floor"), baseMesh, solid);
            root.AddComponent<MechanicOcclusion>().Configure(canopy, new[] { solid }, new[] { faded });

            var idle = Child(root.transform, "Idle Bubbles");
            idle.transform.SetLocalPositionAndRotation(new Vector3(0, .98f, 0), Quaternion.LookRotation(Vector3.up, Vector3.forward));
            AddBubbles(idle, idleBubbles, true, 23001);
            for (int i = 0; i < Doors.Length; i++)
            {
                Vector3 direction = Doors[i];
                var door = Child(root.transform, "Spray " + DoorNames[i]);
                door.transform.SetLocalPositionAndRotation(direction * .44f + Vector3.up * .60f,
                    Quaternion.LookRotation(direction + Vector3.up * .32f));
                AddBubbles(door, bubbles, false, (uint)(23002 + i));
            }
        }

        private static void AddBubbles(GameObject emitter, Material material, bool idle, uint seed)
        {
            var particles = emitter.AddComponent<ParticleSystem>();
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            particles.useAutoRandomSeed = false;
            particles.randomSeed = seed;

            var main = particles.main;
            main.duration = idle ? 2f : .9f;
            main.loop = idle;
            main.playOnAwake = idle;
            main.simulationSpace = idle ? ParticleSystemSimulationSpace.Local : ParticleSystemSimulationSpace.World;
            main.maxParticles = 14;
            main.startLifetime = idle ? new ParticleSystem.MinMaxCurve(1.2f, 1.8f) : new ParticleSystem.MinMaxCurve(.38f, .65f);
            main.startSize = idle ? new ParticleSystem.MinMaxCurve(.15f, .28f) : new ParticleSystem.MinMaxCurve(.055f, .13f);
            main.startSpeed = idle ? new ParticleSystem.MinMaxCurve(.28f, .46f) : new ParticleSystem.MinMaxCurve(.65f, 1.15f);
            main.startColor = (Color)new Color32(200, 247, 255, 244);

            var emission = particles.emission;
            emission.rateOverTime = idle ? 6f : 18f;
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = idle ? 24f : 15f;
            shape.radius = idle ? .12f : .10f;

            var lifetime = particles.colorOverLifetime;
            lifetime.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(.15f, 0), new GradientAlphaKey(1, .16f), new GradientAlphaKey(.65f, .65f), new GradientAlphaKey(0, 1) });
            lifetime.color = fade;

            var renderer = emitter.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = material;
            DisableShadows(renderer);
        }

        private static Mesh BuildRoof()
        {
            var mesh = new Geometry();
            int first = AddRoofRing(mesh, RoofEdge, .06f, .752f, true);
            int previous = first;
            foreach (var profile in new[]
            {
                new Vector3(.49f, .06f, .795f), new Vector3(.479f, .07f, .841f),
                new Vector3(.442f, .09f, .886f), new Vector3(.385f, .11f, .921f),
                new Vector3(.30f, .10f, RoofTop)
            })
            {
                int next = AddRoofRing(mesh, profile.x, profile.y, profile.z, false);
                mesh.JoinRings(previous, next, RoofSamples);
                previous = next;
            }
            mesh.CapRing(first, RoofSamples, new Vector3(0, .752f, 0), StripeUv(0), false);
            mesh.CapRing(previous, RoofSamples, new Vector3(0, RoofTop, 0), StripeUv(0), true);

            foreach (Vector3 outward in Doors)
            {
                Vector3 across = Vector3.Cross(Vector3.up, outward);
                for (int i = -3; i <= 3; i++)
                {
                    float bottom = .625f + .015f * (Mathf.Abs(i) % 2);
                    Vector3 center = outward * .461f + across * (i * .102f) + Vector3.up * ((.774f + bottom) * .5f);
                    var size = new Vector3(.019f, .774f - bottom, .019f) + Abs(across) * .059f;
                    mesh.Box(center, size, Uv(i % 2 == 0 ? Ink.Purple : Ink.Pink));
                }
            }

            // Ba bong bóng nổi thấp. Chấm sáng lệch tâm giúp đọc biểu tượng ở góc camera chơi.
            AddBadgeBubble(mesh, new Vector2(-.058f, -.035f), .111f, .049f);
            AddBadgeBubble(mesh, new Vector2(.113f, .033f), .067f, .039f);
            AddBadgeBubble(mesh, new Vector2(.004f, .117f), .043f, .031f);
            return mesh.ToMesh("WashRoof_Canopy");
        }

        private static int AddRoofRing(Geometry mesh, float edge, float corner, float y, bool scalloped)
        {
            int start = mesh.VertexCount;
            int sideSamples = RoofSamples / Doors.Length;
            for (int i = 0; i < RoofSamples; i++)
            {
                float t = (i % sideSamples) / (float)sideSamples;
                float along = Mathf.Lerp(-edge, edge, t);
                Vector2 point = (i / sideSamples) switch
                {
                    0 => new Vector2(along, -edge),
                    1 => new Vector2(edge, along),
                    2 => new Vector2(-along, edge),
                    _ => new Vector2(-edge, -along)
                };
                float inner = edge - corner;
                var cornerCenter = new Vector2(Mathf.Clamp(point.x, -inner, inner), Mathf.Clamp(point.y, -inner, inner));
                point = cornerCenter + (point - cornerCenter).normalized * corner;
                float hem = scalloped ? .009f * Mathf.Cos(t * 8f * Mathf.PI) : 0;
                mesh.Vertex(new Vector3(point.x, y + hem, point.y), StripeUv(point.x));
            }
            return start;
        }

        private static void AddBadgeBubble(Geometry mesh, Vector2 center, float radius, float height)
        {
            const int segments = 16;
            int previous = mesh.RoundRing(new Vector3(center.x, RoofTop, center.y), radius, segments, Uv(Ink.Aqua));
            for (int i = 1; i <= 3; i++)
            {
                float angle = i * Mathf.PI / 8f;
                int next = mesh.RoundRing(new Vector3(center.x, RoofTop + height * Mathf.Sin(angle), center.y),
                    radius * Mathf.Cos(angle), segments, Uv(Ink.Aqua));
                mesh.JoinRings(previous, next, segments);
                previous = next;
            }
            mesh.CapRing(previous, segments, new Vector3(center.x, RoofTop + height, center.y), Uv(Ink.Aqua), true);

            Vector3 glint = new Vector3(center.x - radius * .30f, RoofTop + height * .945f, center.y + radius * .20f);
            int ring = mesh.RoundRing(glint, radius * .22f, 10, Uv(Ink.Glint));
            mesh.CapRing(ring, 10, glint + Vector3.up * .007f, Uv(Ink.Glint), true);
        }

        private static Mesh BuildBase()
        {
            var mesh = new Geometry();
            mesh.Box(new Vector3(0, .006f, 0), new Vector3(.96f, .012f, .96f), Uv(Ink.Floor));
            mesh.Box(new Vector3(0, .013f, 0), new Vector3(.89f, .002f, .89f), Uv(Ink.Wet));
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    const int segments = 12;
                    var center = new Vector3(x * PostOffset, 0, z * PostOffset);
                    int bottom = mesh.RoundRing(center, PostRadius, segments, Uv(Ink.Post));
                    int top = mesh.RoundRing(center + Vector3.up * .79f, PostRadius, segments, Uv(Ink.Post));
                    mesh.JoinRings(bottom, top, segments);
                    mesh.CapRing(bottom, segments, center, Uv(Ink.Post), false);
                    mesh.CapRing(top, segments, center + Vector3.up * .79f, Uv(Ink.Post), true);
                }
            }
            return mesh.ToMesh("WashRoof_Base");
        }

        private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        private static Vector2 Uv(Ink ink) => new Vector2(.5f, ((int)ink + .5f) / PaletteRows);
        private static Vector2 StripeUv(float x) =>
            new Vector2(Mathf.InverseLerp(-RoofEdge, RoofEdge, x), Uv(Ink.Stripe).y);

        private static Texture2D SavePalette()
        {
            const string name = "WashRoof_Palette";
            string path = Art + "/" + name + ".asset";
            var teal = new Color32(53, 198, 192, 255);
            var cream = new Color32(255, 240, 210, 255);
            var swatches = new[]
            {
                teal, new Color32(95, 216, 240, 255), new Color32(221, 254, 255, 255),
                new Color32(145, 77, 255, 255), new Color32(255, 147, 205, 255),
                new Color32(44, 150, 160, 255), new Color32(127, 200, 220, 255),
                new Color32(176, 228, 241, 255)
            };
            var pixels = new Color32[PaletteWidth * PaletteRows];
            for (int y = 0; y < PaletteRows; y++)
            {
                for (int x = 0; x < PaletteWidth; x++)
                {
                    pixels[y * PaletteWidth + x] = y == 0 && (x / 12) % 2 == 1 ? cream : swatches[y];
                }
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                RequireFreePath(path);
                texture = new Texture2D(PaletteWidth, PaletteRows, TextureFormat.RGBA32, false) { name = name };
                ConfigurePalette(texture, pixels);
                AssetDatabase.CreateAsset(texture, path);
            }
            else if (texture.width != PaletteWidth || texture.height != PaletteRows ||
                texture.format != TextureFormat.RGBA32 || texture.mipmapCount != 1 || texture.filterMode != FilterMode.Point ||
                texture.wrapMode != TextureWrapMode.Clamp || !texture.GetPixels32().SequenceEqual(pixels))
            {
                if (!texture.Reinitialize(PaletteWidth, PaletteRows, TextureFormat.RGBA32, false))
                {
                    throw new InvalidOperationException("Không cập nhật được " + path);
                }
                ConfigurePalette(texture, pixels);
                SaveDirty(texture);
            }
            return texture;
        }

        private static void ConfigurePalette(Texture2D texture, Color32[] pixels)
        {
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }

        // Bong bóng đứng yên phải đọc được trên điện thoại: viền xanh đậm, lòng đặc hơn bong bóng phun (M_Bubble chỉ là viền mảnh).
        private static Material SaveIdleBubble(Material source)
        {
            const string name = "WashRoof_Bubble";
            const int size = 64;
            string path = Art + "/" + name + ".asset";
            var rim = new Color32(35, 140, 205, 255);
            var fill = new Color32(185, 238, 255, 215);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var point = new Vector2((x + .5f) / size * 2 - 1, (y + .5f) / size * 2 - 1);
                    float distance = point.magnitude;
                    Color color = Color.Lerp(fill, rim, Mathf.InverseLerp(.66f, .76f, distance));
                    float glint = Vector2.Distance(point, new Vector2(-.34f, .36f));
                    color = Color.Lerp(color, Color.white, Mathf.InverseLerp(.26f, .18f, glint));
                    color.a *= Mathf.InverseLerp(.96f, .88f, distance);
                    pixels[y * size + x] = color;
                }
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                RequireFreePath(path);
                texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = name, wrapMode = TextureWrapMode.Clamp };
                texture.SetPixels32(pixels);
                texture.Apply(false);
                AssetDatabase.CreateAsset(texture, path);
            }
            else if (!texture.GetPixels32().SequenceEqual(pixels))
            {
                texture.SetPixels32(pixels);
                texture.Apply(false);
                SaveDirty(texture);
            }
            var candidate = new Material(source) { name = "M_WashRoof_Bubble", mainTexture = texture };
            return SaveGeneratedAsset(candidate, Art + "/M_WashRoof_Bubble.mat",
                (saved, fresh) => EditorJsonUtility.ToJson(saved) == EditorJsonUtility.ToJson(fresh));
        }

        private static Material SaveMaterial(string name, string shaderName, Texture2D atlas)
        {
            var shader = Shader.Find(shaderName);
            if (shader == null)
            {
                throw new InvalidOperationException("Thiếu shader " + shaderName);
            }
            var candidate = new Material(shader) { name = name, mainTexture = atlas };
            if (shaderName == "Standard")
            {
                candidate.color = new Color(1, 1, 1, FadedAlpha);
                candidate.SetFloat("_Mode", 2);
                candidate.SetFloat("_Glossiness", .14f);
                candidate.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                candidate.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                candidate.SetInt("_ZWrite", 0);
                candidate.SetOverrideTag("RenderType", "Transparent");
                candidate.EnableKeyword("_ALPHABLEND_ON");
                candidate.renderQueue = (int)RenderQueue.Transparent;
            }
            return SaveGeneratedAsset(candidate, Art + "/" + name + ".mat",
                (saved, fresh) => EditorJsonUtility.ToJson(saved) == EditorJsonUtility.ToJson(fresh));
        }

        private static Mesh SaveMesh(Mesh mesh)
        {
            return SaveGeneratedAsset(mesh, Art + "/" + mesh.name + ".asset",
                (saved, fresh) => saved.subMeshCount == 1 && saved.vertices.SequenceEqual(fresh.vertices) &&
                    saved.normals.SequenceEqual(fresh.normals) && saved.uv.SequenceEqual(fresh.uv) &&
                    saved.GetIndices(0).SequenceEqual(fresh.GetIndices(0)));
        }

        private static T SaveGeneratedAsset<T>(T fresh, string path, Func<T, T, bool> same) where T : Object
        {
            try
            {
                var saved = AssetDatabase.LoadAssetAtPath<T>(path);
                if (saved == null)
                {
                    RequireFreePath(path);
                    AssetDatabase.CreateAsset(fresh, path);
                    return fresh;
                }
                if (!same(saved, fresh))
                {
                    EditorUtility.CopySerialized(fresh, saved);
                    SaveDirty(saved);
                }
                return saved;
            }
            finally
            {
                if (!EditorUtility.IsPersistent(fresh))
                {
                    Object.DestroyImmediate(fresh);
                }
            }
        }

        private static void SaveDirty(Object asset)
        {
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }

        private static bool SameHierarchy(GameObject saved, GameObject fresh)
        {
            if (saved == null || saved.name != fresh.name || saved.activeSelf != fresh.activeSelf ||
                saved.layer != fresh.layer || saved.tag != fresh.tag || saved.transform.childCount != fresh.transform.childCount)
            {
                return false;
            }
            var oldParts = saved.GetComponents<Component>();
            var newParts = fresh.GetComponents<Component>();
            if (oldParts.Length != newParts.Length)
            {
                return false;
            }
            for (int i = 0; i < oldParts.Length; i++)
            {
                if (oldParts[i] == null || oldParts[i].GetType() != newParts[i].GetType() ||
                    !SameComponent(oldParts[i], newParts[i]))
                {
                    return false;
                }
            }
            for (int i = 0; i < saved.transform.childCount; i++)
            {
                if (!SameHierarchy(saved.transform.GetChild(i).gameObject, fresh.transform.GetChild(i).gameObject))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool SameComponent(Component saved, Component fresh)
        {
            if (saved is Transform oldTransform && fresh is Transform newTransform)
            {
                return oldTransform.localPosition == newTransform.localPosition &&
                    oldTransform.localRotation == newTransform.localRotation && oldTransform.localScale == newTransform.localScale;
            }

            using var oldData = new SerializedObject(saved);
            using var newData = new SerializedObject(fresh);
            using var field = newData.GetIterator();
            bool enterChildren = true;
            while (field.Next(enterChildren))
            {
                enterChildren = false;
                switch (field.name)
                {
                    case "m_GameObject":
                    case "m_CorrespondingSourceObject":
                    case "m_PrefabInstance":
                    case "m_PrefabAsset":
                        continue;
                }
                using var oldField = oldData.FindProperty(field.propertyPath);
                if (oldField == null)
                {
                    return false;
                }
                if (fresh is MechanicOcclusion && field.name == "target")
                {
                    var canopy = saved.transform.Find("Canopy and Curtains");
                    if (canopy == null || oldField.objectReferenceValue != canopy.GetComponent<MeshRenderer>())
                    {
                        return false;
                    }
                }
                else if (!SerializedProperty.DataEquals(oldField, field))
                {
                    return false;
                }
            }
            return true;
        }

        private static void ValidatePrefab(GameObject root)
        {
            var occlusion = root.GetComponent<MechanicOcclusion>();
            int triangles = root.GetComponentsInChildren<MeshFilter>().Sum(filter => (int)filter.sharedMesh.GetIndexCount(0) / 3);
            if (!MechanicView.Usable(root, MechanicKind.WashStation) || occlusion == null || !occlusion.IsConfigured ||
                root.GetComponent<WashStationView>() == null || triangles > TriangleLimit)
            {
                throw new InvalidOperationException($"Prefab mái trạm rửa không hợp lệ ({triangles} tam giác).");
            }
        }

        private static void RenderPreview(GameObject prefab)
        {
            var preview = new PreviewRenderUtility();
            var boardMaterial = new Material(Shader.Find("Standard")) { color = new Color32(82, 104, 130, 255) };
            var tileMaterial = new Material(boardMaterial) { color = new Color32(113, 137, 159, 255) };
            var carMaterial = new Material(boardMaterial) { color = new Color32(247, 142, 62, 255) };
            try
            {
                var instance = preview.InstantiatePrefabInScene(prefab);
                AddPreviewBox(preview, "Board", new Vector3(.50f, -.05f, -.20f), new Vector3(2.10f, .10f, 2.62f), boardMaterial);
                AddPreviewBox(preview, "Empty tile", new Vector3(1.01f, .003f, 0), new Vector3(.96f, .006f, .96f), tileMaterial);
                AddPreviewBox(preview, "Car entering", new Vector3(0, .35f, -.50f), new Vector3(.78f, .70f, 1.9f), carMaterial);

                preview.ambientColor = new Color32(182, 193, 211, 255);
                preview.lights[0].intensity = 1;
                preview.lights[0].shadows = LightShadows.None;
                preview.lights[0].transform.rotation = Quaternion.Euler(48, -35, 0);
                preview.lights[1].enabled = false;
                var camera = preview.camera;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(44, 56, 77, 255);
                camera.orthographic = true;
                camera.orthographicSize = 1.48f;
                camera.renderingPath = RenderingPath.Forward;
                camera.allowHDR = false;
                var rotation = Quaternion.Euler(58, 0, 0);
                camera.transform.SetPositionAndRotation(new Vector3(.50f, .23f, -.23f) + rotation * Vector3.back * 8, rotation);

                preview.BeginStaticPreview(new Rect(0, 0, 1000, 800));
                instance.transform.Find("Idle Bubbles").GetComponent<ParticleSystem>().Simulate(1.35f, false, true, true);
                preview.Render();
                var image = preview.EndStaticPreview();
                if (image == null)
                {
                    throw new InvalidOperationException("Không chụp được ảnh mái trạm rửa.");
                }
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(PreviewPath));
                    byte[] png = image.EncodeToPNG();
                    if (!File.Exists(PreviewPath) || !File.ReadAllBytes(PreviewPath).SequenceEqual(png))
                    {
                        File.WriteAllBytes(PreviewPath, png);
                    }
                }
                finally
                {
                    Object.DestroyImmediate(image);
                }
            }
            finally
            {
                preview.Cleanup();
                Object.DestroyImmediate(carMaterial);
                Object.DestroyImmediate(tileMaterial);
                Object.DestroyImmediate(boardMaterial);
            }
        }

        private static void AddPreviewBox(PreviewRenderUtility preview, string name, Vector3 center, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            preview.AddSingleGO(box);
            box.transform.localPosition = center;
            box.transform.localScale = size;
            var renderer = box.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            DisableShadows(renderer);
        }

        private static GameObject Child(Transform parent, string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child;
        }

        private static MeshRenderer AddMesh(GameObject child, Mesh mesh, Material material)
        {
            child.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            DisableShadows(renderer);
            return renderer;
        }

        private static void DisableShadows(Renderer renderer)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        private sealed class Geometry
        {
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<Vector2> uv = new List<Vector2>();
            private readonly List<int> indices = new List<int>();

            public int VertexCount => vertices.Count;

            public int Vertex(Vector3 position, Vector2 colorUv)
            {
                int index = VertexCount;
                vertices.Add(position);
                uv.Add(colorUv);
                return index;
            }

            public void JoinRings(int bottom, int top, int count)
            {
                for (int i = 0; i < count; i++)
                {
                    int next = (i + 1) % count;
                    Quad(bottom + i, top + i, top + next, bottom + next);
                }
            }

            public int RoundRing(Vector3 center, float radius, int count, Vector2 colorUv)
            {
                int start = VertexCount;
                for (int i = 0; i < count; i++)
                {
                    float angle = i * 2f * Mathf.PI / count;
                    Vertex(center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius, colorUv);
                }
                return start;
            }

            public void CapRing(int start, int count, Vector3 center, Vector2 colorUv, bool top)
            {
                int middle = Vertex(center, colorUv);
                for (int i = 0; i < count; i++)
                {
                    int a = start + i;
                    int b = start + (i + 1) % count;
                    if (top)
                    {
                        Triangle(middle, b, a);
                    }
                    else
                    {
                        Triangle(middle, a, b);
                    }
                }
            }

            public void Box(Vector3 center, Vector3 size, Vector2 colorUv)
            {
                Vector3 x = Vector3.right * (size.x * .5f);
                Vector3 y = Vector3.up * (size.y * .5f);
                Vector3 z = Vector3.forward * (size.z * .5f);
                Face(center - z, y, x);
                Face(center + z, x, y);
                Face(center - x, z, y);
                Face(center + x, y, z);
                Face(center - y, x, z);
                Face(center + y, z, x);

                void Face(Vector3 origin, Vector3 a, Vector3 b)
                {
                    int first = Vertex(origin - a - b, colorUv);
                    Vertex(origin + a - b, colorUv);
                    Vertex(origin + a + b, colorUv);
                    Vertex(origin - a + b, colorUv);
                    Quad(first, first + 1, first + 2, first + 3);
                }
            }

            private void Quad(int a, int b, int c, int d)
            {
                Triangle(a, b, c);
                Triangle(a, c, d);
            }

            private void Triangle(int a, int b, int c)
            {
                indices.Add(a);
                indices.Add(b);
                indices.Add(c);
            }

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(indices, 0);
                mesh.RecalculateNormals();
                return mesh;
            }
        }
    }
}
