using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 038: xe trên bãi co đi và nảy vào khi bãi được thay. Chỉ đụng tỉ lệ của xe đang có mặt.
    // Đồng hồ không scale và chặn bước để khung dựng bãi không làm nhảy cóc.
    public static class BoardMotion
    {
        private const float MaxStep = 1f / 30;

        public sealed class Pieces
        {
            internal readonly List<Transform> Cars = new List<Transform>();
            internal readonly List<Vector3> Rests = new List<Vector3>();
        }

        private static Pieces Collect(BoardView board, GameSession session)
        {
            var pieces = new Pieces();
            if (board == null || session == null) { return pieces; }
            for (int i = 0; i < session.State.CarCount; i++)
            {
                var car = board.Car(i);
                if (car == null || !car.gameObject.activeSelf) { continue; }
                pieces.Cars.Add(car.transform);
                pieces.Rests.Add(car.transform.localScale);
            }

            return pieces;
        }

        public static IEnumerator Out(BoardView board, GameSession session, float seconds)
        {
            var pieces = Collect(board, session);
            for (float age = 0; age < seconds; age += Mathf.Min(Time.unscaledDeltaTime, MaxStep))
            {
                float t = age / seconds;
                Scale(pieces, 1 - t * t);
                yield return null;
            }

            Scale(pieces, 0);
        }

        public static Pieces Hide(BoardView board, GameSession session)
        {
            var pieces = Collect(board, session);
            Scale(pieces, 0);
            return pieces;
        }

        public static IEnumerator In(Pieces pieces, float seconds, float spread)
        {
            int count = pieces.Cars.Count;
            float step = count > 1 ? spread / (count - 1) : 0;
            float total = seconds + step * Mathf.Max(0, count - 1);
            for (float age = 0; age < total; age += Mathf.Min(Time.unscaledDeltaTime, MaxStep))
            {
                for (int i = 0; i < count; i++)
                {
                    float u = Mathf.Clamp01((age - i * step) / seconds);
                    if (pieces.Cars[i] != null) { pieces.Cars[i].localScale = pieces.Rests[i] * (u <= 0 ? 0 : Ease.OutBack(u)); }
                }

                yield return null;
            }

            Scale(pieces, 1);
        }

        private static void Scale(Pieces pieces, float factor)
        {
            for (int i = 0; i < pieces.Cars.Count; i++)
            {
                if (pieces.Cars[i] != null) { pieces.Cars[i].localScale = pieces.Rests[i] * factor; }
            }
        }
    }
}
