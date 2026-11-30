using UnityEngine;

namespace SqueakyLane.Presentation
{
    // Phố 3D quanh bãi, sinh theo kích thước màn. Chỉ là hình, không chạm luật. Các phần: CityLane (đặt vật), CityProps (hình từng vật).
    public static partial class CityBuilder
    {
        public const float Ground = LotSurfaceView.Top - .08f;
    }
}
