using System;
using System.Collections;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 036-d: diễn cảnh xe cẩu gắp một xe ra khỏi bãi (thay cảnh "cẩu bay từ trời xuống" của 029).
    // Xe cẩu lái từ lối ra phía trên xuống theo đường quanh bãi, dừng ở điểm đường gần xe nhất, vươn cần, hạ cáp, kẹp,
    // nhấc xe, thu cần đưa xe lên đầu mình, quay đầu tại chỗ rồi chở xe ra theo chiều xe chạy tới khi khuất màn.
    // Chỉ phần diễn: model nằm ở ICraneRig (thay được), đường đi ở CranePath, số nhịp ở FeelConfig.
    // Việc gỡ xe khỏi bãi do GameSession làm sau khi diễn xong. Class thường do GameBootstrap sở hữu; mọi toạ độ ở hệ BoardView, đơn vị = 1 ô.
    public sealed class CraneShow
    {
        private const float HeadRest = 1.9f, GripHeight = .74f, OpenGap = .16f;
        private const float BrakeSeconds = .16f, BrakeNodDegrees = 3.5f, MinDriveSeconds = .9f;

        private readonly FeelConfig feel;
        private readonly ICraneRig rig;

        public CraneShow(FeelConfig feel, ICraneRig rig)
        {
            this.feel = feel;
            this.rig = rig;
        }

        public void Stop() => rig.Hide();

        // running = false (tạm dừng, hộp thoại) thì hoạt cảnh đứng yên. onGrip phát tiếng lúc càng kẹp.
        // Người chơi chỉ bị khóa từ lúc xe cẩu tới nơi tới lúc xe bị nhấc lên: onArrived báo "tới nơi" (khóa), waitFor đợi tới khi
        // những xe người chơi vừa chạy xong (false = đi tiếp), onLifted báo "xe đã rời bãi" (trả lại điều khiển, bãi cập nhật).
        // Lái vào và chở ra thì người chơi vẫn chơi bình thường.
        public IEnumerator Play(BoardView board, int car, Camera camera, Func<bool> running, Action onGrip,
            Action onArrived = null, Func<bool> waitFor = null, Action onLifted = null)
        {
            var view = board.Car(car);
            var space = board.transform;
            rig.Show(space, board.Theme != null ? board.Theme.PlanarShadowMaterial : null);

            var item = view.transform;
            Vector3 home = item.localPosition;
            Quaternion facing = item.localRotation;
            Vector3 size = item.localScale;
            bool alongZ = Mathf.Abs(Vector3.Dot(item.localRotation * Vector3.right, Vector3.forward)) > .5f;
            var headYaw = Quaternion.Euler(0, alongZ ? 90 : 0, 0);
            float reach = Mathf.Min(.45f, view.Length * .18f);
            rig.SetGrip(reach, OpenGap);

            var path = CranePath.For(board, home);
            float stopS = path.StopS;
            float startS = Mathf.Max(path.OffscreenS(camera, space), Mathf.Min(path.Length, stopS + 3f));
            Vector3 stop = path.Point(stopS, out var outHeading);
            float yawStop = Yaw(-outHeading);
            float driveDistance = startS - stopS;

            // 1. Lái vào từ trên xuống (ngược chiều xe chạy), phanh dần; cần gập, đầu gắp nằm yên trên xe.
            float seconds = Mathf.Clamp(driveDistance / Mathf.Max(1f, feel.CraneDriveCellsPerSecond), MinDriveSeconds, feel.CraneDriveInSeconds);
            for (float t = 0; t < 1; t += Step(running, seconds))
            {
                // Phanh êm (OutQuad): đầu quãng chỉ nhanh gấp 2 lần tốc độ trung bình, không còn cảm giác "dịch chuyển tức thời" như OutCubic.
                var at = path.Point(Mathf.Lerp(startS, stopS, Ease.OutQuad(t)), out var heading);
                float yaw = Yaw(-heading);
                rig.PlaceTruck(at, yaw, 0);
                rig.Reach(at + new Vector3(0, HeadRest, 0), Quaternion.Euler(0, yaw, 0));
                yield return null;
            }

            // Tới nơi: khóa người chơi, chờ xe họ vừa chạy dừng hẳn rồi mới cẩu (không cắt ngang hoạt cảnh của xe khác).
            onArrived?.Invoke();
            while (waitFor != null && waitFor())
            {
                yield return null;
            }

            // 2. Phanh: mũi xe chúi một nhịp.
            var folded = stop + new Vector3(0, HeadRest, 0);
            for (float t = 0; t < 1; t += Step(running, BrakeSeconds))
            {
                rig.PlaceTruck(stop, yawStop, Mathf.Sin(t * Mathf.PI) * BrakeNodDegrees);
                rig.Reach(folded, Quaternion.Euler(0, yawStop, 0));
                yield return null;
            }

            rig.PlaceTruck(stop, yawStop, 0);

            // 3. Vươn cần tới tâm xe (đầu gắp xoay thẳng hàng với xe).
            var above = new Vector3(home.x, HeadRest, home.z);
            for (float t = 0; t < 1; t += Step(running, feel.CraneReachSeconds))
            {
                float e = Smooth(t);
                rig.Reach(Vector3.Lerp(folded, above, e), Quaternion.Slerp(Quaternion.Euler(0, yawStop, 0), headYaw, e));
                yield return null;
            }

            // 4. Thả cáp thẳng xuống.
            var grab = new Vector3(home.x, GripHeight, home.z);
            for (float t = 0; t < 1; t += Step(running, feel.CraneLowerSeconds))
            {
                rig.Reach(Vector3.Lerp(above, grab, Smooth(t)), headYaw);
                yield return null;
            }

            // 5. Càng kẹp, xe nhún nhẹ.
            onGrip?.Invoke();
            for (float t = 0; t < 1; t += Step(running, feel.CraneGripSeconds))
            {
                rig.SetGrip(reach, OpenGap * (1 - Smooth(t)));
                float press = Mathf.Sin(t * Mathf.PI) * .08f;
                if (item != null)
                {
                    item.localScale = Vector3.Scale(size, new Vector3(1 + press * .5f, 1 - press, 1 + press * .5f));
                }

                rig.Reach(grab, headYaw);
                yield return null;
            }

            rig.SetGrip(reach, 0);

            // 6. Nhấc thẳng.
            var lift = new Vector3(0, feel.CraneLiftCells, 0);
            for (float t = 0; t < 1; t += Step(running, feel.CraneLiftSeconds))
            {
                // Vọt quá một chút rồi lắng: cảm giác dây căng.
                var head = grab + lift * Ease.OutBack(t, 1.2f);
                rig.Reach(head, headYaw);
                Carry(item, head, home, facing, size, 0);
                yield return null;
            }

            // Xe đã rời bãi: bãi (luật) cập nhật ngay và người chơi được chơi tiếp trong lúc xe cẩu thu cần, quay đầu và chở xe đi.
            onLifted?.Invoke();

            // 7. Thu cần: xe bị nhấc trượt về phía đường, nằm trên đầu xe cẩu (phía bãi), xoay dọc theo thân xe cẩu.
            var toLot = new Vector2(home.x - stop.x, home.z - stop.z);
            toLot = toLot.sqrMagnitude < .01f ? Vector2.zero : toLot.normalized;
            var carry = new Vector3(stop.x + toLot.x * feel.CraneCarrySideCells, feel.CraneCarryHeight, stop.z + toLot.y * feel.CraneCarrySideCells);
            float align = Vector3.SignedAngle(facing * Vector3.right, new Vector3(-outHeading.x, 0, -outHeading.y), Vector3.up);
            align = Mathf.DeltaAngle(0, align);
            align = align > 90 ? align - 180 : align < -90 ? align + 180 : align;
            var aligned = Quaternion.AngleAxis(align, Vector3.up) * facing;
            var lifted = grab + lift;
            for (float t = 0; t < 1; t += Step(running, feel.CraneRetractSeconds))
            {
                float e = Smooth(t);
                var head = Vector3.Lerp(lifted, carry, e);
                float sway = Mathf.Sin(t * Mathf.PI * 2) * feel.CraneSwayDegrees * .5f;
                rig.Reach(head, Quaternion.Euler(0, 0, sway) * Quaternion.AngleAxis(align * e, Vector3.up) * headYaw);
                Carry(item, head, home, Quaternion.Slerp(facing, aligned, e), size, sway);
                yield return null;
            }

            // Từ đây xe bị cẩu coi như gắn vào xe cẩu: giữ vị trí tương đối trong hệ xe.
            var rotStop = Quaternion.Euler(0, yawStop, 0);
            Vector3 local = Quaternion.Inverse(rotStop) * (carry - stop);

            // 8. Quay đầu tại chỗ nửa vòng (đường ra chỉ có một chiều nên phải quay lại), xe bị cẩu đung đưa theo.
            for (float t = 0; t < 1; t += Step(running, feel.CraneTurnSeconds))
            {
                float turned = 180f * Smooth(t);
                var head = stop + Quaternion.Euler(0, yawStop + turned, 0) * local;
                float sway = Mathf.Sin(t * Mathf.PI * 3) * feel.CraneSwayDegrees;
                rig.PlaceTruck(stop, yawStop + turned, 0);
                rig.Reach(head, Quaternion.Euler(0, 0, sway) * Quaternion.AngleAxis(align + turned, Vector3.up) * headYaw);
                Carry(item, head, home, Quaternion.AngleAxis(turned, Vector3.up) * aligned, size, sway);
                yield return null;
            }

            // 9. Chở xe ra theo chiều xe chạy, lên lối ra phía trên, tới khi khuất màn.
            seconds = Mathf.Clamp(driveDistance / Mathf.Max(1f, feel.CraneDriveCellsPerSecond), MinDriveSeconds, feel.CraneDriveOutSeconds);
            for (float t = 0; t < 1; t += Step(running, seconds))
            {
                // Tăng tốc từ từ: t^1.5 (cuối quãng chỉ nhanh gấp 1,5 lần tốc độ trung bình).
                var at = path.Point(Mathf.Lerp(stopS, startS, Mathf.Pow(t, 1.5f)), out var heading);
                // Gỡ vòng 360° để khúc cua không làm xe cẩu xoay ngược một vòng.
                float yaw = yawStop + 180f + Mathf.DeltaAngle(yawStop + 180f, Yaw(heading));
                float turned = yaw - yawStop;
                var head = at + Quaternion.Euler(0, yaw, 0) * local;
                float sway = Mathf.Sin(t * Mathf.PI * 3) * feel.CraneSwayDegrees * (1 - t * .6f);
                rig.PlaceTruck(at, yaw, -Mathf.Sin(Mathf.Clamp01(t * 3) * Mathf.PI) * BrakeNodDegrees * .6f);
                rig.Reach(head, Quaternion.Euler(0, 0, sway) * Quaternion.AngleAxis(align + turned, Vector3.up) * headYaw);
                Carry(item, head, home, Quaternion.AngleAxis(turned, Vector3.up) * aligned, size, sway);
                yield return null;
            }

            // Xe bị cẩu đã khuất màn: tắt hình nó (luật đã coi xe này rời bãi từ lúc onLifted).
            if (item != null)
            {
                item.localScale = size;
                item.gameObject.SetActive(false);
            }
        }

        // Mũi xe cẩu nằm ở +X của hệ xe; heading (x, z) là hướng đi trong hệ bãi.
        private static float Yaw(Vector2 heading) => Mathf.Atan2(-heading.y, heading.x) * Mathf.Rad2Deg;

        // Xe bị cẩu treo dưới đầu gắp: đáy xe thấp hơn đầu gắp đúng bằng lúc kẹp (GripHeight - home.y).
        private static void Carry(Transform item, Vector3 head, Vector3 home, Quaternion rotation, Vector3 size, float sway)
        {
            if (item == null)
            {
                return;
            }

            item.localPosition = head - new Vector3(0, GripHeight - home.y, 0);
            item.localRotation = Quaternion.Euler(0, 0, sway) * rotation;
            item.localScale = size;
        }

        private static float Step(Func<bool> running, float seconds) =>
            running != null && !running() ? 0 : Time.unscaledDeltaTime / Mathf.Max(.01f, seconds);

        private static float Smooth(float t) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));
    }
}
