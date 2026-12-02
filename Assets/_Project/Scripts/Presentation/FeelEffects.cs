using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // Một prefab cho cả bãi; mỗi loại một ParticleSystem. Emit không sinh GameObject/material.
    public sealed class FeelEffects : MonoBehaviour
    {
        [SerializeField, Tooltip("Tia nước, circle_01.")] private ParticleSystem jets;
        [SerializeField, Tooltip("Hơi nước và bụi va, smoke_01 dùng chung.")] private ParticleSystem smoke;
        [SerializeField, Tooltip("Bọt cổng màu, circle_05.")] private ParticleSystem bubbles;
        [SerializeField, Tooltip("Lấp lánh, star_05.")] private ParticleSystem sparkles;
        [SerializeField, Tooltip("Pháo giấy dùng spark_05.")] private ParticleSystem confetti;
        private ParticleSystem[] systems;
        private ActionAnimator animator;
        private BoardView board;
        private Camera boardCamera;
        private FeelConfig feel;
        private VisualPalette palette;
        private Vector3 cameraOffset;
        private Vector3 appliedCameraPosition;
        private float shakeTime = float.MaxValue;
        private float shakeScale = 1;
        private const float JitterSizeMin = .5f, JitterSizeMax = 1.1f;
        private static readonly string[] Praise = { "Sạch bóng!", "Bóng loáng!", "Thơm tho!" };
        private PraisePopups praise;
        private RectTransform textLayer;
        private int praiseIndex;
        // 036: nước, bọt và sao ở hầm cổng nước; lưới của nó nằm ở gốc cảnh, tạo một lần.
        private WashShow wash;
        public WashShow Wash => wash;
        public int LiveCount
        {
            get
            {
                int count = 0;
                if (systems == null) { return 0; }
                for (int i = 0; i < systems.Length; i++)
                {
                    if (systems[i] != null) { count += systems[i].particleCount; }
                }
                return count;
            }
        }

        public void ConfigurePrefab(ParticleSystem water, ParticleSystem mist, ParticleSystem foam,
            ParticleSystem stars, ParticleSystem paper)
        {
            jets = water;
            smoke = mist;
            bubbles = foam;
            sparkles = stars;
            confetti = paper;
        }

        public void Initialize(ActionAnimator animation, BoardView view, Camera camera, FeelConfig config, VisualPalette colors)
        {
            Disconnect();
            animator = animation;
            board = view;
            boardCamera = camera;
            feel = config;
            palette = colors;
            systems = new[] { jets, smoke, bubbles, sparkles, confetti };
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] == null) { continue; }
                var main = systems[i].main;
                main.maxParticles = config.MaxLiveParticles;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.playOnAwake = false;
                var emission = systems[i].emission;
                emission.enabled = true;
                emission.rateOverTime = 0;
                emission.rateOverDistance = 0;
                emission.burstCount = 0;
                // Simulate điều khiển thời gian và tự pause. Hạt dùng cùng đồng hồ với animator.
                systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            animator.CarEventStarted += OnCarEvent;
            animator.Cancelled += Clear;
            animator.TunnelEntered += OnTunnelEntered;
            animator.TunnelLeft += OnTunnelLeft;
            if (wash == null) { wash = new GameObject("036 Wash Show").AddComponent<WashShow>(); }
            wash.Initialize(config, camera);
            Clear();
        }

        private void OnTunnelEntered(CarView car, WashStationView station, float crawl, float until)
        {
            if (wash != null && station.TryArches(out var front, out var back)) { wash.Begin(car, front, back, crawl, until); }
        }

        private void OnTunnelLeft(CarView car)
        {
            if (wash != null) { wash.Finish(car); }
        }

        private void OnCarEvent(CarView car, MoveEvent ev)
        {
            var direction = car.PositiveDirection * ev.Sign;
            var position = car.transform.position + direction * (car.Length * .5f);
            // Ô vòi xịt có trạm rửa (WashStationView) tự phun bọt suốt lượt bò qua: bỏ cú xịt chung cũ để khỏi phun hai lần.
            bool washedByStation = ev.Kind == MoveEventKind.Spray && board != null && board.HasWashStations;
            // 036: hầm cổng nước đã có màn rửa riêng thì bỏ cú xịt chung.
            washedByStation |= ev.Kind == MoveEventKind.Water && wash != null && wash.Ready && board != null && ev.Gate.HasValue
                && board.WashGateAt(ev.Gate.Value) != null;
            if ((ev.Kind == MoveEventKind.Water || ev.Kind == MoveEventKind.Spray) && feel.WaterParticlesEnabled && !washedByStation)
            {
                if (ev.Kind == MoveEventKind.Spray) { position = car.transform.position; }
                int jetCount = Mathf.RoundToInt(feel.Water.Count * feel.WaterJetRatio);
                Emit(jets, feel.Water, position, feel.WaterColor, jetCount, true);
                Emit(smoke, feel.Water, position, feel.SparkleColor, feel.Water.Count - jetCount);
            }
            else if (ev.Kind == MoveEventKind.Exit)
            {
                if (feel.GateParticlesEnabled)
                {
                    // 028: cú tóe nước ở cổng: phát trên thanh cổng, tỏa rộng, bong bóng pha trắng để nổi trên thẻ cùng màu.
                    var burst = position + Vector3.up * feel.ExitLift;
                    var foam = Color.Lerp(palette.Car(car.Color), Color.white, feel.ExitBubbleWhiten);
                    float spread = feel.ExitSpread, scale = feel.ExitScale, jitter = feel.ExitJitter;
                    Emit(jets, feel.Water, burst, feel.WaterColor, feel.Water.Count, true, spread, scale, jitter);
                    Emit(bubbles, feel.Bubbles, burst, foam, feel.Bubbles.Count, false, spread, scale, jitter);
                    Emit(sparkles, feel.Sparkles, burst, feel.SparkleColor, feel.Sparkles.Count, false, spread, scale, jitter);
                    // 030: thêm bọt trắng tóe từ đầu hai cọc chổi.
                    var posts = board != null && ev.Gate.HasValue ? board.ColorGateAt(ev.Gate.Value) : null;
                    if (posts != null && feel.GateFoamCount > 0)
                    {
                        Emit(bubbles, feel.Bubbles, posts.PostTop(false), Color.white, feel.GateFoamCount, false, 1.2f, 1, .12f);
                        Emit(bubbles, feel.Bubbles, posts.PostTop(true), Color.white, feel.GateFoamCount, false, 1.2f, 1, .12f);
                    }
                }
                if (feel.PopupTextEnabled) { ShowExitText(direction, position); }
            }
            else if (ev.Kind == MoveEventKind.Step && feel.MudDripsEnabled && car.HasMud)
            {
                // 014 bùn: xe bẩn nhỏ giọt bùn sau đuôi mỗi ô chạy qua (dùng chung pool hạt và trần MaxLiveParticles).
                var tail = car.transform.position - direction * (car.Length * .4f) + Vector3.up * .3f;
                Emit(smoke, feel.MudDrip, tail, palette.Mud, feel.MudDrip.Count);
            }
            else if (ev.Kind == MoveEventKind.Mud && feel.MudDripsEnabled)
            {
                // Lội vào vũng bùn: bùn bắn quanh thân.
                Emit(smoke, feel.MudSplash, car.transform.position + Vector3.up * .15f, palette.Mud, feel.MudSplash.Count);
            }
            else if (ev.Kind == MoveEventKind.Stop && IsImpact(ev.Reason))
            {
                // Va mạnh theo số ô xe vừa trượt; bị chặn ngay hoặc trượt 1 ô là mức nhẹ nhất.
                int slide = animator.LastSlideCells;
                float scale = feel.ImpactScale(slide);
                if (feel.ImpactParticlesEnabled)
                {
                    Emit(smoke, feel.Impact, position, feel.ImpactColor, Mathf.RoundToInt(feel.Impact.Count * scale));
                    int sparks = Mathf.RoundToInt(Mathf.Lerp(feel.ImpactSparksMin, feel.ImpactSparksMax, feel.ImpactPower(slide)));
                    Emit(sparkles, feel.Sparkles, position, feel.SparkleColor, sparks);
                }
                if (feel.ShakeEnabled && slide >= feel.ShakeMinCells)
                {
                    shakeTime = 0;
                    shakeScale = scale;
                }
            }
        }

        // Lớp HUD để vẽ chữ khen; trống thì không hiện chữ.
        public void SetTextLayer(RectTransform layer)
        {
            if (textLayer == layer) { return; }
            if (praise != null) { praise.Dispose(); }
            praise = null;
            textLayer = layer;
        }

        // Đặt lùi vào trong bãi so với cổng vừa ra, rồi đổi sang tọa độ màn hình.
        private void ShowExitText(Vector3 exitDirection, Vector3 gatePoint)
        {
            if (textLayer == null || boardCamera == null || board == null || board.Level == null || board.Theme == null) { return; }
            Vector3 local = board.transform.InverseTransformPoint(gatePoint - exitDirection * feel.PraiseInset);
            float limitX = Mathf.Max(0, board.Level.Cols * .5f - 1.1f);
            float limitZ = Mathf.Max(0, board.Level.Rows * .5f - .6f);
            local.x = Mathf.Clamp(local.x, -limitX, limitX);
            local.z = Mathf.Clamp(local.z, -limitZ, limitZ);
            local.y = 1.1f;
            if (praise == null) { praise = new PraisePopups(textLayer, board.Theme); }
            praise.Show(Praise[praiseIndex], boardCamera.WorldToScreenPoint(board.transform.TransformPoint(local)));
            praiseIndex = (praiseIndex + 1) % Praise.Length;
        }

        private static bool IsImpact(StopReason? reason)
        {
            return reason.HasValue && reason.Value != StopReason.Push;
        }

        // Rung camera bãi theo yêu cầu (vd đóng huy hiệu kỷ lục); scale là bội số của biên độ va nhẹ.
        public void Shake(float scale)
        {
            if (feel == null || !feel.ShakeEnabled || scale <= 0) { return; }
            shakeTime = 0;
            shakeScale = scale;
        }

        public void Celebrate()
        {
            if (feel == null || board == null || board.Level == null || !feel.ConfettiEnabled) { return; }
            Vector3 center = board.transform.TransformPoint(new Vector3(0, feel.ConfettiHeight, 0));
            int count = Mathf.Min(feel.Confetti.Count, feel.MaxLiveParticles - LiveCount);
            for (int i = 0; i < count; i++)
            {
                var spread = new Vector3(Random.Range(-1f, 1f) * board.Level.Cols, 0,
                    Random.Range(-1f, 1f) * board.Level.Rows) * feel.ConfettiSpread;
                Emit(confetti, feel.Confetti, center + board.transform.TransformVector(spread),
                    palette.Car((TileColor)(i % (int)TileColor.Water)), 1);
            }
        }

        private void Emit(ParticleSystem system, FeelConfig.ParticleFeel settings, Vector3 position, Color color,
            int requested, bool waterTint = false, float spread = 1, float scale = 1, float jitter = 0)
        {
            if (system == null) { return; }
            int count = Mathf.Min(requested, feel.MaxLiveParticles - LiveCount);
            var main = system.main;
            main.gravityModifier = settings.Gravity;
            var emit = new ParticleSystem.EmitParams
            {
                position = position,
                startLifetime = settings.Lifetime,
                startSize = settings.Size * scale,
                applyShapeToPosition = false
            };
            for (int i = 0; i < count; i++)
            {
                var horizontal = Random.insideUnitCircle * (feel.ParticleSpread * spread);
                emit.velocity = new Vector3(horizontal.x, 1, horizontal.y).normalized * settings.Speed;
                emit.startColor = waterTint && Random.value > feel.WaterTintRatio ? feel.SparkleColor : color;
                emit.rotation = Random.Range(0, 360f);
                if (jitter > 0)
                {
                    // Cú tóe: lệch chỗ sinh và to nhỏ khác nhau, nếu không mọi hạt chồng thành một quả cầu.
                    var offset = Random.insideUnitCircle * jitter;
                    emit.position = position + new Vector3(offset.x, 0, offset.y);
                    emit.startSize = settings.Size * scale * Random.Range(JitterSizeMin, JitterSizeMax);
                }
                system.Emit(emit, 1);
            }
        }

        // Xóa offset trước Update của bootstrap: FitCamera vẫn làm việc trên tư thế nền đúng.
        private void Update() { RestoreCamera(); }
        private void LateUpdate()
        {
            if (animator == null || feel == null) { return; }
            Advance(Time.unscaledDeltaTime);
        }
        public void Advance(float seconds)
        {
            RestoreCamera();
            if (animator == null || animator.Paused) { return; }
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null && systems[i].particleCount > 0) { systems[i].Simulate(seconds, false, false, false); }
            }
            if (praise != null) { praise.Advance(seconds, feel); }
            if (wash != null) { wash.Advance(seconds); }
            shakeTime += seconds;
            if (boardCamera != null && feel.ShakeEnabled && shakeTime < feel.ShakeSeconds)
            {
                float t = shakeTime / feel.ShakeSeconds;
                float phase = t * feel.ShakeCycles * Mathf.PI * 2;
                cameraOffset = Vector3.ClampMagnitude(boardCamera.transform.right * Mathf.Sin(phase) + boardCamera.transform.up * Mathf.Sin(phase * 2), 1) *
                    (feel.ShakeDistance * shakeScale * (1 - t));
                boardCamera.transform.position += cameraOffset;
                appliedCameraPosition = boardCamera.transform.position;
            }
        }

        private void RestoreCamera()
        {
            // FitCamera có thể đã ghi tư thế mới trong Update cùng frame; không trừ offset cũ vào tư thế mới.
            if (boardCamera != null && boardCamera.transform.position == appliedCameraPosition)
            {
                boardCamera.transform.position -= cameraOffset;
            }
            cameraOffset = Vector3.zero;
        }
        public void Clear()
        {
            RestoreCamera();
            shakeTime = float.MaxValue;
            shakeScale = 1;
            if (praise != null) { praise.Clear(); }
            if (wash != null) { wash.Clear(); }
            if (systems == null) { return; }
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    systems[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                    // Reset bộ mô phỏng ở t=0 rồi pause trước khi Emit, kể cả pool vừa tạo trong EditMode.
                    systems[i].Simulate(0, false, true, false);
                }
            }
        }
        private void Disconnect()
        {
            if (animator != null)
            {
                animator.CarEventStarted -= OnCarEvent;
                animator.Cancelled -= Clear;
                animator.TunnelEntered -= OnTunnelEntered;
                animator.TunnelLeft -= OnTunnelLeft;
            }
            Clear();
            animator = null;
        }
        private void OnDisable() { Disconnect(); }
        private void OnDestroy()
        {
            if (wash != null) { UnityObjects.Release(wash.gameObject); }
            if (praise != null) { praise.Dispose(); }
        }
    }
}
