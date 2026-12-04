using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: mọi chỗ đổi hình theo độ khó — nút màn ở trang chủ, ô tên màn lúc chơi,
    // ô trong trang Chọn màn và băng chữ "Màn khó" lúc vào màn. Mảng hình xếp theo Thường, Khó, Siêu khó.
    public sealed class DifficultyView : MonoBehaviour
    {
        [Header("Nút màn ở trang chủ (nút duy nhất để vào màn)")]
        [SerializeField, FormerlySerializedAs("tray")] private Image homeButton = null;
        [SerializeField, FormerlySerializedAs("traySprites")] private Sprite[] homeSprites = Array.Empty<Sprite>();
        [SerializeField, FormerlySerializedAs("trayLevel")] private TMP_Text homeLevel = null;
        [SerializeField, FormerlySerializedAs("trayName")] private TMP_Text homeName = null;
        [SerializeField, FormerlySerializedAs("trayBadge")] private Image homeBadge = null;
        [SerializeField, Min(0), Tooltip("Màn thường không có dòng độ khó: số màn hạ xuống bấy nhiêu để nằm giữa nút.")] private float normalLevelDrop = 30;
        [SerializeField, Tooltip("Huy hiệu: Khó, Siêu khó.")] private Sprite[] badges = Array.Empty<Sprite>();
        [Header("Ô tên màn lúc chơi")]
        [SerializeField] private Image hudPlate = null;
        [SerializeField] private Sprite[] hudSprites = Array.Empty<Sprite>();
        [Header("Trang Chọn màn (để trống ô Thường thì giữ hình của prefab)")]
        [SerializeField] private Sprite[] cellSprites = Array.Empty<Sprite>();
        [Header("Cảnh báo khi vào màn: nền tối đổi màu, tia xoay, khiên, đầu lâu, vương miện, chữ to")]
        [SerializeField] private CanvasGroup splash = null;
        [SerializeField] private Image splashRibbon = null, splashBadge = null;
        [SerializeField, Tooltip("Khiên: Khó, Siêu khó.")] private Sprite[] ribbons = Array.Empty<Sprite>();
        [SerializeField] private TMP_Text splashText = null;
        [SerializeField] private RectTransform splashCard = null;
        [SerializeField, Min(.2f)] private float splashSeconds = 1.5f;
        [SerializeField, Tooltip("040: đầu lâu trên khiên: Khó, Siêu khó.")] private Sprite[] skulls = Array.Empty<Sprite>();
        [SerializeField] private Image splashDim = null, splashGlow = null, splashCrown = null;
        [SerializeField] private RectTransform splashRays = null;
        [SerializeField, Tooltip("040: màu phủ cả màn: Khó, Siêu khó.")]
        private Color[] dimColors = { new Color(.30f, .02f, .05f, .8f), new Color(.15f, .02f, .27f, .82f) };
        [SerializeField, Tooltip("040: màu quầng sáng sau khiên: Khó, Siêu khó.")]
        private Color[] glowColors = { new Color(1f, .55f, .1f, .9f), new Color(1f, .35f, .85f, .9f) };
        [SerializeField, Tooltip("040: tia sau khiên quay bao nhiêu độ mỗi giây.")] private float raysDegreesPerSecond = 40;

        private float splashLeft;
        private Vector2? homeLevelPlace;

        public bool SplashPlaying => splashLeft > 0;

        public static string Name(LevelDifficulty difficulty) =>
            difficulty == LevelDifficulty.Super ? "SIÊU KHÓ" : difficulty == LevelDifficulty.Hard ? "KHÓ" : "";

        private void Awake()
        {
            StopSplash();
        }

        public string NumberPrefix { get; set; } = "";

        public void ShowHome(int levelNumber, LevelDifficulty difficulty)
        {
            Swap(homeButton, homeSprites, (int)difficulty);
            if (homeLevel != null)
            {
                // Chỗ đặt trong scene là chỗ của màn Khó (hai dòng); nhớ một lần rồi chỉ hạ khi là màn thường.
                homeLevelPlace = homeLevelPlace ?? homeLevel.rectTransform.anchoredPosition;
                var drop = difficulty == LevelDifficulty.Normal ? new Vector2(0, normalLevelDrop) : Vector2.zero;
                homeLevel.rectTransform.anchoredPosition = homeLevelPlace.Value - drop;
                homeLevel.text = "MÀN " + NumberPrefix + levelNumber;
            }

            if (homeName != null)
            {
                homeName.text = Name(difficulty);
            }

            Badge(homeBadge, difficulty);
        }

        public void ShowHud(LevelDifficulty difficulty) => Swap(hudPlate, hudSprites, (int)difficulty);

        // null = giữ hình mặc định của ô.
        public Sprite Cell(LevelDifficulty difficulty)
        {
            int index = (int)difficulty;
            return index > 0 && index < cellSprites.Length ? cellSprites[index] : null;
        }

        public void PlaySplash(LevelDifficulty difficulty)
        {
            if (splash == null || difficulty == LevelDifficulty.Normal)
            {
                StopSplash();
                return;
            }

            Swap(splashRibbon, ribbons, (int)difficulty - 1);
            int index = (int)difficulty - 1;
            Swap(splashBadge, skulls, index);
            Tint(splashDim, dimColors, index);
            Tint(splashGlow, glowColors, index);
            if (splashCrown != null)
            {
                splashCrown.enabled = difficulty == LevelDifficulty.Super;
            }

            if (splashText != null)
            {
                splashText.text = "MÀN\n" + Name(difficulty);
            }

            splashLeft = splashSeconds;
            Pose(0);
        }

        public void StopSplash()
        {
            splashLeft = 0;
            if (splash != null)
            {
                splash.alpha = 0;
                splash.interactable = splash.blocksRaycasts = false;
            }
        }

        public void Tick(float deltaTime)
        {
            if (splashLeft <= 0)
            {
                return;
            }

            splashLeft -= deltaTime;
            if (splashLeft <= 0)
            {
                StopSplash();
                return;
            }

            Pose(1 - splashLeft / splashSeconds);
        }

        // Hiện nhanh, huy hiệu bật to ra (lố một chút rồi lắng), tia quay chậm, rồi mờ đi.
        private void Pose(float t)
        {
            splash.blocksRaycasts = true;
            splash.alpha = Mathf.Clamp01(t / .12f) * Mathf.Clamp01((1 - t) / .18f);
            if (splashCard != null)
            {
                float land = Mathf.Clamp01(t / .25f);
                splashCard.localScale = Vector3.one * Mathf.LerpUnclamped(.3f, 1, Ease.OutBack(land, 2f));
            }

            if (splashRays != null)
            {
                splashRays.localRotation = Quaternion.Euler(0, 0, -t * splashSeconds * raysDegreesPerSecond);
            }
        }

        private static void Tint(Image target, Color[] colors, int index)
        {
            if (target != null && index >= 0 && index < colors.Length)
            {
                target.color = colors[index];
            }
        }

        private void Badge(Image target, LevelDifficulty difficulty)
        {
            if (target == null)
            {
                return;
            }

            int index = (int)difficulty - 1;
            bool show = index >= 0 && index < badges.Length && badges[index] != null;
            target.enabled = show;
            if (show)
            {
                target.sprite = badges[index];
            }
        }

        private static void Swap(Image target, Sprite[] sprites, int index)
        {
            if (target != null && index >= 0 && index < sprites.Length && sprites[index] != null)
            {
                target.sprite = sprites[index];
                // Hình có biên 9 mảnh thì kéo giãn theo biên, hình thường thì giữ nguyên.
                target.type = sprites[index].border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            }
        }
    }
}
