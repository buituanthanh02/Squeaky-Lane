using System;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    public sealed class CarView : MonoBehaviour
    {
        [SerializeField, Tooltip("Model nguồn đã bù hướng/cỡ ở con; không đặt collider trong đây.")] private Transform modelRoot;
        [SerializeField, Tooltip("Lớp bùn riêng, nằm trên mái xe.")] private Renderer mudOverlay;
        [SerializeField, Min(2), Tooltip("Footprint prefab: 2 cho xe thường, 3 cho xe tải.")] private int footprintLength = 2;
        private Renderer[] modelRenderers;
        private Renderer blockBody;
        private BoxCollider footprint;
        private MaterialPropertyBlock block;
        private VisualPalette palette;
        private CarCatalog catalog;
        private Action<TileColor, bool> missing;
        private GameObject sourcePrefab;
        private Transform numberLabel;
        private TileColor lastColor;
        private bool truck, appearanceReady;
        private CarBody body;
        private FeelConfig feel;
        private int lastDirt = -1;
        private float mudAlpha, mudFadeTime;
        private bool fadingMud;
        private ContactShadowView contactShadow;
        private CarRoadFx roadFx;
        // 029: mắt trên kính, con của lưới thân nên nhún nghiêng theo xe và mất theo hình xe khi đổi màu.
        private CarEyes eyes;
        public CarEyes Eyes => eyes;
        // 036: phần lưới lớn nhất của hình xe, để rải bọt và ánh lấp lánh khi rửa.
        // 036: các lưới của hình xe (thân, bánh), để dựng bản sao mờ cho xem trước Hoàn tác. Null khi xe dùng khối dự phòng.
        public Renderer[] ModelRenderers => modelRenderers;
        public Renderer BodyRenderer
        {
            get
            {
                Renderer largest = null;
                float most = -1;
                for (int i = 0; modelRenderers != null && i < modelRenderers.Length; i++)
                {
                    if (modelRenderers[i] == null) { continue; }
                    var size = modelRenderers[i].bounds.size;
                    float volume = size.x * size.y * size.z;
                    if (volume > most) { most = volume; largest = modelRenderers[i]; }
                }

                return largest;
            }
        }
        // 036: vừa rửa sạch ở hầm: xe nảy lên và vệt sáng quét qua sơn.
        private CarShine shine;
        public void Celebrate()
        {
            if (feel == null || !feel.WashShow.enabled) { return; }
            var show = feel.WashShow;
            if (body != null) { body.Hop(show.hopHeight, show.hopSeconds); }
            if (shine == null) { shine = new CarShine(); }
            shine.Play(modelRenderers, show.shineMaterial, show.shineSeconds);
        }
        // 030: viền đường bao của xe; ngón đang chạm thì thêm vòng sáng, giữ thêm một chút sau khi nhả.
        private CarOutlineStyle outlineStyle;
        private CarOutline outline;
        private bool held;
        private float highlightLeft;
        public bool Highlighted => held || highlightLeft > 0;
        private void BuildOutline()
        {
            if (outlineStyle == null || !outlineStyle.Ready || modelRenderers == null || sourcePrefab == null) { return; }
            if (outline == null) { outline = new CarOutline(outlineStyle, Index); }
            outline.Build(modelRenderers, lastColor, "wheel");
        }
        private void OnDestroy()
        {
            if (outline != null) { outline.Dispose(); }
        }
        // 014 bùn kiểu D: mudOverlay có thể là cục bùn khối (prefab FeelConfig) thay cho tấm phẳng của prefab xe.
        private bool mudIsBlob;
        private Material mudSolid;
        private float fadeDuration = 1;
        // 022: bùn dạng lớp phủ, vẽ lại đúng lưới xe nên dính sát thân. Mỗi phần lưới có một renderer phủ đi kèm.
        private const string MudSkinName = "MudSkin";
        private static readonly int MudAmountId = Shader.PropertyToID("_Amount"), MudSizeId = Shader.PropertyToID("_CarSize"),
            MudSeedId = Shader.PropertyToID("_MudSeed"), MudRowXId = Shader.PropertyToID("_CarFromMesh0"),
            MudRowYId = Shader.PropertyToID("_CarFromMesh1"), MudRowZId = Shader.PropertyToID("_CarFromMesh2");
        private readonly System.Collections.Generic.List<Renderer> mudSkins = new System.Collections.Generic.List<Renderer>();
        private float skinAmount = -1;
        private bool UsesMudSkin => feel != null && feel.MudOverlayMaterial != null;
        public TileColor Color => lastColor;
        // Xe đang mang bùn (chưa rửa); FeelEffects dùng để thả giọt bùn khi chạy.
        public bool HasMud => lastDirt > 0 && !fadingMud;
        public int Index { get; private set; }
        public int Length { get; private set; }
        // Đầu xe đang quay ngược trục dương (sau khi xoay trên bàn). Luật và thao tác chạm vẫn tính theo trục dương.
        public bool Reversed { get; private set; }
        public void SetReversed(bool value) { Reversed = value; }
        private int Facing => Reversed ? -1 : 1;
        public Vector3 PositiveDirection => transform.right * Facing;
        // 028: bóng đổ đúng dáng; gắn lại mỗi khi dựng hình xe mới (đổi màu đổi cả dáng).
        private Material castMaterial;
        private void CastShadow()
        {
            if (castMaterial == null || modelRenderers == null) { return; }
            foreach (var renderer in modelRenderers)
            {
                if (renderer != null) { PlanarShadow.Cast(renderer.GetComponent<MeshFilter>(), castMaterial); }
            }
        }
        // 040: xe con giữ tỉ lệ gốc nên hình ngắn hơn số ô nó chiếm. Đo một lần từ lưới thân và bánh.
        private float visualLength;
        public float VisualLength
        {
            get
            {
                if (visualLength > 0) { return visualLength; }
                float low = float.MaxValue, high = float.MinValue;
                for (int i = 0; modelRenderers != null && i < modelRenderers.Length; i++)
                {
                    var filter = modelRenderers[i] != null ? modelRenderers[i].GetComponent<MeshFilter>() : null;
                    if (filter == null || filter.sharedMesh == null) { continue; }
                    var toCar = ToCar(filter.transform);
                    var box = filter.sharedMesh.bounds;
                    for (int corner = 0; corner < 8; corner++)
                    {
                        var sign = new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1);
                        float x = toCar.MultiplyPoint3x4(box.center + Vector3.Scale(box.extents, sign)).x;
                        low = Mathf.Min(low, x);
                        high = Mathf.Max(high, x);
                    }
                }

                // Xe khối dự phòng không có lưới đo được: coi như dài bằng vùng chiếm chỗ.
                visualLength = high > low ? high - low : Length - .18f;
                return visualLength;
            }
        }
        // Khoảng trống từ đầu hình tới mép ô cuối xe chiếm.
        public float NoseGap => Mathf.Max(0, (Length - VisualLength) * .5f);
        // 040: bóng dài đúng bằng hình xe. Hình xe nạp sau khi gắn bóng nên phải chỉnh lại lúc đó.
        private UiTheme shadowTheme;
        private Vector2 ShadowSize() => new Vector2(Mathf.Min(Length * shadowTheme.CarShadowLengthRatio, VisualLength),
            shadowTheme.CarShadowWidth) * shadowTheme.CarShadowScale;
        public void ConfigureShadow(UiTheme theme)
        {
            if (theme == null) { return; }
            castMaterial = theme.CarCastShadow ? theme.PlanarShadowMaterial : null;
            CastShadow();
            outlineStyle = theme.CarOutline;
            BuildOutline();
            shadowTheme = theme;
            if (contactShadow != null) { return; }
            contactShadow = ContactShadowView.Attach(transform, theme, ShadowSize(),
                LotSurfaceView.Top, default, theme.CarShadowOffset, theme.CarShadowMaterial);
        }
        public void ConfigureFeel(FeelConfig config)
        {
            feel = config;
            body = GetComponent<CarBody>();
            if (body == null) { body = gameObject.AddComponent<CarBody>(); }
            SwapMudBlob();
            BuildMudSkins();
            BuildEyes();
            BindBody();
            // Vệt bánh/đèn dựng một lần cho mỗi xe; thân dài Length - 0,2 ô như bao chiếm chỗ của ActionAnimator.
            if (roadFx == null && config != null) { roadFx = new CarRoadFx(transform, config, Mathf.Min(Length - .2f, VisualLength), LotSurfaceView.Top); }
        }
        // 014: tốc độ có dấu đã chuẩn hóa (+1 chạy tới hết tốc, -1 lùi hết tốc); ActionAnimator gọi mỗi frame.
        public void Drive(float signedSpeed) { if (roadFx != null) { roadFx.Drive(signedSpeed * Facing); } }
        public void ClearTrail() { if (roadFx != null) { roadFx.Clear(); } }
        private void BindBody()
        {
            if (body != null && modelRoot != null && mudOverlay != null)
            {
                body.Bind(feel, modelRoot, mudOverlay.transform);
            }
        }
        public void StartMotion(int sign) { if (body != null) { body.StartMotion(sign * Facing); } }
        public void PlayFeel(MoveEvent ev, int slideCells = 0)
        {
            if (body != null) { body.Play(ev, slideCells, Facing); }
            if (ev.Kind == MoveEventKind.Water || ev.Kind == MoveEventKind.Spray) { WashMud(); }
        }
        public void Hit(Vector3 worldDirection) { if (body != null) { body.Hit(worldDirection); } }
        public void Roll(float distance) { if (body != null) { body.Roll(distance * Facing); } }
        // 030: phản hồi khi chạm. along tính theo PositiveDirection (-1..1), gaze là hướng kéo trên màn hình.
        public void Press()
        {
            if (feel == null || !feel.TouchFeedbackEnabled) { return; }
            held = true;
            if (body != null) { body.Press(); }
            if (eyes != null) { eyes.Attend(new Vector2(0, -.4f)); }
            ShowOutline(true);
        }
        public void Pull(float along, Vector2 gaze)
        {
            if (!held) { return; }
            if (body != null) { body.PullTowards(along * Facing); }
            if (eyes != null) { eyes.Attend(gaze.sqrMagnitude > .01f ? gaze : new Vector2(0, -.4f)); }
        }
        public void LetGo()
        {
            if (!held) { return; }
            held = false;
            highlightLeft = feel.TouchOutlineHoldSeconds;
            if (body != null) { body.PullTowards(0); }
            if (eyes != null) { eyes.Ignore(); }
            if (highlightLeft <= 0) { ShowOutline(false); }
        }
        private void ShowOutline(bool visible)
        {
            if (outline == null || feel == null) { return; }
            if (warnLeft > 0) { return; }
            outline.Highlight(visible, feel.TouchOutlineColor, feel.TouchOutlineWidth);
        }
        // 040: viền đỏ nhấp nháy báo xe sẽ kẹt.
        private float warnLeft;
        public bool Warning => warnLeft > 0;
        public void Warn()
        {
            if (outline == null || feel == null) { return; }
            warnLeft = feel.UndoWarnSeconds;
            TickWarn(0);
        }
        private void TickWarn(float seconds)
        {
            if (warnLeft <= 0) { return; }
            warnLeft -= seconds;
            if (warnLeft <= 0) { ShowOutline(false); ShowOutline(held || highlightLeft > 0); return; }
            bool lit = Mathf.Repeat(feel.UndoWarnSeconds - warnLeft, feel.UndoWarnBlinkSeconds) < feel.UndoWarnBlinkSeconds * .5f;
            outline.Highlight(lit, feel.UndoWarnColor, feel.UndoWarnWidth);
        }
        public void AdvanceFeel(float seconds)
        {
            if (body != null) { body.Advance(seconds); }
            if (shine != null) { shine.Advance(transform.position, seconds); }
            if (roadFx != null) { roadFx.Advance(seconds); }
            TickWarn(seconds);
            if (!held && highlightLeft > 0)
            {
                highlightLeft -= seconds;
                if (highlightLeft <= 0) { ShowOutline(false); }
            }
            if (!fadingMud || feel == null) { return; }
            mudFadeTime += seconds;
            mudAlpha = 1 - Mathf.Clamp01(mudFadeTime / fadeDuration);
            ApplyMudAlpha();
            if (mudAlpha <= 0) { fadingMud = false; }
        }
        public void ResetFeel()
        {
            held = false;
            highlightLeft = 0;
            warnLeft = 0;
            ShowOutline(false);
            if (eyes != null) { eyes.Ignore(); }
            if (body != null) { body.ResetPose(); }
            if (shine != null) { shine.Stop(); }
            if (roadFx != null) { roadFx.Clear(); }
            fadingMud = false;
            lastDirt = -1;
        }
        private void WashMud()
        {
            if (feel == null || !feel.MudBodyEnabled || mudAlpha <= 0 || fadingMud) { return; }
            fadingMud = true;
            mudFadeTime = 0;
            fadeDuration = feel.MudFadeSeconds;
        }

        // 014: xe bò qua trạm rửa trong `seconds` giây: thân lắc theo chổi; bùn bắt đầu trôi sau WashMudDelaySeconds
        // (chổi chạm xe trước) và trôi hết trong WashMudFadeSeconds. Sự kiện Spray cuối lượt không bắt đầu lại.
        // 036: ở hầm cổng nước bùn đổi muộn hơn, lúc bọt đã phủ kín.
        public void BeginWash(float seconds, bool tunnel = false)
        {
            if (body != null) { body.BeginWash(seconds); }
            if (feel == null || !feel.MudBodyEnabled || mudAlpha <= 0 || fadingMud) { return; }
            fadingMud = true;
            fadeDuration = tunnel ? feel.WashGateMudFadeSeconds : feel.WashMudFadeSeconds;
            mudFadeTime = -(tunnel ? feel.WashGateMudDelaySeconds : feel.WashMudDelaySeconds);
        }
        private void ApplyMudAlpha()
        {
            if (mudSkins.Count > 0)
            {
                ApplyMudSkins();
                return;
            }

            // Cục bùn khối dùng material đặc (Opaque) khi đủ bùn để không lỗi sắp xếp mặt trong suốt;
            // chỉ lúc đang rửa (mờ dần) mới đổi sang MudFade, cùng màu với material đặc.
            bool solid = mudSolid != null && mudAlpha >= .999f;
            var wanted = solid ? mudSolid : feel != null ? feel.MudFadeMaterial : null;
            if (wanted != null && mudOverlay.sharedMaterial != wanted)
            {
                mudOverlay.sharedMaterial = wanted;
            }
            if (solid)
            {
                mudOverlay.SetPropertyBlock(null);
            }
            else
            {
                var color = mudSolid != null ? mudSolid.color : palette.Mud;
                color.a *= mudAlpha;
                block.SetColor("_Color", color);
                mudOverlay.SetPropertyBlock(block);
            }
            mudOverlay.gameObject.SetActive(mudAlpha > 0);
        }

        // Thay tấm bùn phẳng (prefab xe hoặc khối dự phòng) bằng cục bùn khối, đặt đáy cục bùn đúng mặt nóc
        // và giãn X/Z theo cỡ tấm cũ (Y giữ đơn vị thế giới). Chạy một lần mỗi lần dựng hình xe.
        private void SwapMudBlob()
        {
            if (mudIsBlob || feel == null || mudOverlay == null || UsesMudSkin) { return; }
            // Vẩy bùn (nhiều đảo rời nhau) theo chỉ số xe cho mỗi xe một kiểu; không có thì dùng cục bùn cũ.
            var splats = feel.MudSplatPrefabs;
            bool splat = splats != null && splats.Length > 0 && splats[Mathf.Abs(Index) % splats.Length] != null;
            var source = splat ? splats[Mathf.Abs(Index) % splats.Length] : feel.MudBlobPrefab;
            if (source == null) { return; }
            var old = mudOverlay.transform;
            var blob = Instantiate(source, transform, false);
            blob.name = "MudBlob";
            var renderer = blob.GetComponent<Renderer>();
            if (renderer == null)
            {
                Release(blob);
                return;
            }
            blob.transform.localPosition = old.localPosition - new Vector3(0, old.localScale.y * .5f, 0);
            blob.transform.localRotation = old.localRotation;
            // Vẩy bùn thiết kế cho mui xe 2 ô (tấm cũ dài ~1,03): giãn theo chiều dài mui, giữ Z để đốm không méo bề ngang.
            float splatScale = feel.MudSplatScale;
            blob.transform.localScale = splat ? new Vector3(Mathf.Max(.5f, old.localScale.x / 1.03f) * splatScale, splatScale, splatScale) : new Vector3(old.localScale.x, 1, old.localScale.z);
            blob.SetActive(old.gameObject.activeSelf);
            mudSolid = renderer.sharedMaterial;
            old.gameObject.SetActive(false);
            Release(old.gameObject);
            mudOverlay = renderer;
            mudIsBlob = true;
        }
        // Dựng một lần cho mỗi hình xe: renderer phủ dùng chung mesh, nhận ma trận đổi sang không gian xe và cỡ xe.
        private void BuildMudSkins()
        {
            if (!UsesMudSkin || mudSkins.Count > 0 || modelRenderers == null) { return; }
            var parts = new System.Collections.Generic.List<MeshFilter>();
            var matrices = new System.Collections.Generic.List<Matrix4x4>();
            Vector3 low = Vector3.positiveInfinity, high = Vector3.negativeInfinity;
            foreach (var renderer in modelRenderers)
            {
                if (renderer == null) { continue; }
                var filter = renderer.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null) { continue; }
                var toCar = ToCar(filter.transform);
                var box = filter.sharedMesh.bounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    var sign = new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1);
                    var point = toCar.MultiplyPoint3x4(box.center + Vector3.Scale(box.extents, sign));
                    low = Vector3.Min(low, point);
                    high = Vector3.Max(high, point);
                }

                parts.Add(filter);
                matrices.Add(toCar);
            }

            if (parts.Count == 0) { return; }
            var size = new Vector4(Mathf.Max(Mathf.Abs(low.x), Mathf.Abs(high.x)), low.y, high.y, Mathf.Max(Mathf.Abs(low.z), Mathf.Abs(high.z)));
            // Mỗi xe một kiểu loang, cố định theo chỉ số xe.
            var seed = new Vector4(Mathf.Repeat(Index * .371f, 1), Mathf.Repeat(Index * .613f, 1), 0, 0);
            for (int i = 0; i < parts.Count; i++)
            {
                var item = new GameObject(MudSkinName, typeof(MeshFilter), typeof(MeshRenderer));
                item.layer = parts[i].gameObject.layer;
                item.transform.SetParent(parts[i].transform, false);
                var mesh = parts[i].sharedMesh;
                item.GetComponent<MeshFilter>().sharedMesh = mesh;
                var skin = item.GetComponent<MeshRenderer>();
                var materials = new Material[Mathf.Max(1, mesh.subMeshCount)];
                for (int m = 0; m < materials.Length; m++) { materials[m] = feel.MudOverlayMaterial; }
                skin.sharedMaterials = materials;
                skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                skin.receiveShadows = false;
                var matrix = matrices[i];
                block.Clear();
                block.SetVector(MudRowXId, matrix.GetRow(0));
                block.SetVector(MudRowYId, matrix.GetRow(1));
                block.SetVector(MudRowZId, matrix.GetRow(2));
                block.SetVector(MudSizeId, size);
                block.SetVector(MudSeedId, seed);
                block.SetFloat(MudAmountId, 0);
                skin.SetPropertyBlock(block);
                skin.enabled = false;
                mudSkins.Add(skin);
            }

            if (mudOverlay != null) { mudOverlay.gameObject.SetActive(false); }
            skinAmount = -1;
            ApplyMudSkins();
        }

        private void ApplyMudSkins()
        {
            if (mudOverlay != null && mudOverlay.gameObject.activeSelf) { mudOverlay.gameObject.SetActive(false); }
            float amount = Mathf.Clamp01(mudAlpha);
            if (Mathf.Approximately(amount, skinAmount)) { return; }
            skinAmount = amount;
            for (int i = 0; i < mudSkins.Count; i++)
            {
                var skin = mudSkins[i];
                if (skin == null) { continue; }
                skin.enabled = amount > 0;
                skin.GetPropertyBlock(block);
                block.SetFloat(MudAmountId, amount);
                skin.SetPropertyBlock(block);
            }
        }

        // Ghép các phép biến đổi cục bộ từ phần lưới lên tới gốc xe (không phụ thuộc xe đang ở đâu hay đang co về 0).
        private Matrix4x4 ToCar(Transform part)
        {
            var matrix = Matrix4x4.identity;
            for (var node = part; node != null && node != transform; node = node.parent)
            {
                matrix = Matrix4x4.TRS(node.localPosition, node.localRotation, node.localScale) * matrix;
            }

            return matrix;
        }

        public bool TryGetVisualBounds(out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            if (!gameObject.activeInHierarchy || modelRenderers == null) { return false; }
            foreach (var renderer in modelRenderers)
            {
                if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) { continue; }
                if (found) { bounds.Encapsulate(renderer.bounds); }
                else { bounds = renderer.bounds; found = true; }
            }
            return found;
        }
        public static bool Usable(GameObject prefab, int length)
        {
            if (prefab == null) return false;
            var view = prefab.GetComponent<CarView>();
            return view != null && view.modelRoot != null && view.mudOverlay != null &&
                view.footprintLength == length && prefab.GetComponent<BoxCollider>() != null &&
                prefab.transform.localPosition == Vector3.zero && prefab.transform.localScale == Vector3.one && prefab.transform.localRotation == Quaternion.identity;
        }

        public void ConfigurePrefab(Transform model, Renderer dirt, int length)
        {
            modelRoot = model;
            mudOverlay = dirt;
            footprintLength = length;
        }

        public void Initialize(int index, int length, VisualPalette colors, CarCatalog vehicles,
            bool isTruck, TileColor color, Action<TileColor, bool> warnMissing)
        {
            Index = index;
            Length = length;
            palette = colors;
            catalog = vehicles;
            truck = isTruck;
            missing = warnMissing;
            block = new MaterialPropertyBlock();
            footprint = GetComponent<BoxCollider>();
            if (footprint == null) footprint = gameObject.AddComponent<BoxCollider>();
            var initial = catalog != null ? catalog.Prefab(color, truck) : null;
            sourcePrefab = modelRoot != null && Usable(initial, Length) ? initial : null;
            appearanceReady = false;
        }

        public void SetLabel(Transform label)
        {
            numberLabel = label;
        }

        public void Show(Vector3 position, float yaw, TileColor color, int dirt, bool alive, float scale = 1)
        {
            transform.localPosition = position; transform.localRotation = Quaternion.Euler(0, yaw, 0);
            transform.localScale = Vector3.one * scale;
            gameObject.SetActive(alive);
            if (alive && contactShadow != null) { contactShadow.Project(); }
            if (alive && roadFx != null) { roadFx.Project(); }
            if (!appearanceReady || color != lastColor)
            {
                ApplyAppearance(color);
            }
            if (dirt != lastDirt)
            {
                bool snap = lastDirt < 0;
                if (!snap && dirt == 0 && feel != null && feel.MudBodyEnabled && mudAlpha > 0)
                {
                    WashMud();
                }
                else
                {
                    fadingMud = false;
                    mudAlpha = dirt > 0 ? 1 : 0;
                }
                lastDirt = dirt;
                if (roadFx != null) { roadFx.SetMud(dirt > 0); }
            }
            ApplyMudAlpha();
        }

        private void ApplyAppearance(TileColor color)
        {
            var entry = catalog != null ? catalog.Find(color) : null;
            var prefab = entry == null ? null : truck ? entry.truckPrefab : entry.carPrefab;
            if (!Usable(prefab, Length) || entry.material == null)
            {
                prefab = null;
                missing?.Invoke(color, truck);
            }
            if (modelRoot == null || sourcePrefab != prefab || (prefab == null && blockBody == null))
            {
                ReleaseVisual();
                if (prefab != null)
                {
                    var template = prefab.GetComponent<CarView>();
                    modelRoot = Instantiate(template.modelRoot, transform, false);
                    mudOverlay = Instantiate(template.mudOverlay, transform, false);
                    var templateCollider = prefab.GetComponent<BoxCollider>();
                    footprint.center = templateCollider.center;
                    footprint.size = templateCollider.size;
                }
                else
                {
                    CreateBlock(color);
                }
                sourcePrefab = prefab;
            }
            // Cache sau spawn/đổi dáng, không dò renderer hoặc đổi material mỗi frame. Bỏ qua renderer bùn do chính xe tạo.
            modelRenderers = System.Array.FindAll(modelRoot.GetComponentsInChildren<Renderer>(true),
                item => item.name != MudSkinName && item.name != PlanarShadow.ChildName && item.name != CarEyes.ChildName
                    && item.name != CarOutline.ChildName && item.name != CarShine.ChildName);
            visualLength = 0;
            if (prefab != null)
            {
                for (int i = 0; i < modelRenderers.Length; i++)
                {
                    modelRenderers[i].SetPropertyBlock(null);
                    modelRenderers[i].sharedMaterial = entry.MaterialFor(truck);
                }
            }
            else
            {
                block.SetColor("_Color", palette.Car(color));
                blockBody.SetPropertyBlock(block);
            }
            block.SetColor("_Color", palette.Mud);
            mudOverlay.SetPropertyBlock(block);
            SwapMudBlob();
            if (numberLabel != null)
            {
                numberLabel.localPosition = new Vector3(0, Mathf.Max(.47f, footprint.center.y + footprint.size.y * .5f + .08f), 0);
            }
            lastColor = color;
            appearanceReady = true;
            BuildMudSkins();
            CastShadow();
            BuildOutline();
            BuildEyes();
            BindBody();
            if (contactShadow != null) { contactShadow.Resize(ShadowSize()); }
        }

        // 029: gắn mắt một lần cho mỗi hình xe; thiếu lưới, material hoặc đang là xe khối dự phòng thì thôi.
        private void BuildEyes()
        {
            if (eyes != null || !appearanceReady || sourcePrefab == null || modelRenderers == null) { return; }
            if (feel == null || !feel.CarEyesEnabled || feel.CarEyesMaterial == null) { return; }
            var entry = catalog.Find(lastColor);
            var shape = entry != null ? entry.Eyes(truck) : null;
            if (shape == null) { return; }
            foreach (var renderer in modelRenderers)
            {
                if (renderer != null && renderer.name == "body")
                {
                    eyes = CarEyes.Attach(transform, renderer.transform, shape, feel.CarEyesMaterial, entry.Lid(truck), feel, Index);
                    return;
                }
            }
        }

        private void CreateBlock(TileColor color)
        {
            modelRoot = new GameObject("FallbackVisual").transform;
            modelRoot.SetParent(transform, false);
            blockBody = Box("Body", Vector3.zero, new Vector3(Length - .18f, .5f, .78f), palette.Car(color), modelRoot);
            Box("Roof", new Vector3(0, .28f, 0), new Vector3(Length * .5f, .18f, .63f), palette.Wall, modelRoot);
            mudOverlay = Box("MudOverlay", new Vector3(0, .4f, 0), new Vector3(Length * .6f, .05f, .55f), palette.Mud, transform);
            footprint.center = Vector3.zero;
            footprint.size = new Vector3(Length - .18f, .5f, .78f);
        }

        private Renderer Box(string label, Vector3 position, Vector3 size, Color color, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = label;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            var collider = go.GetComponent<Collider>();
            collider.enabled = false;
            Release(collider);
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = palette.Material;
            block.SetColor("_Color", color);
            renderer.SetPropertyBlock(block);
            return renderer;
        }

        private void ReleaseVisual()
        {
            if (body != null) { body.ResetPose(); }
            foreach (var skin in mudSkins)
            {
                if (skin != null) { Release(skin.gameObject); }
            }

            mudSkins.Clear();
            eyes = null;
            skinAmount = -1;
            if (modelRoot != null)
            {
                modelRoot.gameObject.SetActive(false);
                Release(modelRoot.gameObject);
            }
            if (mudOverlay != null)
            {
                mudOverlay.gameObject.SetActive(false);
                Release(mudOverlay.gameObject);
            }
            modelRoot = null;
            mudOverlay = null;
            mudIsBlob = false;
            mudSolid = null;
        }
    }
}
