using System;
using UnityEngine;

namespace SqueakyLane.Game
{
    public enum MechanicKind { Surface, ColorGate, WaterGate, Mud, Cone, Turntable, TrafficLight, Pylon, Portal, WashStation, WashGate }

    [CreateAssetMenu(menuName = "Squeaky Lane/Mechanic Catalog")]
    public sealed class MechanicCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public MechanicKind kind;
            [Min(0)] public int variant;
            public GameObject prefab;
        }

        [Serializable]
        public sealed class Design
        {
            [Header("Bãi: mặt trên giữ Y=-0.01 để khớp xe 010")]
            [Min(.005f)] public float lineWidth = .03f;
            [Min(.01f)] public float curbHeight = .15f, curbWidth = .18f;
            [Min(.001f)] public float surfaceThickness = .14f, overlayLift = .002f;
            [Header("Trụ xoay: chỗ đặt nhãn; cổng dịch chuyển: màu từng cặp")]
            [Min(.01f)] public float pylonDiscHeight = .035f, pylonEntryOffset = .5f, pylonLabelHeight = .34f;
            [Min(.1f)] public float pylonDoorHeight = .3f;
            public Color[] portalColors = { new Color32(0, 229, 255, 255), new Color32(198, 255, 0, 255), Color.white };
            [Header("Chống che xe")]
            public bool fadeOccluders = true;
            [Min(0)] public float occlusionPadding = .03f;
        }

        [SerializeField, Tooltip("Loại + biến thể → prefab. Cổng màu dùng chỉ số TileColor; portal dùng chỉ số cặp.")]
        private Entry[] entries = Array.Empty<Entry>();
        [SerializeField, Tooltip("Số đo mặt bãi và nhãn lúc chạy; không thay đổi lúc Play.")]
        private Design design = new Design();
        public Design Settings => design;
        public GameObject Prefab(MechanicKind kind, int variant = 0)
        {
            foreach (var entry in entries)
            {
                if (entry != null && entry.kind == kind && entry.variant == variant)
                {
                    return entry.prefab;
                }
            }
            return null;
        }

        private void OnValidate()
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] == null) { continue; }
                for (int j = 0; j < i; j++)
                {
                    if (entries[j] != null && entries[i].kind == entries[j].kind && entries[i].variant == entries[j].variant)
                    {
                        Debug.LogError("MechanicCatalog trùng loại/biến thể: " + entries[i].kind + "/" + entries[i].variant, this);
                    }
                }
            }
            if (design.portalColors == null || design.portalColors.Length < 3)
            {
                Debug.LogError("MechanicCatalog cần ít nhất ba màu portal.", this);
            }
        }
    }
}
