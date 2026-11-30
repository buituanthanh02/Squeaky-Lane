using System;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 030: đổi khung, nền và ruy băng của một bảng theo độ khó (xanh, đỏ, tím) và hiện huy hiệu đầu lâu.
    // Bố cục nằm trong scene (menu '030 UI/Apply Dialog Frames'); mảng hình xếp theo Thường, Khó, Siêu khó.
    public sealed class DialogSkin : MonoBehaviour
    {
        [Serializable]
        public struct Layer
        {
            public Image target;
            public Sprite[] sprites;
        }

        [SerializeField, Tooltip("Từng lớp hình của bảng và ba biến thể màu.")] private Layer[] layers = Array.Empty<Layer>();
        [SerializeField, Tooltip("Huy hiệu trên ruy băng; trống thì không có.")] private Image badge = null;
        [SerializeField, Tooltip("Huy hiệu: Khó, Siêu khó.")] private Sprite[] badges = Array.Empty<Sprite>();

        public void Apply(LevelDifficulty difficulty)
        {
            int index = (int)difficulty;
            foreach (var layer in layers)
            {
                if (layer.target != null && layer.sprites != null && index >= 0 && index < layer.sprites.Length
                    && layer.sprites[index] != null)
                {
                    layer.target.sprite = layer.sprites[index];
                }
            }

            if (badge == null) { return; }
            int slot = index - 1;
            bool show = slot >= 0 && slot < badges.Length && badges[slot] != null;
            badge.enabled = show;
            if (show) { badge.sprite = badges[slot]; }
        }
    }
}
