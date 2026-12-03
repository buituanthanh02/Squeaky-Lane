using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 036: hologram của xe (đúng dáng xe, mờ, vạch quét và nhiễu; shader SqueakyLane/Hologram) nằm ở chỗ xe đứng TRƯỚC nước đi gần nhất, hiện lúc xem trước Hoàn tác để người chơi thấy xe sẽ về đâu.
    // Class thường do GameBootstrap sở hữu. Dựng khi bấm xem trước và hủy khi đóng (không giữ object giữa các lần, không chạy mỗi frame).
    public sealed class UndoGhosts
    {
        private readonly List<GameObject> roots = new List<GameObject>(4);
        // Tạo khi cần: UndoGhosts nằm trong field của MonoBehaviour nên constructor không được gọi API Unity.
        private MaterialPropertyBlock block;

        public int Count => roots.Count;

        // Mọi xe có chỗ đứng (hoặc còn/mất trong bãi) khác trạng thái trước. Trả số bản sao đã dựng.
        public int Show(BoardView board, GameState previous, GameState current, VisualPalette palette, FeelConfig feel)
        {
            Hide();
            if (board == null || previous == null || current == null || feel == null || feel.UndoGhostMaterial == null)
            {
                return 0;
            }

            int count = Mathf.Min(previous.CarCount, current.CarCount);
            for (int i = 0; i < count && i < board.CarCount; i++)
            {
                var before = previous.CarAt(i);
                var now = current.CarAt(i);
                bool moved = before.Alive != now.Alive || before.R != now.R || before.C != now.C || before.Axis != now.Axis;
                var car = board.Car(i);
                if (!moved || !before.Alive || car == null || car.ModelRenderers == null)
                {
                    continue;
                }

                Build(board, car, before, palette.Car(before.Color), feel);
            }

            return roots.Count;
        }

        public void Hide()
        {
            for (int i = 0; i < roots.Count; i++)
            {
                if (roots[i] != null)
                {
                    Object.Destroy(roots[i]);
                }
            }

            roots.Clear();
        }

        private void Build(BoardView board, CarView car, CarState state, Color tint, FeelConfig feel)
        {
            var root = new GameObject("036 Undo Ghost " + car.Index);
            root.layer = car.gameObject.layer;
            var rootTransform = root.transform;
            rootTransform.SetParent(car.transform.parent, false);
            rootTransform.localPosition = board.Position(state, car.Length);
            rootTransform.localRotation = Quaternion.Euler(0, BoardView.Yaw(state.Axis), 0);
            // Màu xe pha chút xanh hologram: vẫn nhận ra xe nào, nhưng nhìn là hình chiếu chứ không phải xe thật.
            tint = Color.Lerp(tint, feel.UndoHologramColor, feel.UndoHologramMix);
            tint.a = feel.UndoGhostAlpha;
            block = block ?? new MaterialPropertyBlock();
            block.SetColor("_Color", tint);
            var carTransform = car.transform;
            // 036-e: xe đã ra khỏi bãi bị co về cỡ 0 nên không lấy được chỗ đặt lưới (hologram từng vô hình đúng với xe đó):
            // đo ở cỡ thật rồi trả lại cỡ cũ.
            var shownScale = carTransform.localScale;
            carTransform.localScale = Vector3.one;
            var carScale = carTransform.lossyScale;
            var inverseRotation = Quaternion.Inverse(carTransform.rotation);
            foreach (var source in car.ModelRenderers)
            {
                var filter = source != null && source.enabled ? source.GetComponent<MeshFilter>() : null;
                if (filter == null || filter.sharedMesh == null)
                {
                    continue;
                }

                var part = new GameObject(source.name, typeof(MeshFilter), typeof(MeshRenderer));
                part.layer = root.layer;
                var partTransform = part.transform;
                partTransform.SetParent(rootTransform, false);
                // Giữ nguyên chỗ đặt của từng lưới so với xe đang đứng yên, chỉ đổi gốc sang chỗ cũ.
                partTransform.localPosition = carTransform.InverseTransformPoint(source.transform.position);
                partTransform.localRotation = inverseRotation * source.transform.rotation;
                var scale = source.transform.lossyScale;
                partTransform.localScale = new Vector3(Safe(scale.x, carScale.x), Safe(scale.y, carScale.y), Safe(scale.z, carScale.z));
                part.GetComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                var renderer = part.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = feel.UndoGhostMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.SetPropertyBlock(block);
            }

            carTransform.localScale = shownScale;
            roots.Add(root);
        }

        private static float Safe(float value, float divisor) => Mathf.Abs(divisor) < .0001f ? value : value / divisor;
    }
}
