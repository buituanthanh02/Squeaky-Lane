using System;
using UnityEngine;
namespace SqueakyLane.Game
{
    public sealed class ConfigProvider
    {
        public GameConfig Game { get; }
        public CarCatalog Cars { get; }
        public MechanicCatalog Mechanics { get; }
        public ConfigProvider(GameConfig game, FeelConfig feel, CameraConfig camera, CarCatalog cars = null, MechanicCatalog mechanics = null)
        {
            if (game == null || feel == null || camera == null) throw new ArgumentException("Thiếu config trên GameRoot trong Play.unity.");
            Game = game;
            Cars = cars;
            Mechanics = mechanics;
        }
        // Đây là điểm duy nhất đọc Resources; bootstrap không biết đường dẫn tài nguyên.
        // 041: tên file chương 2 không bắt đầu bằng "level_" để các công cụ quét màn không coi nó là một màn.
        public TextAsset LevelOrder(int chapter = 1) => LoadText(chapter == 2 ? "Levels/chapter2_order" : "Levels/level_order");
        public TextAsset Level(int id) => LoadText("Levels/level_" + id.ToString("00"));
        private static TextAsset LoadText(string path)
        {
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null) throw new InvalidOperationException("Thiếu " + path + "; chạy Sync Levels.");
            return asset;
        }
    }
}
