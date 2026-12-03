using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 036: tia sáng bay từ ô booster tới thứ nó tác động (Đóng băng → đồng hồ), rồi nổ một vòng sáng ở đích.
    // Mắt người chơi đi theo tia từ nút tới kết quả nên hiểu "chạm nút này thì đồng hồ đứng".
    // Các Image đầu, đuôi, vòng sáng dựng sẵn trong scene; không tạo object lúc chạy, không chặn chạm.
    // Chỉ chạy Update trong lúc đang diễn (xong thì tự tắt component).
    // 040: FeelConfig có ảnh pháo hoa thì đầu tia là quả cầu tuyết, tới đích nổ chớp quanh đồng hồ và bung hạt tuyết.
    public sealed class BoosterBeam : MonoBehaviour
    {
        [SerializeField, Tooltip("Đầu tia.")] private Image head = null;
        [SerializeField, Tooltip("Các đốm đuôi, gần đầu trước; càng xa càng nhỏ và nhạt.")] private Image[] trail = System.Array.Empty<Image>();
        [SerializeField, Tooltip("Vòng sáng nổ ra ở đích.")] private Image flash = null;
        [SerializeField] private FeelConfig feel = null;

        private Vector2 from, to, control;
        private float age;
        // 040: hạt tuyết dùng lại; tạo một lần lúc Awake để lúc diễn không sinh object.
        private Image[] bits = System.Array.Empty<Image>();
        private Vector2[] bitVelocity;
        private float[] bitSize, bitSpin;

        public bool IsPlaying => enabled;
        public FeelConfig Feel => feel;

        // 040: pháo hoa còn đang bay, chưa nổ tới đích.
        public bool FireworkInFlight => enabled && bits.Length > 0 && age < feel.BeamSeconds;

        private bool Firework => feel != null && feel.FireworkBall != null && feel.FireworkFlash != null && feel.FireworkBits.Length > 0;

        private void Awake()
        {
            if (Firework)
            {
                BuildFirework();
            }

            Stop();
        }

        private void BuildFirework()
        {
            head.sprite = feel.FireworkBall;
            head.color = Color.white;
            if (flash != null)
            {
                flash.sprite = feel.FireworkFlash;
                flash.color = Color.white;
            }

            var sprites = feel.FireworkBits;
            for (int i = 0; i < trail.Length; i++)
            {
                if (trail[i] != null)
                {
                    trail[i].sprite = sprites[i % sprites.Length];
                    trail[i].color = Color.white;
                }
            }

            int count = feel.FireworkBitCount;
            bits = new Image[count];
            bitVelocity = new Vector2[count];
            bitSize = new float[count];
            bitSpin = new float[count];
            for (int i = 0; i < count; i++)
            {
                var item = new GameObject("040 Bit", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                item.layer = gameObject.layer;
                item.transform.SetParent(transform, false);
                bits[i] = item.GetComponent<Image>();
                bits[i].sprite = sprites[i % sprites.Length];
                bits[i].raycastTarget = false;
                bits[i].preserveAspect = true;
                bits[i].enabled = false;
                // Chia đều vòng tròn rồi lệch nhẹ, cỡ và tầm xa đổi theo chỉ số: lần nào cũng nổ đẹp như nhau.
                float angle = (i + Mathf.Repeat(i * .618f, 1) * .6f) / count * Mathf.PI * 2;
                bitVelocity[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Mathf.Lerp(.45f, 1, Mathf.Repeat(i * .382f, 1));
                bitSize[i] = Mathf.Lerp(feel.FireworkBitSize.x, feel.FireworkBitSize.y, Mathf.Repeat(i * .754f, 1));
                bitSpin[i] = (i % 2 == 0 ? 1 : -1) * Mathf.Lerp(40, 160, Mathf.Repeat(i * .291f, 1));
            }
        }

        // source/target là hai RectTransform bất kỳ trên cùng canvas; vị trí tính theo tâm của chúng.
        public void Play(RectTransform source, RectTransform target)
        {
            if (feel == null || head == null || source == null || target == null)
            {
                return;
            }

            // 040: bắn chồng lượt thì dọn hạt, chớp của lượt trước.
            Stop();
            from = LocalCenter(source);
            to = LocalCenter(target);
            var dir = to - from;
            var middle = (from + to) * .5f;
            var bow = dir.sqrMagnitude > .01f ? new Vector2(-dir.y, dir.x).normalized * feel.BeamArc : Vector2.zero;
            // Cong về phía giữa màn hình để tia không bay ra sát mép.
            control = (middle + bow).sqrMagnitude <= (middle - bow).sqrMagnitude ? middle + bow : middle - bow;
            age = 0;
            enabled = true;
            Pose();
        }

        public void Stop()
        {
            enabled = false;
            Hide(head);
            Hide(flash);
            for (int i = 0; i < trail.Length; i++)
            {
                Hide(trail[i]);
            }

            for (int i = 0; i < bits.Length; i++)
            {
                Hide(bits[i]);
            }
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            Pose();
        }

        private void Pose()
        {
            float flight = Mathf.Max(.05f, feel.BeamSeconds);
            float t = age / flight;
            var size = feel.BeamSize;
            bool firework = bits.Length > 0;
            if (firework)
            {
                size.x = feel.FireworkBallSize;
            }

            if (t < 1)
            {
                Place(head, Point(t), size.x, 1);
                for (int i = 0; i < trail.Length; i++)
                {
                    float behind = t - (i + 1) * feel.BeamTrailSpacing / flight;
                    if (behind <= 0)
                    {
                        Hide(trail[i]);
                        continue;
                    }

                    float fade = 1 - (i + 1f) / (trail.Length + 1);
                    Place(trail[i], Point(behind), Mathf.Lerp(size.y, size.y * .3f, 1 - fade), fade);
                }
            }
            else
            {
                Hide(head);
                for (int i = 0; i < trail.Length; i++)
                {
                    Hide(trail[i]);
                }
            }

            float flashSize = firework ? feel.FireworkFlashSize : feel.BeamFlashSize;
            float burst = (age - flight) / Mathf.Max(.05f, feel.BeamFlashSeconds);
            float scatter = firework ? (age - flight) / feel.FireworkSeconds : 1;
            if (burst >= 1 && scatter >= 1)
            {
                Stop();
                return;
            }

            if (burst > 0 && burst < 1 && flash != null)
            {
                Place(flash, to, Mathf.Lerp(flashSize * .35f, flashSize, Ease.OutCubic(burst)), 1 - burst * burst);
            }
            else
            {
                Hide(flash);
            }

            if (firework && scatter > 0)
            {
                Scatter(Mathf.Clamp01(scatter));
            }
        }

        // Hạt bung nhanh rồi chậm dần, rơi nhẹ, nửa sau mờ đi.
        private void Scatter(float t)
        {
            float out01 = Ease.OutCubic(t);
            float alpha = 1 - Mathf.Clamp01((t - .45f) / .55f);
            for (int i = 0; i < bits.Length; i++)
            {
                var at = to + bitVelocity[i] * (feel.FireworkSpread * out01) + Vector2.down * (feel.FireworkFall * t * t);
                Place(bits[i], at, bitSize[i] * Mathf.Lerp(.4f, 1, Mathf.Clamp01(t * 5)), alpha);
                bits[i].rectTransform.localRotation = Quaternion.Euler(0, 0, bitSpin[i] * t);
            }
        }

        // Đường cong bậc hai; t đi nhanh dần rồi hãm nhẹ khi tới đích.
        private Vector2 Point(float t)
        {
            float s = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));
            float u = 1 - s;
            return u * u * from + 2 * u * s * control + s * s * to;
        }

        private static void Place(Image image, Vector2 at, float size, float alpha)
        {
            if (image == null)
            {
                return;
            }

            image.enabled = true;
            // localPosition (không phải anchoredPosition) vì LocalCenter tính theo điểm pivot của object cha.
            image.rectTransform.localPosition = new Vector3(at.x, at.y, 0);
            image.rectTransform.sizeDelta = new Vector2(size, size);
            var color = image.color;
            color.a = Mathf.Clamp01(alpha);
            image.color = color;
        }

        private static void Hide(Image image)
        {
            if (image != null)
            {
                image.enabled = false;
            }
        }

        // Tâm của rect, tính trong hệ tọa độ của object này (các Image con neo giữa).
        private Vector2 LocalCenter(RectTransform rect)
        {
            var space = (RectTransform)transform;
            return space.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
        }
    }
}
