using System;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Game
{
    [CreateAssetMenu(menuName = "Squeaky Lane/Car Catalog")]
    public sealed class CarCatalog : ScriptableObject
    {
        // 029: ô kính chắn gió của một dáng xe, đo trong không gian gốc prefab (đầu xe là +x, bên phải là +z).
        [Serializable]
        public struct Windshield
        {
            [Tooltip("Điểm giữa mép trên và mép dưới vùng đặt mắt.")] public Vector3 top, bottom;
            [Tooltip("Nửa bề ngang ở mép trên và mép dưới.")] public float topHalf, bottomHalf;
            [Tooltip("Màu mí (màu sơn quanh kính).")] public Color lid;
            public bool IsSet => topHalf > 0 && bottomHalf > 0 && (bottom - top).sqrMagnitude > 0;
        }

        [Serializable]
        public sealed class Entry
        {
            public TileColor color;
            public GameObject carPrefab;
            public GameObject truckPrefab;
            public Material material;
            [Tooltip("036: material riêng của xe tải (dải màu của xe tải dựng bằng menu 036 Art/Build Toy Truck); trống thì dùng Material.")]
            public Material truckMaterial;
            [Header("029 — Mắt trên kính (lưới dựng bằng menu 029 Art/Apply Car Eyes)")]
            public Windshield carGlass;
            public Windshield truckGlass;
            public Mesh carEyes;
            public Mesh truckEyes;

            public Mesh Eyes(bool truck) => truck ? truckEyes : carEyes;
            public Color Lid(bool truck) => truck ? truckGlass.lid : carGlass.lid;
            public Material MaterialFor(bool truck) => truck && truckMaterial != null ? truckMaterial : material;
        }

        [SerializeField, Tooltip("Mỗi màu một dòng; hai prefab cùng dùng material/colormap của màu đó.")]
        private Entry[] entries = Array.Empty<Entry>();

        public Entry Find(TileColor color)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] != null && entries[i].color == color)
                {
                    return entries[i];
                }
            }
            return null;
        }

        public GameObject Prefab(TileColor color, bool truck)
        {
            var entry = Find(color);
            return entry == null ? null : truck ? entry.truckPrefab : entry.carPrefab;
        }

        private void OnValidate()
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] == null)
                {
                    continue;
                }
                if (entries[i].color == TileColor.Water)
                {
                    Debug.LogError("CarCatalog: water chỉ dùng cho cổng, không phải màu xe.", this);
                }
                for (int j = 0; j < i; j++)
                {
                    if (entries[j] != null && entries[j].color == entries[i].color)
                    {
                        Debug.LogError("CarCatalog trùng màu " + entries[i].color, this);
                    }
                }
            }
        }
    }
}
