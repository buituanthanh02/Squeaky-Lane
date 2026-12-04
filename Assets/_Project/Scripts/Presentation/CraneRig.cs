using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    // 036-d: "model" của xe cẩu tách khỏi phần diễn (CraneShow lo đường đi, thời gian, nhấc xe).
    // Muốn đổi sang một xe cẩu đẹp hơn, nhân hóa (có mắt, có bóng...) thì chỉ cần viết thêm một lớp thực hiện giao diện này;
    // CraneShow không phải sửa. Mọi toạ độ ở hệ của `parent` đã đưa vào Show (hệ BoardView, đơn vị = 1 ô bãi, mặt đất y = 0).
    public interface ICraneRig
    {
        // Dựng một lần rồi bật, gắn vào `parent`. `shadow` là material bóng đổ phẳng (có thể null).
        void Show(Transform parent, Material shadow);
        void Hide();
        // Thân xe đứng ở `ground`, đầu xe (mũi) quay theo `yawDegrees` quanh trục Y (0° = mũi về +X của hệ), chúi mũi `pitchDegrees` độ.
        void PlaceTruck(Vector3 ground, float yawDegrees, float pitchDegrees);
        // Điểm trục cần theo toạ độ của `parent` (đi theo thân xe).
        Vector3 BoomPivot { get; }
        // Cần và cáp tự nối từ trục tới đầu gắp ở `head`, đầu gắp xoay theo `headRotation`.
        void Reach(Vector3 head, Quaternion headRotation);
        // reach = khoảng cách mỗi cặp ngón tới tâm theo chiều dài xe cần gắp; gap = khoảng hở còn lại (0 = kẹp chặt).
        void SetGrip(float reach, float gap);
    }

    // Xe cẩu: thân, đế gầu và càng lấy model trong UiTheme (040); thiếu model thì dựng bằng khối (029-b).
    // Cần và cáp luôn là khối kéo dài theo code. Đơn vị = 1 ô bãi.
    public sealed class BlockCraneRig : ICraneRig
    {
        private static readonly Color Yellow = new Color(1f, .714f, .18f), Orange = new Color(.945f, .541f, .169f);
        private static readonly Color Cream = new Color(1f, .941f, .812f), Teal = new Color(.153f, .741f, .718f), Dark = new Color(.149f, .2f, .275f);
        // 040: màu cần và cáp khi dùng model, lấy từ bảng màu xe tải (thân vàng, ống trắng bạc, thép tối).
        private static readonly Color PaintYellow = new Color(.949f, .741f, .071f), Chrome = new Color(.84f, .85f, .91f);
        private static readonly Color Steel = new Color(.19f, .19f, .24f), PaintOrange = new Color(.96f, .47f, .05f);
        private static readonly Color Eye = Color.white, Pupil = new Color(.08f, .09f, .16f);
        // Trục cần nằm trên bàn xoay, lùi về phía đuôi cabin; toạ độ trong hệ xe (chưa nhân cỡ xe).
        private static readonly Vector3 PivotLocal = new Vector3(-.35f, 1.15f, 0);
        private const float TipHeight = 2.5f, FingerSide = .5f;
        // Mặt trên của khối cam trên thùng xe model.
        private static readonly Vector3 ModelPivotLocal = new Vector3(-.37f, .95f, 0);

        // 040: gốc càng và mặt đệm trong hệ của prefab CraneArm (+X = ra ngoài); điểm chốt gốc càng trên đế gầu.
        private static readonly Vector3 ArmRoot = new Vector3(-.52f, .02f, 0), ArmPad = new Vector3(-.03f, -.34f, 0);
        private static readonly Vector3 HubSocket = new Vector3(.12f, .05f, .17f);

        private readonly VisualPalette palette;
        private readonly float scale;
        private readonly UiTheme theme;
        private readonly FeelConfig feel;
        private Material paint;
        private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        private Transform root, truck, boom, sleeve, pulley, cable, head;
        private readonly Transform[] fingers = new Transform[4];
        private readonly List<CarOutline> outlines = new List<CarOutline>(3);
        private readonly Transform[] bands = new Transform[2];
        private Transform joint;

        // scale = cỡ cả xe cẩu so với bản gốc 1,75 ô dài; đường quanh bãi hẹp (~0,7 ô) nên xe phải thu nhỏ để lọt đường.
        public BlockCraneRig(VisualPalette palette, float scale, UiTheme theme = null, FeelConfig feel = null)
        {
            this.feel = feel;
            this.theme = theme;
            this.palette = palette;
            this.scale = Mathf.Max(.3f, scale);
        }

        public Vector3 BoomPivot => truck != null ? root.InverseTransformPoint(truck.TransformPoint(HasModels ? ModelPivotLocal : PivotLocal)) : Vector3.zero;

        private bool HasModels => theme != null && theme.CraneTruckPrefab != null && theme.CraneHubPrefab != null
            && theme.CraneArmPrefab != null;

        public void Show(Transform parent, Material shadow)
        {
            if (root == null)
            {
                Build(parent, shadow);
            }

            root.SetParent(parent, false);
            root.gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (root != null)
            {
                root.gameObject.SetActive(false);
            }
        }

        public void PlaceTruck(Vector3 ground, float yawDegrees, float pitchDegrees)
        {
            truck.localPosition = ground;
            truck.localRotation = Quaternion.Euler(0, yawDegrees, -pitchDegrees);
        }

        public void Reach(Vector3 headPosition, Quaternion headRotation)
        {
            var pivot = BoomPivot;
            var tip = new Vector3(headPosition.x, Mathf.Max(TipHeight, headPosition.y + .55f), headPosition.z);
            if (paint != null) { ReachPainted(pivot, tip); }
            else
            {
                Stretch(boom, pivot, Vector3.Lerp(pivot, tip, .62f), .3f);
                Stretch(sleeve, Vector3.Lerp(pivot, tip, .55f), tip, .22f);
            }
            pulley.localPosition = tip;
            head.localPosition = headPosition;
            head.localRotation = headRotation;
            var hook = headPosition + new Vector3(0, .09f, 0);
            if (paint != null) { Tube(cable, tip, hook, .05f); }
            else { Stretch(cable, tip, hook, .05f); }
        }

        private void ReachPainted(Vector3 pivot, Vector3 tip)
        {
            var end = Vector3.Lerp(pivot, tip, .62f);
            var along = (tip - pivot).normalized * .07f;
            Tube(boom, pivot, end, .27f);
            Tube(sleeve, Vector3.Lerp(pivot, tip, .55f), tip, .17f);
            var low = Vector3.Lerp(pivot, end, .38f);
            Tube(bands[0], low - along, low + along, .31f);
            Tube(bands[1], end - along, end + along, .33f);
            joint.localPosition = pivot;
        }

        // Lưới trụ của Unity cao 2 đơn vị nên chia đôi chiều dài.
        private static void Tube(Transform part, Vector3 from, Vector3 to, float thickness)
        {
            Stretch(part, from, to, thickness);
            var size = part.localScale;
            size.y *= .5f;
            part.localScale = size;
        }

        // Hai cặp ngón trước và sau tâm xe; gap = khoảng hở còn lại mỗi bên.
        public void SetGrip(float reach, float gap)
        {
            bool models = HasModels;
            for (int i = 0; i < fingers.Length; i++)
            {
                float sideX = (i & 1) == 0 ? 1 : -1, sideZ = (i & 2) == 0 ? 1 : -1;
                if (models) { PlaceArm(fingers[i], sideX, sideZ, reach, gap); }
                else { fingers[i].localPosition = new Vector3(sideX * reach, 0, sideZ * (FingerSide + gap)); }
            }
        }

        // Gốc càng luôn nằm ở chốt trên đế gầu; càng nghiêng và co giãn nhẹ để đệm tới đúng chỗ kẹp.
        private static void PlaceArm(Transform finger, float sideX, float sideZ, float reach, float gap)
        {
            var socket = Vector3.Scale(HubSocket, new Vector3(sideX, 1, sideZ));
            var span = new Vector3(sideX * reach, ArmPad.y, sideZ * (FingerSide - .03f + gap)) - socket;
            var native = ArmPad - ArmRoot;
            float yaw = Mathf.Atan2(-span.z, span.x) * Mathf.Rad2Deg;
            float tilt = Mathf.Atan2(span.y, new Vector2(span.x, span.z).magnitude) - Mathf.Atan2(native.y, native.x);
            var rotation = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(0, 0, tilt * Mathf.Rad2Deg);
            float size = Mathf.Clamp(span.magnitude / native.magnitude, .85f, 1.2f);
            finger.localRotation = rotation;
            finger.localScale = Vector3.one * size;
            finger.localPosition = socket - rotation * (ArmRoot * size);
        }

        private static void Stretch(Transform part, Vector3 from, Vector3 to, float thickness)
        {
            var span = to - from;
            float length = Mathf.Max(.01f, span.magnitude);
            part.localPosition = from + span * .5f;
            part.localRotation = Quaternion.FromToRotation(Vector3.up, span / length);
            part.localScale = new Vector3(thickness, length, thickness);
        }

        private void Build(Transform parent, Material shadow)
        {
            root = new GameObject("036 Crane Rig").transform;
            root.SetParent(parent, false);

            truck = Group("Truck", root);
            truck.localScale = Vector3.one * scale;
            if (HasModels) { Object.Instantiate(theme.CraneTruckPrefab, truck, false); }
            else { BuildBlockTruck(); }

            if (HasModels) { BuildPaintedBoom(); }
            else { BuildBlockBoom(); }

            head = Group("Head", root);
            if (HasModels) { BuildModelHead(); }
            else { BuildBlockHead(); }

            // Bóng đổ phẳng cho cả xe, cần và đầu gắp (bóng chạy theo từng khối, nên cần dài và xe bị nhấc đều có bóng).
            PlanarShadow.CastChildren(root, shadow);
            if (HasModels)
            {
                // Mắt gắn sau cùng để không bị viền hay đổ bóng như một phần thân.
                var body = truck.GetComponentInChildren<MeshFilter>().transform;
                Outline(truck, 29);
                Outline(head, 30);
                OutlineBoom();
                AddEyes(body);
            }
        }

        // 040: viền tối như xe trong bãi (màu viền của xe vàng). Gắn sau bóng đổ để vỏ viền không đổ bóng thêm lần nữa.
        private void Outline(Transform part, int stencil)
        {
            var style = theme.CarOutline;
            if (style == null || !style.Ready) { return; }
            var sources = new List<Renderer>();
            foreach (var renderer in part.GetComponentsInChildren<MeshRenderer>(true))
            {
                // Cần và cáp là khối kéo dài; chỉ viền phần model.
                if (renderer.name != PlanarShadow.ChildName) { sources.Add(renderer); }
            }

            var outline = new CarOutline(style, stencil);
            outline.Build(sources, TileColor.Yellow);
            outlines.Add(outline);
        }

        private void BuildBlockBoom()
        {
            boom = Part(PrimitiveType.Cube, root, Vector3.zero, Vector3.one, Yellow);
            sleeve = Part(PrimitiveType.Cube, root, Vector3.zero, Vector3.one, Cream);
            pulley = Part(PrimitiveType.Sphere, root, Vector3.zero, Vector3.one * .34f, Cream);
            cable = Part(PrimitiveType.Cylinder, root, Vector3.zero, Vector3.one, Dark);
            // Trụ gốc cao 2 đơn vị: dùng lưới hộp cho cáp để Stretch tính đúng chiều dài.
            cable.GetComponent<MeshFilter>().sharedMesh = boom.GetComponent<MeshFilter>().sharedMesh;
        }

        // 040: cần cẩu nhiều màu cho hợp thân xe: ống vàng, vòng cam, ống lồng trắng bạc, khớp tối, ròng rọc cam.
        // Ống tròn và cùng shader với xe để có khối và viền như phần model.
        private void BuildPaintedBoom()
        {
            paint = new Material(theme.CraneTruckPrefab.GetComponentInChildren<MeshRenderer>().sharedMaterial)
            {
                mainTexture = null, hideFlags = HideFlags.DontSave,
            };
            boom = Painted(PrimitiveType.Cylinder, PaintYellow, Vector3.one);
            sleeve = Painted(PrimitiveType.Cylinder, Chrome, Vector3.one);
            bands[0] = Painted(PrimitiveType.Cylinder, PaintOrange, Vector3.one);
            bands[1] = Painted(PrimitiveType.Cylinder, PaintOrange, Vector3.one);
            joint = Painted(PrimitiveType.Sphere, Steel, Vector3.one * .3f);
            pulley = Painted(PrimitiveType.Sphere, PaintOrange, Vector3.one * .27f);
            cable = Painted(PrimitiveType.Cylinder, Steel, Vector3.one);
        }

        private Transform Painted(PrimitiveType type, Color color, Vector3 size)
        {
            var item = Part(type, root, Vector3.zero, size, color);
            item.GetComponent<Renderer>().sharedMaterial = paint;
            return item;
        }

        private void AddEyes(Transform body)
        {
            if (feel == null || !feel.CarEyesEnabled || feel.CarEyesMaterial == null || theme.CraneEyes == null) { return; }
            CarEyes.Attach(truck, body, theme.CraneEyes, feel.CarEyesMaterial, theme.CraneEyeLid, feel, 31);
        }

        private void OutlineBoom()
        {
            var style = theme.CarOutline;
            if (style == null || !style.Ready) { return; }
            var outline = new CarOutline(style, 28);
            outline.Build(new[]
            {
                boom.GetComponent<Renderer>(), sleeve.GetComponent<Renderer>(), bands[0].GetComponent<Renderer>(),
                bands[1].GetComponent<Renderer>(), joint.GetComponent<Renderer>(), pulley.GetComponent<Renderer>(),
            }, TileColor.Yellow);
            outlines.Add(outline);
        }

        private void BuildBlockTruck()
        {
            // Thân và hai cản. Mũi xe quay về +X (cabin ở phía +X).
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

            // Bàn xoay + bệ cần ở giữa thân, cabin có mắt ở mũi.
            Part(PrimitiveType.Cylinder, truck, new Vector3(-.35f, .79f, 0), new Vector3(.72f, .08f, .72f), Cream);
            Part(PrimitiveType.Cube, truck, new Vector3(-.35f, 1.0f, 0), new Vector3(.46f, .36f, .4f), Orange);
            Part(PrimitiveType.Cube, truck, new Vector3(.5f, .98f, 0), new Vector3(.6f, .52f, .8f), Orange);
            // Kính trước làm nghiêng nằm trên mũi cabin và hai mắt to đặt trên nóc: camera nhìn từ trên xuống nên mắt ở mặt đứng sẽ không thấy.
            Part(PrimitiveType.Cube, truck, new Vector3(.57f, 1.25f, 0), new Vector3(.46f, .05f, .72f), Cream);
            foreach (float side in new[] { -.2f, .2f })
            {
                Part(PrimitiveType.Sphere, truck, new Vector3(.55f, 1.3f, side), new Vector3(.3f, .12f, .3f), Eye);
                Part(PrimitiveType.Sphere, truck, new Vector3(.61f, 1.34f, side), new Vector3(.15f, .09f, .17f), Pupil);
            }
        }

        private void BuildBlockHead()
        {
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
        }

        // Một càng nhân bốn; chỗ và góc của từng càng do SetGrip đặt.
        private void BuildModelHead()
        {
            Object.Instantiate(theme.CraneHubPrefab, head, false);
            for (int i = 0; i < fingers.Length; i++)
            {
                var finger = Group("Finger " + i, head);
                Object.Instantiate(theme.CraneArmPrefab, finger, false);
                fingers[i] = finger;
            }
        }

        private static Transform Group(string name, Transform parent)
        {
            var item = new GameObject(name).transform;
            item.SetParent(parent, false);
            return item;
        }

        private Transform Part(PrimitiveType type, Transform parent, Vector3 position, Vector3 size, Color color)
        {
            var item = GameObject.CreatePrimitive(type);
            Release(item.GetComponent<Collider>());
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            var renderer = item.GetComponent<Renderer>();
            renderer.sharedMaterial = palette.Material;
            block.Clear();
            block.SetColor("_Color", color);
            renderer.SetPropertyBlock(block);
            return item.transform;
        }
    }
}
