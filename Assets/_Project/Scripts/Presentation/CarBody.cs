using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // Chỉ sửa hình con. Root/collider vẫn hoàn toàn do ActionAnimator/CarView quản lý.
    public sealed class CarBody : MonoBehaviour
    {
        private FeelConfig feel;
        private Transform visual, dirt;
        private Vector3 visualPosition, visualScale, dirtPosition, dirtScale;
        private Quaternion visualRotation, dirtRotation;
        private Wheel[] wheels = System.Array.Empty<Wheel>();
        private float pitchTime, pitchDuration, pitchAmount, squashTime, mudTime, washTime, hitTime;
        // 014: lắc lư sau va; biên độ (độ) có dấu để xe đâm và xe bị đụng lắc ngược chiều nhau.
        private float wobbleTime, wobbleAmount;
        // 014: rửa ở trạm kéo dài theo thời gian xe bò qua; envelope hình sin (rung đều giữa chừng) thay vì tắt dần.
        private float washDuration = 1;
        private bool washSine, crawlWash;
        private float exitSign, rollAngle;
        private float impactScale = 1;
        private Vector3 hitDirection;
        private bool braking, exiting;
        // 030: ngón đang chạm xe — nhún một nhịp và nhích nhẹ theo hướng kéo (theo trục thân của root).
        private float pressTime = float.MaxValue, pull, pullTarget;
        private const float PullSeconds = .07f;
        // 036: nảy lên khoe khi vừa rửa sạch.
        private float hopTime = float.MaxValue, hopSeconds = 1, hopHeight;

        public void Bind(FeelConfig config, Transform model, Transform mud)
        {
            ResetPose();
            feel = config;
            visual = model;
            dirt = mud;
            visualPosition = visual.localPosition;
            visualScale = visual.localScale;
            visualRotation = visual.localRotation;
            dirtPosition = dirt.localPosition;
            dirtScale = dirt.localScale;
            dirtRotation = dirt.localRotation;
            var found = new List<Wheel>();
            foreach (var filter in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!filter.name.StartsWith("wheel-", System.StringComparison.Ordinal) || filter.sharedMesh == null)
                {
                    continue;
                }
                var node = filter.transform;
                var matrix = transform.worldToLocalMatrix * node.localToWorldMatrix;
                var extent = filter.sharedMesh.bounds.extents;
                float height = Mathf.Abs(matrix.MultiplyVector(Vector3.right * extent.x).y) +
                    Mathf.Abs(matrix.MultiplyVector(Vector3.up * extent.y).y) +
                    Mathf.Abs(matrix.MultiplyVector(Vector3.forward * extent.z).y);
                if (height <= Mathf.Epsilon)
                {
                    continue;
                }
                found.Add(new Wheel
                {
                    Node = node, Position = node.localPosition, Rotation = node.localRotation,
                    Center = filter.sharedMesh.bounds.center, Radius = height,
                    Axis = node.parent.InverseTransformDirection(transform.TransformDirection(Vector3.back)).normalized
                });
            }
            wheels = found.ToArray();
            ResetPose();
        }

        public void StartMotion(int sign)
        {
            if (feel == null) { return; }
            exiting = false;
            braking = false;
            pitchAmount = feel.LaunchPitch * sign;
            pitchTime = 0;
            pitchDuration = feel.LaunchSeconds;
        }

        // slideCells: số ô xe vừa trượt trước khi dừng; va mạnh hơn khi trượt dài (FeelConfig.ImpactScale).
        // facing = -1 khi đầu xe quay ngược trục chạy: chiều chúi và lắc đảo theo.
        public void Play(MoveEvent ev, int slideCells = 0, int facing = 1)
        {
            if (feel == null) { return; }
            switch (ev.Kind)
            {
                case MoveEventKind.Stop:
                    exiting = false;
                    braking = true;
                    impactScale = feel.ImpactScale(slideCells);
                    pitchAmount = feel.BrakePitch * ev.Sign * facing * impactScale;
                    pitchTime = 0;
                    pitchDuration = feel.BrakeSeconds;
                    squashTime = 0;
                    if (feel.CrashWobbleEnabled)
                    {
                        wobbleTime = 0;
                        wobbleAmount = feel.CrashWobbleDegrees * impactScale * ev.Sign * facing;
                    }
                    break;
                case MoveEventKind.Exit:
                    exiting = true;
                    exitSign = ev.Sign * facing;
                    break;
                case MoveEventKind.Mud:
                    mudTime = 0;
                    break;
                case MoveEventKind.Water:
                case MoveEventKind.Spray:
                    // Spray sau một lượt bò qua trạm: rung đã chạy từ BeginWash, không bắt đầu lại.
                    if (ev.Kind == MoveEventKind.Spray && crawlWash) { crawlWash = false; break; }
                    washDuration = feel.WashSeconds;
                    washSine = false;
                    washTime = 0;
                    break;
            }
        }

        // 014: xe bắt đầu bò qua trạm rửa: lắc theo nhịp chổi suốt `seconds` giây (cùng tần số rũ bùn cũ, biên độ Wash Roll).
        public void BeginWash(float seconds)
        {
            if (feel == null) { return; }
            washDuration = Mathf.Max(.05f, seconds);
            washSine = true;
            crawlWash = true;
            washTime = 0;
        }

        public void Hit(Vector3 worldDirection)
        {
            hitDirection = transform.InverseTransformDirection(worldDirection).normalized;
            hitTime = 0;
            if (feel != null && feel.CrashWobbleEnabled)
            {
                // Bị đụng từ bên (hướng va gần trục ngang của xe) thì nghiêng theo hướng va; đụng dọc thân thì lắc theo chiều đẩy.
                float side = Mathf.Abs(hitDirection.z) > Mathf.Abs(hitDirection.x) ? Mathf.Sign(hitDirection.z) : Mathf.Sign(hitDirection.x);
                wobbleTime = 0;
                wobbleAmount = -feel.CrashWobbleDegrees * feel.HitWobbleRatio * side;
            }
        }

        public void Press() { pressTime = 0; }

        public void Hop(float height, float seconds)
        {
            hopHeight = height;
            hopSeconds = Mathf.Max(.05f, seconds);
            hopTime = 0;
        }

        // amount: -1..1 theo trục +X của root; 0 là trả về chỗ cũ.
        public void PullTowards(float amount) { pullTarget = Mathf.Clamp(amount, -1, 1); }

        public void Roll(float signedDistance)
        {
            if (feel == null || !feel.WheelsEnabled) { return; }
            rollAngle += signedDistance;
        }

        public void Advance(float seconds)
        {
            if (feel == null || visual == null || dirt == null) { return; }
            pitchTime += seconds;
            squashTime += seconds;
            mudTime += seconds;
            washTime += seconds;
            hitTime += seconds;
            wobbleTime += seconds;
            if (hopTime < float.MaxValue) { hopTime += seconds; }
            if (pressTime < float.MaxValue) { pressTime += seconds; }
            pull = Mathf.MoveTowards(pull, pullTarget, seconds / PullSeconds);
            float pitch = 0;
            float yaw = 0;
            var scale = Vector3.one;
            var offset = Vector3.zero;
            float roll = 0;
            if (feel.BodyEnabled)
            {
                float pulse = braking ? BodySpring.Sample(pitchTime, pitchDuration,
                    feel.BrakePitch > 0 ? feel.BrakeRebound / feel.BrakePitch : 0) : EaseReturn(pitchTime, pitchDuration);
                pitch = exiting ? feel.ExitPitch * exitSign : pitchAmount * pulse;
                float squash = EaseReturn(squashTime, feel.SquashSeconds);
                // Độ ép nhân với hệ số va: xe trượt dài rồi dừng ép sâu hơn. Hệ số 1 cho kết quả như Lerp cũ.
                float depth = squash * impactScale;
                scale.x = exiting ? feel.ExitStretch : 1 + (feel.BrakeLength - 1) * depth;
                scale.y = 1 + (feel.BrakeHeight - 1) * depth;
                scale.z = 1 + (feel.BrakeWidth - 1) * depth;
                offset += hitDirection * (feel.HitDistance * Mathf.Sin(Mathf.Clamp01(hitTime / feel.HitSeconds) * Mathf.PI));
                if (feel.MudBodyEnabled)
                {
                    float sink = Mathf.Sin(Mathf.Clamp01(mudTime / feel.MudSeconds) * Mathf.PI);
                    offset.y = -feel.MudSink * sink;
                    scale.y *= Mathf.Lerp(1, feel.MudHeight, sink);
                    float wash = Mathf.Clamp01(washTime / washDuration);
                    float cycles = feel.WashCycles * washDuration / Mathf.Max(.05f, feel.WashSeconds);
                    float envelope = washSine ? Mathf.Sin(wash * Mathf.PI) : 1 - wash;
                    roll = Mathf.Sin(wash * cycles * 2 * Mathf.PI) * feel.WashRoll * envelope;
                }
                // 014: lắc lư tắt dần sau va: nghiêng quanh trục thân + lắc đầu nhẹ (camera nhìn từ trên thấy rõ lắc đầu hơn).
                float wobble = wobbleAmount * feel.CrashWobble(wobbleTime);
                roll += wobble;
                yaw = wobble * feel.CrashWobbleYawRatio;
                if (hopTime < hopSeconds)
                {
                    // Bật lên theo nửa hình sin, thân vươn cao lúc đầu rồi nén lại lúc rơi.
                    float u = hopTime / hopSeconds;
                    float stretch = Mathf.Sin(u * Mathf.PI * 2);
                    offset.y += hopHeight * Mathf.Sin(u * Mathf.PI);
                    scale.x *= 1 - .07f * stretch;
                    scale.y *= 1 + .13f * stretch;
                    scale.z *= 1 - .07f * stretch;
                }
            }
            if (feel.TouchFeedbackEnabled)
            {
                if (pressTime < feel.TouchPressSeconds)
                {
                    // Lò xo tắt dần: lún xuống rồi bật lên một nhịp, về đúng 1 khi hết thời gian.
                    float u = pressTime / feel.TouchPressSeconds;
                    float press = Mathf.Cos(u * Mathf.PI * 1.75f) * (1 - u) * (1 - u);
                    scale.x *= 1 - feel.TouchSquashLength * press;
                    scale.y *= 1 - feel.TouchSquashHeight * press;
                    scale.z *= 1 + feel.TouchSquashWidth * press;
                }
                offset.x += pull * feel.TouchLeanCells;
            }
            // +X là đầu xe: pitch dương chúi xuống => quay âm quanh Z. Roll quanh X, lắc đầu quanh Y.
            var rotation = Quaternion.Euler(roll, yaw, -pitch);
            visual.localPosition = offset + rotation * Vector3.Scale(visualPosition, scale);
            visual.localRotation = rotation * visualRotation;
            visual.localScale = Vector3.Scale(visualScale, scale);
            dirt.localPosition = offset + rotation * Vector3.Scale(dirtPosition, scale);
            dirt.localRotation = rotation * dirtRotation;
            dirt.localScale = Vector3.Scale(dirtScale, scale);
            for (int i = 0; i < wheels.Length; i++)
            {
                var wheel = wheels[i];
                if (wheel.Node == null) { continue; }
                float angle = feel.WheelsEnabled ? rollAngle / wheel.Radius * Mathf.Rad2Deg : 0;
                var turn = Quaternion.AngleAxis(angle, wheel.Axis);
                wheel.Node.localRotation = turn * wheel.Rotation;
                // FBX có thể đặt pivot ở gốc model. Giữ tâm bounds bánh đứng yên khi quay.
                var center = wheel.Rotation * Vector3.Scale(wheel.Center, wheel.Node.localScale);
                wheel.Node.localPosition = wheel.Position + center - turn * center;
            }
        }

        private static float EaseReturn(float elapsed, float duration)
        {
            float t = Mathf.Clamp01(elapsed / Mathf.Max(Mathf.Epsilon, duration));
            return (1 - t) * (1 - t);
        }

        public void ResetPose()
        {
            pitchTime = squashTime = mudTime = washTime = hitTime = wobbleTime = pressTime = hopTime = float.MaxValue;
            pull = pullTarget = 0;
            pitchDuration = 1;
            pitchAmount = rollAngle = wobbleAmount = 0;
            washDuration = 1;
            washSine = crawlWash = false;
            impactScale = 1;
            exiting = braking = false;
            if (visual != null)
            {
                visual.localPosition = visualPosition;
                visual.localRotation = visualRotation;
                visual.localScale = visualScale;
            }
            if (dirt != null)
            {
                dirt.localPosition = dirtPosition;
                dirt.localRotation = dirtRotation;
                dirt.localScale = dirtScale;
            }
            for (int i = 0; i < wheels.Length; i++)
            {
                var wheel = wheels[i];
                if (wheel.Node == null) { continue; }
                wheel.Node.localPosition = wheel.Position;
                wheel.Node.localRotation = wheel.Rotation;
            }
        }

        private void OnDisable() { ResetPose(); }
        private struct Wheel
        {
            public Transform Node;
            public Vector3 Position, Center, Axis;
            public Quaternion Rotation;
            public float Radius;
        }
    }
}
