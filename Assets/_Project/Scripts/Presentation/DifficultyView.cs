using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: mọi chỗ đổi hình theo độ khó — khay số màn ở trang chủ, ô tên màn lúc chơi,
    // ô trong trang Chọn màn và băng chữ "Màn khó" lúc vào màn. Mảng hình xếp theo Thường, Khó, Siêu khó.
    public sealed class DifficultyView : MonoBehaviour
    {
        [Header("Khay số màn ở trang chủ")]
        [SerializeField] private Image tray = null;
        [SerializeField] private Sprite[] traySprites = Array.Empty<Sprite>();
        [SerializeField] private TMP_Text trayLevel = null, trayName = null;
        [SerializeField] private Image trayBadge = null;
        [SerializeField, Tooltip("Huy hiệu: Khó, Siêu khó.")] private Sprite[] badges = Array.Empty<Sprite>();
        [Header("Ô tên màn lúc chơi")]
        [SerializeField] private Image hudPlate = null;
        [SerializeField] private Sprite[] hudSprites = Array.Empty<Sprite>();
        [Header("Trang Chọn màn (để trống ô Thường thì giữ hình của prefab)")]
        [SerializeField] private Sprite[] cellSprites = Array.Empty<Sprite>();
        [Header("Băng chữ khi vào màn")]
        [SerializeField] private CanvasGroup splash = null;
        [SerializeField] private Image splashRibbon = null, splashBadge = null;
        [SerializeField, Tooltip("Ruy băng: Khó, Siêu khó.")] private Sprite[] ribbons = Array.Empty<Sprite>();
        [SerializeField] private TMP_Text splashText = null;
        [SerializeField] private RectTransform splashCard = null;
        [SerializeField, Min(.2f)] private float splashSeconds = 1.5f;

        private float splashLeft;

        public bool SplashPlaying => splashLeft > 0;

        public static string Name(LevelDifficulty difficulty) =>
            difficulty == LevelDifficulty.Super ? "SIÊU KHÓ" : difficulty == LevelDifficulty.Hard ? "KHÓ" : "";

        private void Awake()
        {
            StopSplash();
        }

        public void ShowHome(int levelNumber, LevelDifficulty difficulty)
        {
            Swap(tray, traySprites, (int)difficulty);
            if (trayLevel != null)
            {
                trayLevel.text = "MÀN " + levelNumber;
            }

            if (trayName != null)
            {
                trayName.text = Name(difficulty);
            }

            Badge(trayBadge, difficulty);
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
            Badge(splashBadge, difficulty);
            if (splashText != null)
            {
                splashText.text = "MÀN " + Name(difficulty);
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

        // Hiện nhanh, huy hiệu đập xuống, đứng yên rồi mờ đi.
        private void Pose(float t)
        {
            splash.blocksRaycasts = true;
            splash.alpha = Mathf.Clamp01(t / .12f) * Mathf.Clamp01((1 - t) / .18f);
            if (splashCard != null)
            {
                float land = Mathf.Clamp01(t / .25f);
                splashCard.localScale = Vector3.one * Mathf.Lerp(1.7f, 1, 1 - (1 - land) * (1 - land));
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
