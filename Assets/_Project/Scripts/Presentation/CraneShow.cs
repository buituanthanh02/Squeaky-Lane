using System;
using System.Collections;
using UnityEngine;
using SqueakyLane.Game;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    // 029: xe cẩu đồ chơi gắp một xe ra khỏi bãi (thiết kế 029-b: logs của Codex, Claude dựng bằng khối).
    // Class thường do GameBootstrap sở hữu; rig dựng một lần rồi bật tắt. Đơn vị = 1 ô bãi.
    // Chỉ làm hình: việc gỡ xe khỏi bãi do GameSession làm sau khi hoạt cảnh xong.
    public sealed class CraneShow
    {
        private static readonly Color Yellow = new Color(1f, .714f, .18f), Orange = new Color(.945f, .541f, .169f);
        private static readonly Color Cream = new Color(1f, .941f, .812f), Teal = new Color(.153f, .741f, .718f), Dark = new Color(.149f, .2f, .275f);
        private const float PivotHeight = 1.15f, TipHeight = 2.5f, HeadRest = 1.9f, GripHeight = .74f;
        private const float OpenGap = .16f, FingerSide = .5f, ParkBeyondEdge = 1.05f, ApproachCells = 3.5f;

        private readonly Transform owner;
        private readonly FeelConfig feel;
        private readonly VisualPalette palette;
        private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        private Transform root, truck, boom, sleeve, pulley, cable, head;
        private readonly Transform[] fingers = new Transform[4];

        public bool Playing { get; private set; }

        public CraneShow(Transform owner, FeelConfig feel, VisualPalette palette)
        {
            this.owner = owner;
            this.feel = feel;
            this.palette = palette;
        }

        public void Stop()
        {
            Playing = false;
            if (root != null)
            {
                root.gameObject.SetActive(false);
            }
        }

        // running = false (tạm dừng, hộp thoại) thì hoạt cảnh đứng yên. onGrip phát tiếng lúc càng kẹp.
        public IEnumerator Play(BoardView board, int car, Func<bool> running, Action onGrip)
        {
            var view = board.Car(car);
            if (root == null)
            {
                Build(board);
            }

            root.SetParent(board.transform, false);
            root.gameObject.SetActive(true);
            Playing = true;

            var item = view.transform;
            Vector3 home = item.localPosition;
            Quaternion facing = item.localRotation;
            Vector3 size = item.localScale;
            bool alongZ = Mathf.Abs(Vector3.Dot(item.localRotation * Vector3.right, Vector3.forward)) > .5f;
            head.localRotation = Quaternion.Euler(0, alongZ ? 90 : 0, 0);
            float reach = Mathf.Min(.45f, view.Length * .18f);
            PlaceFingers(reach, OpenGap);

            float edge = (board.Level.Rows - 1) * .5f + .5f;
            var park = new Vector3(home.x, 0, edge + ParkBeyondEdge);
            var far = park + new Vector3(0, 0, ApproachCells);
            var over = new Vector3(home.x, 0, home.z);
            var waiting = new Vector3(home.x, HeadRest, edge + .1f);
            var above = new Vector3(over.x, HeadRest, over.z);
            var grab = new Vector3(over.x, GripHeight, over.z);

            // 1. Xe cẩu chạy vào, đầu gắp mở ở trên cao.
            for (float t = 0; t < 1; t += Step(running, feel.CraneEnterSeconds))
            {
                float e = Smooth(t);
                Pose(Vector3.Lerp(far, park, e), Vector3.Lerp(waiting + new Vector3(0, 0, ApproachCells), waiting, e));
                yield return null;
            }

            // 2. Vươn cần tới tâm xe rồi thả cáp thẳng xuống.
            for (float t = 0; t < 1; t += Step(running, feel.CraneLowerSeconds))
            {
                float e = Smooth(t);
                var at = Vector3.Lerp(waiting, above, Smooth(Mathf.Clamp01(t * 1.7f)));
                at.y = Mathf.Lerp(HeadRest, GripHeight, Smooth(Mathf.Clamp01((t - .35f) / .65f)));
                Pose(park, at);
                yield return null;
            }

            // 3. Càng kẹp, xe nhún nhẹ.
            onGrip?.Invoke();
            for (float t = 0; t < 1; t += Step(running, feel.CraneGripSeconds))
            {
                PlaceFingers(reach, OpenGap * (1 - Smooth(t)));
                float press = Mathf.Sin(t * Mathf.PI) * .08f;
                if (item != null)
                {
                    item.localScale = Vector3.Scale(size, new Vector3(1 + press * .5f, 1 - press, 1 + press * .5f));
                }

                Pose(park, grab);
                yield return null;
            }

            PlaceFingers(reach, 0);

            // 4. Nhấc thẳng.
            var lift = new Vector3(0, feel.CraneLiftCells, 0);
            for (float t = 0; t < 1; t += Step(running, feel.CraneLiftSeconds))
            {
                float e = Back(t);
                Pose(park, grab + lift * e);
                Carry(item, home + lift * e, facing, size, 0);
                yield return null;
            }

            // 5. Đưa ra khỏi bãi: xe đung đưa tắt dần, cẩu rút theo.
            var out1 = new Vector3(over.x + (over.x >= 0 ? 1.2f : -1.2f), GripHeight + feel.CraneLiftCells + .35f, edge + ApproachCells + 1.5f);
            for (float t = 0; t < 1; t += Step(running, feel.CraneCarrySeconds))
            {
                float e = t * t;
                var at = Vector3.Lerp(grab + lift, out1, e);
                float sway = Mathf.Sin(t * Mathf.PI * 3) * feel.CraneSwayDegrees * (1 - t * .6f);
                Pose(Vector3.Lerp(park, far + new Vector3(0, 0, 1.5f), Smooth(Mathf.Clamp01((t - .45f) / .55f))), at);
                head.localRotation = Quaternion.Euler(0, 0, sway) * Quaternion.Euler(0, alongZ ? 90 : 0, 0);
                Carry(item, at - new Vector3(0, GripHeight - home.y, 0), facing, size, sway);
                yield return null;
            }

            Playing = false;
        }

        private static void Carry(Transform item, Vector3 position, Quaternion facing, Vector3 size, float sway)
        {
            if (item == null)
            {
                return;
            }

            item.localPosition = position;
            item.localRotation = Quaternion.Euler(0, 0, sway) * facing;
            item.localScale = size;
        }

        private static float Step(Func<bool> running, float seconds) =>
            running != null && !running() ? 0 : Time.unscaledDeltaTime / Mathf.Max(.01f, seconds);

        private static float Smooth(float t) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));

        // Vọt quá một chút rồi lắng: cảm giác dây căng.
        private static float Back(float t)
        {
            float u = Mathf.Clamp01(t) - 1;
            return 1 + 2.2f * u * u * u + 1.2f * u * u;
        }

        // Xe cẩu đứng ở `ground`, đầu gắp ở `grip`: cần và cáp tự nối hai điểm.
        private void Pose(Vector3 ground, Vector3 grip)
        {
            truck.localPosition = ground;
            var pivot = ground + new Vector3(0, PivotHeight, 0);
            var tip = new Vector3(grip.x, Mathf.Max(TipHeight, grip.y + .55f), grip.z);
            Stretch(boom, pivot, Vector3.Lerp(pivot, tip, .62f), .3f);
            Stretch(sleeve, Vector3.Lerp(pivot, tip, .55f), tip, .22f);
            pulley.localPosition = tip;
            head.localPosition = grip;
            Stretch(cable, tip, grip + new Vector3(0, .09f, 0), .05f);
        }

        private static void Stretch(Transform part, Vector3 from, Vector3 to, float thickness)
        {
            var span = to - from;
            float length = Mathf.Max(.01f, span.magnitude);
            part.localPosition = from + span * .5f;
            part.localRotation = Quaternion.FromToRotation(Vector3.up, span / length);
            part.localScale = new Vector3(thickness, length, thickness);
        }

        // Hai cặp ngón trước và sau tâm xe; gap = khoảng hở còn lại mỗi bên.
        private void PlaceFingers(float reach, float gap)
        {
            for (int i = 0; i < fingers.Length; i++)
            {
                float x = (i & 1) == 0 ? reach : -reach;
                float z = ((i & 2) == 0 ? 1 : -1) * (FingerSide + gap);
                fingers[i].localPosition = new Vector3(x, 0, z);
            }
        }

        private void Build(BoardView board)
        {
            root = new GameObject("029 Crane").transform;
            root.SetParent(owner, false);

            truck = Group("Truck", root);
            Part(PrimitiveType.Cube, truck, new Vector3(0, .5f, 0), new Vector3(1.75f, .44f, .86f), Yellow);
            Part(PrimitiveType.Cube, truck, new Vector3(.94f, .5f, 0), new Vector3(.22f, .5f, .92f), Orange);
            Part(PrimitiveType.Cube, truck, new Vector3(-.94f, .5f, 0), new Vector3(.22f, .5f, .92f), Orange);
            for (int i = 0; i < 4; i++)
            {
                var at = new Vector3((i & 1) == 0 ? .6f : -.6f, .26f, (i & 2) == 0 ? .46f : -.46f);
                var wheel = Part(PrimitiveType.Cylinder, truck, at, new Vector3(.5f, .09f, .5f), Dark);
                wheel.localRotation = Quaternion.Euler(90, 0, 0);
                var hub = Part(PrimitiveType.Cylinder, truck, at + new Vector3(0, 0, at.z > 0 ? .095f : -.095f), new Vector3(.24f, .02f, .24f), Cream);
                hub.localRotation = Quaternion.Euler(90, 0, 0);
            }

            Part(PrimitiveType.Cylinder, truck, new Vector3(0, .79f, 0), new Vector3(.72f, .08f, .72f), Cream);
            Part(PrimitiveType.Cube, truck, new Vector3(0, 1.0f, 0), new Vector3(.46f, .36f, .4f), Orange);

            boom = Part(PrimitiveType.Cube, root, Vector3.zero, Vector3.one, Yellow);
            sleeve = Part(PrimitiveType.Cube, root, Vector3.zero, Vector3.one, Cream);
            pulley = Part(PrimitiveType.Sphere, root, Vector3.zero, Vector3.one * .34f, Cream);
            cable = Part(PrimitiveType.Cylinder, root, Vector3.zero, Vector3.one, Dark);
            // Trụ gốc cao 2 đơn vị: dùng lưới hộp cho cáp để Stretch tính đúng chiều dài.
            cable.GetComponent<MeshFilter>().sharedMesh = boom.GetComponent<MeshFilter>().sharedMesh;

            head = Group("Head", root);
            Part(PrimitiveType.Cube, head, new Vector3(0, .02f, 0), new Vector3(.9f, .18f, .42f), Teal);
            for (int i = 0; i < fingers.Length; i++)
            {
                var finger = Group("Finger " + i, head);
                float inward = (i & 2) == 0 ? -1 : 1;
                Part(PrimitiveType.Cube, finger, new Vector3(0, .0f, inward * .14f), new Vector3(.14f, .13f, .34f), Yellow);
                Part(PrimitiveType.Cube, finger, new Vector3(0, -.2f, 0), new Vector3(.14f, .34f, .13f), Yellow);
                Part(PrimitiveType.Cube, finger, new Vector3(0, -.4f, inward * .05f), new Vector3(.19f, .17f, .17f), Dark);
                fingers[i] = finger;
            }

            var shadow = board.Theme != null ? board.Theme.PlanarShadowMaterial : null;
            PlanarShadow.CastChildren(truck, shadow);
        }

        private static Transform Group(string name, Transform parent)
        {
            var item = new GameObject(name).transform;
            item.SetParent(parent, false);
            return item;
        }

        private Transform Part(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            var item = GameObject.CreatePrimitive(type);
            Release(item.GetComponent<Collider>());
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            var renderer = item.GetComponent<Renderer>();
            renderer.sharedMaterial = palette.Material;
            block.Clear();
            block.SetColor("_Color", color);
            renderer.SetPropertyBlock(block);
            return item.transform;
        }
    }
}
