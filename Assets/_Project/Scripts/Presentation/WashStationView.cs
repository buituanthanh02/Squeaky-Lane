using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 014: trạm rửa ở ô vòi xịt; 015: dùng chung cho hầm rửa ở cổng nước (WashGate_0). Chỉ là hình: chổi lăn quay và hệ hạt bọt khi xe bò qua; luật vẫn do Core quyết.
    // Prefab do Codex dựng (Art), Claude gắn script này. Tìm phần tử theo tên để prefab không phải gán tay:
    //   "Roller N|S|E|W" có con "Spin" (quay quanh trục dọc cạnh: N/S theo X, E/W theo Z của trạm),
    //   các ParticleSystem con (Spray N|S|E|W) phun bọt vào tâm ô.
    public sealed class WashStationView : MonoBehaviour
    {
        private sealed class Roller
        {
            public Transform Spin;
            public Quaternion Rest;
            public Vector3 Axis;
        }

        private readonly List<Roller> rollers = new List<Roller>(4);
        private ParticleSystem[] sprays = System.Array.Empty<ParticleSystem>();
        private float remaining, speed, angle, spinTarget;
        private bool built;
        // 028: bong bóng bay lên từ mái. Lúc trống chỉ rỉ ít, có xe thì mưa bong bóng. Trạm không có hệ này (hầm rửa) thì bỏ qua.
        private const int RainParticles = 48;
        private const float RainSpread = 3.2f;
        private ParticleSystem bubbles;
        private ParticleSystem.MinMaxCurve bubbleSize;
        private int bubbleLimit;
        private float bubbleRadius, bubbleAngle;
        private FeelConfig feel;
        private float rain;

        public bool IsRaining => rain > 0;
        public bool IsActive => remaining > 0;
        // 023: mái che xe đang đi qua; xe đứng lại bên dưới thì mái mờ đi để không giấu mất thế cờ.
        private MechanicOcclusion roof;
        public bool SeeThrough => roof != null && roof.IsFaded;
        public void SetSeeThrough(bool value)
        {
            Build();
            if (roof != null) { roof.SetFaded(value); }
        }
        public int RollerCount { get { Build(); return rollers.Count; } }

        // 036: tâm hai vòm của hầm rửa ("Arch Front" sát bãi, "Arch Back" ngoài thảm); hình khác hầm thì không có.
        public bool TryArches(out Vector3 front, out Vector3 back)
        {
            front = back = transform.position;
            Renderer near = null, far = null;
            foreach (var item in GetComponentsInChildren<Renderer>(true))
            {
                if (item.name == "Arch Front") { near = item; }
                else if (item.name == "Arch Back") { far = item; }
            }

            if (near == null || far == null) { return false; }
            front = near.bounds.center;
            back = far.bounds.center;
            return true;
        }

        private void Awake() { Build(); }

        // Tạo danh sách chổi và hệ hạt một lần; gọi lại không làm gì.
        private void Build()
        {
            if (built) { return; }
            built = true;
            roof = GetComponent<MechanicOcclusion>();
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Spin" || t.parent == null || !t.parent.name.StartsWith("Roller ", System.StringComparison.Ordinal)) { continue; }
                string side = t.parent.name.Substring("Roller ".Length);
                Vector3 axis;
                if (side == "N" || side == "S" || side == "E" || side == "W")
                {
                    // Trạm rửa 014: trục theo cạnh của trạm (N/S dọc X, E/W dọc Z).
                    var stationAxis = side == "E" || side == "W" ? Vector3.forward : Vector3.right;
                    axis = t.parent.InverseTransformDirection(transform.TransformDirection(stationAxis)).normalized;
                }
                else
                {
                    // Hầm rửa 015 (Roller L/R/Top): mỗi Spin quay quanh trục X của chính nó (chổi đứng hay ngang đều được).
                    axis = (t.localRotation * Vector3.right).normalized;
                }
                rollers.Add(new Roller { Spin = t, Rest = t.localRotation, Axis = axis });
            }
            // "Idle Bubbles" của mái trạm tự chạy suốt, không thuộc nhóm vòi phun theo lượt rửa.
            var idle = System.Array.Find(GetComponentsInChildren<ParticleSystem>(true), item => item.name == "Idle Bubbles");
            if (idle != null)
            {
                bubbles = idle;
                bubbleSize = idle.main.startSize;
                bubbleLimit = idle.main.maxParticles;
                bubbleRadius = idle.shape.radius;
                bubbleAngle = idle.shape.angle;
            }

            sprays = System.Array.FindAll(GetComponentsInChildren<ParticleSystem>(true), item => item.name != "Idle Bubbles");
            for (int i = 0; i < sprays.Length; i++)
            {
                var main = sprays[i].main;
                main.playOnAwake = false;
                sprays[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        // Lớp nối đưa số cảm giác vào một lần khi dựng bãi; chưa gọi thì mái giữ nhịp bong bóng của prefab.
        public void Configure(FeelConfig config)
        {
            Build();
            feel = config;
            rain = 0;
            Bubble(false);
        }

        private void Bubble(bool raining)
        {
            if (bubbles == null || feel == null) { return; }
            float scale = raining ? feel.WashRainBubbleSize : feel.WashIdleBubbleSize;
            var main = bubbles.main;
            main.startSize = new ParticleSystem.MinMaxCurve(bubbleSize.constantMin * scale, bubbleSize.constantMax * scale);
            main.maxParticles = raining ? Mathf.Max(bubbleLimit, RainParticles) : bubbleLimit;
            var emission = bubbles.emission;
            emission.rateOverTime = raining ? feel.WashRainBubbleRate : feel.WashIdleBubbleRate;
            var shape = bubbles.shape;
            shape.radius = raining ? bubbleRadius * RainSpread : bubbleRadius;
            shape.angle = raining ? Mathf.Min(60, bubbleAngle * 1.8f) : bubbleAngle;
        }

        // Xe bắt đầu bò qua ô: quay chổi và xịt trong `seconds` giây (hạt còn bay nốt sau đó).
        public void Begin(float seconds, float spinDegreesPerSecond)
        {
            Build();
            remaining = Mathf.Max(0, seconds);
            spinTarget = spinDegreesPerSecond;
            for (int i = 0; i < sprays.Length; i++) { sprays[i].Play(true); }
            if (bubbles != null && feel != null && remaining > 0)
            {
                rain = remaining + feel.WashRainTailSeconds;
                Bubble(true);
                bubbles.Play(false);
                bubbles.Emit(feel.WashRainBurst);
            }

            enabled = true;
        }

        // Hoàn tác/Chơi lại: tắt ngay, xóa hạt, chổi về tư thế nghỉ.
        public void Cancel()
        {
            Build();
            remaining = 0;
            speed = 0;
            angle = 0;
            spinTarget = 0;
            for (int i = 0; i < sprays.Length; i++) { sprays[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); }
            Calm(true);
            Apply();
        }

        // Dùng đồng hồ không scale như animator; chổi tăng/giảm tốc mềm để trông nặng tay, không giật.
        private void Update() { Advance(Time.unscaledDeltaTime); }

        public void Advance(float seconds)
        {
            if (seconds < 0 || float.IsNaN(seconds)) { return; }
            Build();
            if (remaining > 0)
            {
                remaining -= seconds;
                if (remaining <= 0)
                {
                    remaining = 0;
                    for (int i = 0; i < sprays.Length; i++) { sprays[i].Stop(true, ParticleSystemStopBehavior.StopEmitting); }
                }
            }
            if (rain > 0)
            {
                rain -= seconds;
                if (rain <= 0) { Calm(false); }
            }

            float goal = remaining > 0 ? spinTarget : 0;
            speed = Mathf.MoveTowards(speed, goal, Mathf.Max(1, spinTarget) * 6 * seconds);
            angle = Mathf.Repeat(angle + speed * seconds, 360);
            Apply();
            if (remaining <= 0 && speed <= 0.01f && rain <= 0) { enabled = false; }
        }

        // Về nhịp rỉ nhẹ; `clear` (Hoàn tác, Chơi lại) xóa luôn đám bong bóng đang bay.
        private void Calm(bool clear)
        {
            rain = 0;
            if (bubbles == null || feel == null) { return; }
            Bubble(false);
            if (!clear) { return; }
            bubbles.Clear(false);
            if (bubbles.gameObject.activeInHierarchy) { bubbles.Play(false); }
        }

        private void Apply()
        {
            for (int i = 0; i < rollers.Count; i++)
            {
                var roller = rollers[i];
                if (roller.Spin == null) { continue; }
                roller.Spin.localRotation = Quaternion.AngleAxis(angle, roller.Axis) * roller.Rest;
            }
        }

        private void OnDisable()
        {
            // Object bị tắt giữa lúc rửa (đổi màn/ẩn bãi): không để hạt phát tiếp.
            remaining = 0;
            speed = 0;
            rain = 0;
            Bubble(false);
        }
    }
}
