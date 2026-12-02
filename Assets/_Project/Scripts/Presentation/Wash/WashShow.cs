using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 036: màn rửa ở hầm cổng nước: nước phun từ hai vòm, bọt lan từ đầu tới đuôi xe, rồi bọt bung và sao nổ khi xe sạch.
    // Chỉ là hình, chạy theo đồng hồ của người gọi (tạm dừng thì đứng). Số chỉnh ở FeelConfig.WashShow.
    public sealed class WashShow : MonoBehaviour
    {
        private const int MaxWashes = 4;
        // Nhịp phun: mỗi nhịp 8 tia từ hai vòm, một màn giọt trước vòm và một đám hơi.
        private const float WaterTicksPerSecond = 25;
        private const int JetsPerTick = 8, CurtainPerTick = 4;
        // Nước tắt trước khi xe lùi ra tới nơi; bọt phủ kín sau hơn nửa quãng xe bò.
        private const float SprayStopEarly = .12f, FoamDelay = .12f, FoamSpreadShare = .55f;

        private static readonly Color32 White = new Color32(255, 255, 255, 255);
        private static readonly Color32 Jet = new Color32(153, 217, 255, 204);
        private static readonly Color32 Curtain = new Color32(166, 224, 255, 166);
        private static readonly Color32 Spray = new Color32(255, 255, 255, 242);
        private static readonly Color32 Mist = new Color32(255, 255, 255, 97);
        private static readonly Color32 Flash = new Color32(255, 247, 204, 179);
        private static readonly Color32 Ring = new Color32(255, 237, 184, 204);

        private sealed class Wash
        {
            public readonly List<Vector3> Foam = new List<Vector3>(160), Surface = new List<Vector3>(1024);
            public readonly List<float> Need = new List<float>(160);
            public CarView Car;
            public Vector3 Front, Back, Along, Across;
            public float Start, Crawl, End, Water, Bubbles;
            public bool Active;
            public int Id;
        }

        private readonly Wash[] washes = new Wash[MaxWashes];
        private WashSpriteBatch batch;
        private WashShowSettings settings;
        private Camera view;
        private MeshRenderer output;
        private System.Random random = new System.Random(11);
        private float clock;
        private int nextId;

        public bool Ready => batch != null && settings != null && settings.Ready && view != null;
        public int SpriteCount => batch != null ? batch.Count : 0;
        public int ActiveWashes
        {
            get
            {
                int active = 0;
                for (int i = 0; i < washes.Length; i++) { if (washes[i] != null && washes[i].Active) { active++; } }
                return active;
            }
        }

        public void Initialize(FeelConfig config, Camera camera)
        {
            settings = config != null ? config.WashShow : null;
            view = camera;
            Clear();
            if (settings == null || !settings.Ready) { return; }
            if (batch == null || batch.Capacity != settings.capacity)
            {
                if (batch != null) { batch.Dispose(); }
                batch = new WashSpriteBatch(settings.capacity);
            }

            var filter = GetComponent<MeshFilter>();
            if (filter == null) { filter = gameObject.AddComponent<MeshFilter>(); }
            filter.sharedMesh = batch.Mesh;
            if (output == null) { output = gameObject.AddComponent<MeshRenderer>(); }
            output.sharedMaterials = new[] { settings.spriteMaterial, settings.glowMaterial };
            output.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            output.receiveShadows = false;
            for (int i = 0; i < washes.Length; i++) { if (washes[i] == null) { washes[i] = new Wash(); } }
        }

        // `front`, `back` là tâm hai vòm của hầm (vòm sát bãi trước). `crawl` là lúc xe bò vào, `until` là lúc xe lùi ra tới nơi.
        public void Begin(CarView car, Vector3 front, Vector3 back, float crawl, float until)
        {
            if (!Ready || car == null) { return; }
            var wash = Free(car);
            wash.Car = car;
            wash.Active = true;
            wash.Id = ++nextId;
            wash.Front = front;
            wash.Back = back;
            wash.Along = (back - front).normalized;
            wash.Across = Vector3.Cross(Vector3.up, wash.Along);
            wash.Start = clock;
            wash.Crawl = crawl;
            wash.End = until;
            wash.Water = 1;
            wash.Bubbles = 0;

            var eyes = car.Eyes != null && car.Eyes.Shown ? car.Eyes.GetComponent<Renderer>() : null;
            CarFoamPoints.Pick(car.transform, car.BodyRenderer, eyes != null ? eyes.bounds : (Bounds?)null,
                view.transform.right, view.transform.up, -view.transform.forward, settings.eyeClearance, settings.foamCount, random,
                wash.Foam, wash.Surface);
            // Điểm gần đầu đi vào hầm dính bọt trước.
            var heading = car.transform.InverseTransformDirection(wash.Along).normalized;
            float low = float.MaxValue, high = float.MinValue;
            foreach (var point in wash.Foam) { float along = Vector3.Dot(point, heading); low = Mathf.Min(low, along); high = Mathf.Max(high, along); }
            wash.Need.Clear();
            foreach (var point in wash.Foam)
            {
                wash.Need.Add((high - Vector3.Dot(point, heading)) / Mathf.Max(.01f, high - low) + Range(-.08f, .08f));
            }
        }

        // Xe vừa lùi ra sạch: bọt bung, vòng sáng, sao và ánh lấp lánh.
        public void Finish(CarView car)
        {
            if (!Ready) { return; }
            for (int i = 0; i < washes.Length; i++)
            {
                if (washes[i].Active && washes[i].Car == car) { Celebrate(washes[i]); }
            }
        }

        public void Advance(float seconds)
        {
            if (!Ready || seconds < 0) { return; }
            clock += seconds;
            for (int i = 0; i < washes.Length; i++)
            {
                var wash = washes[i];
                if (!wash.Active) { continue; }
                if (wash.Car == null) { wash.Active = false; continue; }
                float age = clock - wash.Start;
                if (age < wash.End - SprayStopEarly) { Water(wash, seconds); Bubbles(wash, seconds); }
                Foam(wash, age);
                // Không ai báo xong (xe bị cẩu, đổi màn giữa chừng) thì tự bung để bọt không đọng lại.
                if (age > wash.End + 1) { Celebrate(wash); }
            }

            batch.Expire(clock);
            batch.Draw(clock, view.transform.right, view.transform.up, -view.transform.forward);
        }

        public void Clear()
        {
            for (int i = 0; i < washes.Length; i++) { if (washes[i] != null) { washes[i].Active = false; washes[i].Car = null; } }
            if (batch != null) { batch.Clear(); }
            clock = 0;
            random = new System.Random(11);
        }

        private void OnDestroy() { if (batch != null) { batch.Dispose(); batch = null; } }

        // Xe rửa lại thì dùng lại chỗ của nó; hết chỗ thì lấy lượt cũ nhất.
        private Wash Free(CarView car)
        {
            Wash oldest = washes[0];
            for (int i = 0; i < washes.Length; i++)
            {
                if (washes[i].Active && washes[i].Car == car) { Celebrate(washes[i]); return washes[i]; }
            }

            for (int i = 0; i < washes.Length; i++)
            {
                if (!washes[i].Active) { return washes[i]; }
                if (washes[i].Start < oldest.Start) { oldest = washes[i]; }
            }

            Celebrate(oldest);
            return oldest;
        }

        private void Water(Wash wash, float seconds)
        {
            wash.Water += seconds * WaterTicksPerSecond * settings.waterDensity;
            while (wash.Water >= 1)
            {
                wash.Water -= 1;
                float car = Vector3.Dot(wash.Car.transform.position - wash.Front, wash.Along);
                float depth = Vector3.Distance(wash.Front, wash.Back);
                for (int n = 0; n < JetsPerTick; n++)
                {
                    bool near = n % 2 == 0;
                    var from = (near ? wash.Front : wash.Back) + wash.Across * Range(-.5f, .5f) + Vector3.up * Range(-.07f, .08f);
                    float reach = near ? Range(car - .7f, .55f) : Range(.05f, depth - .05f);
                    var to = wash.Front + wash.Along * reach + wash.Across * Range(-.35f, .35f) + Vector3.down * Range(.42f, .67f);
                    float speed = Range(2.4f, 3.2f);
                    var velocity = (to - from).normalized * speed;
                    float life = Mathf.Max(.08f, Vector3.Distance(from, to) / speed);
                    float delay = Range(0, .04f);

                    var streak = Make(WashSprite.Streak, WashLayer.Water, from, velocity, Range(.24f, .36f), Range(.2f, .3f), life, delay);
                    streak.Color = Jet; streak.Align = true; streak.Stretch = 1.2f; streak.Lift = .8f;
                    batch.Add(streak);
                    var drop = Make(WashSprite.Drop, WashLayer.Water, from, velocity * Range(.8f, 1.05f), Range(.07f, .12f), Range(.06f, .1f), life, delay);
                    drop.Color = Spray; drop.Lift = .85f;
                    batch.Add(drop);
                    if (!near) { continue; }
                    var splash = Make(WashSprite.Drop, WashLayer.Water, to,
                        new Vector3(Range(-1.1f, 1.1f), Range(.8f, 2), Range(-1, 1)), Range(.08f, .14f), .04f, Range(.22f, .4f), delay + life * .85f);
                    splash.Gravity = 7; splash.Lift = 1;
                    batch.Add(splash);
                }

                for (int n = 0; n < CurtainPerTick; n++)
                {
                    var from = wash.Front + wash.Across * (-.45f + n * .3f + Range(-.12f, .12f)) + Vector3.down * .04f;
                    var drop = Make(WashSprite.Drop, WashLayer.Water, from, Vector3.down * 3, Range(.08f, .13f), .08f, .24f, Range(0, .04f));
                    drop.Color = Spray; drop.Lift = 1.1f;
                    batch.Add(drop);
                    if (n % 2 != 0) { continue; }
                    var streak = Make(WashSprite.Streak, WashLayer.Water, from, Vector3.down * 3, Range(.22f, .3f), .22f, .22f, 0);
                    streak.Color = Curtain; streak.Align = true; streak.Stretch = 1; streak.Lift = 1.05f;
                    batch.Add(streak);
                }

                var at = wash.Front + wash.Along * Range(-.15f, depth + .05f) + wash.Across * Range(-.6f, .6f) + Vector3.down * .67f;
                var mist = Make(WashSprite.Mist, WashLayer.Mist, at, new Vector3(Range(-.25f, .2f), Range(.2f, .7f), 0),
                    Range(.4f, .6f), Range(.95f, 1.3f), .55f, 0);
                mist.Color = Mist; mist.FadeIn = .12f; mist.Lift = 1.3f;
                batch.Add(mist);
            }
        }

        private void Bubbles(Wash wash, float seconds)
        {
            wash.Bubbles += seconds * settings.bubblesPerSecond;
            while (wash.Bubbles >= 1)
            {
                wash.Bubbles -= 1;
                var at = wash.Car.transform.position + new Vector3(Range(-.8f, 1), Range(.4f, .8f), Range(-.4f, .4f));
                var bubble = Make(WashSprite.Bubble, WashLayer.Bubble, at, new Vector3(Range(-.4f, .4f), Range(.4f, 1), Range(-.2f, .2f)),
                    Range(.14f, .3f), Range(.2f, .36f), Range(.7f, 1.1f), 0);
                bubble.FadeIn = .15f; bubble.Lift = 1.4f;
                batch.Add(bubble);
            }
        }

        private void Foam(Wash wash, float age)
        {
            if (age < FoamDelay) { return; }
            float reached = Mathf.Clamp01((age - FoamDelay) / Mathf.Max(.05f, wash.Crawl * FoamSpreadShare));
            if (age > wash.Crawl) { reached = 2; }
            for (int i = 0; i < wash.Need.Count; i++)
            {
                if (wash.Need[i] > reached) { continue; }
                wash.Need[i] = float.MaxValue;
                float size = Range(settings.foamSize.x, settings.foamSize.y);
                AddFoam(wash, wash.Foam[i], size, .16f, .45f);
                if (random.NextDouble() < .6)
                {
                    var beside = wash.Foam[i] + new Vector3(Range(-.12f, .12f), Range(-.02f, .08f), Range(-.1f, .1f));
                    AddFoam(wash, beside, size * Range(.42f, .55f), .2f, .5f);
                }
            }
        }

        private void AddFoam(Wash wash, Vector3 local, float size, float pop, float lift)
        {
            var foam = Make(WashSprite.Foam, WashLayer.Foam, local, Vector3.zero, size, size, WashSpriteBatch.Held, 0);
            foam.Follow = wash.Car.transform; foam.FadeIn = pop; foam.Pop = true; foam.Lift = lift; foam.Owner = wash.Id;
            batch.Add(foam);
        }

        private void Celebrate(Wash wash)
        {
            wash.Active = false;
            if (wash.Car == null) { return; }
            var car = wash.Car.transform;
            var right = view.transform.right;
            var up = view.transform.up;
            var middle = car.position + Vector3.up * .25f;

            // Bọt đang bám trên xe văng ra theo hướng từ giữa xe.
            for (int i = 0; i < batch.Count; i++)
            {
                var foam = batch[i];
                if (foam.Owner != wash.Id || foam.Life < WashSpriteBatch.Held || foam.Follow == null) { continue; }
                var at = foam.Follow.TransformPoint(foam.Position);
                var offset = at - middle;
                var outward = (right * Vector3.Dot(offset, right) + up * Vector3.Dot(offset, up)).normalized;
                foam.Follow = null; foam.Position = at;
                foam.Velocity = outward * Range(1.6f, 3.6f) + up * Range(.2f, 1.4f);
                foam.Born = clock; foam.Life = Range(.35f, .6f); foam.EndSize = foam.Size * .35f;
                foam.Gravity = 4; foam.Pop = false; foam.FadeIn = 0; foam.Lift = .8f;
                batch[i] = foam;
            }

            for (int n = 0; n < 10; n++)
            {
                var bubble = Make(WashSprite.Bubble, WashLayer.Bubble, middle, right * Range(-2, 2) + up * Range(-.4f, 2.2f),
                    Range(.18f, .34f), Range(.1f, .2f), Range(.5f, .9f), 0);
                bubble.Lift = 1.3f;
                batch.Add(bubble);
            }

            var flash = Make(WashSprite.Mist, WashLayer.Glow, middle, Vector3.zero, 1.6f, 3, .22f, 0);
            flash.Color = Flash; flash.Lift = 1.5f;
            batch.Add(flash);
            if (settings.ringSize > 0)
            {
                var ring = Make(WashSprite.Ring, WashLayer.Glow, middle, Vector3.zero, .9f, settings.ringSize, .42f, 0);
                ring.Color = Ring; ring.Lift = 1.6f;
                batch.Add(ring);
            }

            for (int n = 0; n < settings.starCount; n++)
            {
                float angle = (float)n / settings.starCount * Mathf.PI * 2 + Range(-.15f, .15f);
                var direction = right * (Mathf.Cos(angle) * 1.25f) + up * Mathf.Sin(angle);
                var star = Make(WashSprite.Star, WashLayer.Star, middle + direction * .35f, direction * Range(5.5f, 8),
                    n % 3 == 0 ? .62f : .42f, .2f, Range(.65f, .85f), Range(0, .05f));
                star.Drag = 5.5f; star.Angle = Range(-30, 30); star.Spin = Range(-220, 220); star.Gravity = .8f; star.Lift = 1.7f;
                batch.Add(star);
            }

            for (int n = 0; n < settings.glintCount && wash.Surface.Count > 0; n++)
            {
                var glint = Make(WashSprite.Glint, WashLayer.Glow, wash.Surface[random.Next(wash.Surface.Count)], Vector3.zero,
                    Range(.5f, .85f), 0, Range(.3f, .42f), .08f + n * .05f);
                glint.Follow = car; glint.Twinkle = true; glint.Spin = Range(-90, 90); glint.Lift = 1.8f;
                batch.Add(glint);
            }
        }

        private WashParticle Make(WashSprite sprite, WashLayer layer, Vector3 position, Vector3 velocity, float size, float endSize,
            float life, float delay) => new WashParticle
        {
            Sprite = sprite, Layer = layer, Position = position, Velocity = velocity, Color = White,
            Size = size, EndSize = endSize, Born = clock + delay, Life = life, Stretch = 1
        };

        private float Range(float min, float max) => min + (float)random.NextDouble() * (max - min);
    }
}
