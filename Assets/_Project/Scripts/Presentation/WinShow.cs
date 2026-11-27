using System;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // Mốc thời gian của màn trình diễn thắng, tách thuần để kiểm bằng test: tối dần → nền logo → từng chữ → chữ LANE đập xuống → pháo hoa.
    public static class WinShowTimeline
    {
        public static float Progress(float age, float start, float seconds)
        {
            return seconds <= 0 ? (age >= start ? 1 : 0) : Mathf.Clamp01((age - start) / seconds);
        }

        public static float LetterStart(FeelConfig feel, int index)
        {
            return feel.WinLetterStart + index * feel.WinLetterStep;
        }

        // Chữ cuối cùng của logo đập xuống sau khi chữ rời cuối cùng đã bắt đầu hiện.
        public static float WordStart(FeelConfig feel, int letters)
        {
            return LetterStart(feel, Mathf.Max(0, letters - 1)) + feel.WinLetterSeconds * .5f;
        }

        public static float VolleyStart(FeelConfig feel, int index)
        {
            return feel.WinConfettiStart + index * feel.WinConfettiStep;
        }

        // Giấy bắn lên rồi chậm dần vì sức cản, sau đó rơi đều: quãng đi được theo thời gian khi vận tốc đầu tắt theo hàm mũ.
        public static Vector2 Flight(Vector2 velocity, float fall, float drag, float seconds)
        {
            float reach = (1 - Mathf.Exp(-drag * seconds)) / drag;
            return velocity * reach + Vector2.down * (fall * (seconds - reach));
        }

        // Rơi từ cỡ lớn xuống, lún nhẹ dưới cỡ thật rồi về 1.
        public static float Slam(float t, float from)
        {
            if (t >= 1) { return 1; }
            return t < .7f ? Mathf.Lerp(from, .9f, t / .7f) : Mathf.Lerp(.9f, 1, (t - .7f) / .3f);
        }
    }

    // 021: lớp phủ khi thắng màn: nền tối, logo bật từng mảnh, hai ống pháo giấy ở góc dưới (022); chạm để bỏ qua.
    // Bảng thắng mở thì logo và giấy tan đi, nền tối ở lại phía sau bảng tới khi rời màn hình Thắng.
    // Dựng bằng code trên Canvas (không sửa scene), tạo object một lần rồi dùng lại. Class thường do GameBootstrap sở hữu.
    public sealed class WinShow
    {
        private const float Bleed = 600, Drag = 2.4f, FadeTail = .35f;

        private enum Stage { Hidden, Showing, Backdrop }

        private readonly RectTransform parent;
        private readonly int siblingIndex;
        private readonly UiTheme theme;
        private readonly FeelConfig feel;
        private Layout layout;
        private RectTransform root, stageRoot, logo;
        private CanvasGroup group, stageGroup;
        private Image dim;
        private Piece[] pieces;
        private Image[] paper, poppers;
        private int letters, perVolley;
        private float age, fadeAge, height, width;
        private Stage stage;

        public WinShow(RectTransform layer, int index, UiTheme art, FeelConfig settings)
        {
            parent = layer;
            siblingIndex = index;
            theme = art;
            feel = settings;
        }

        public bool Available => parent != null && feel != null && theme != null && theme.HasWinShow;
        // Đang chiếu và chưa tới lúc mở bảng thắng.
        public bool Playing => stage == Stage.Showing && age < feel.WinShowSeconds;
        // Còn trên màn, kể cả khi chỉ còn nền tối sau bảng thắng.
        public bool Visible => stage != Stage.Hidden;
        public float Age => age;
        // Một loạt giấy vừa bắn (để phát tiếng); không báo khi người chơi bỏ qua.
        public event Action VolleyFired;

        public void Play()
        {
            if (!Available) { return; }
            if (root == null) { Build(); }
            stage = Stage.Showing;
            age = 0;
            fadeAge = 0;
            width = parent.rect.width;
            height = parent.rect.height;
            float scale = layout.width > 0 ? width * theme.WinLogoWidth / layout.width : 1;
            logo.localScale = Vector3.one * scale;
            logo.anchoredPosition = new Vector2(0, height * theme.WinLogoLift);
            stageGroup.alpha = 1;
            group.blocksRaycasts = group.interactable = true;
            root.gameObject.SetActive(true);
            Pose();
        }

        // Chạm vào nền: nhảy tới cuối. Chờ một nhịp để cú chạm của nước đi cuối không bỏ qua ngay.
        public void Skip()
        {
            if (!Playing || age < feel.WinShowSkipAfter) { return; }
            age = feel.WinShowSeconds;
            Pose();
        }

        // Bảng thắng đã mở bên trên: nhả chạm ngay; logo và pháo tan dần, nền chuyển sang độ tối phía sau bảng.
        public void Dismiss()
        {
            if (stage != Stage.Showing) { return; }
            stage = Stage.Backdrop;
            fadeAge = 0;
            group.blocksRaycasts = group.interactable = false;
        }

        public void Hide()
        {
            stage = Stage.Hidden;
            if (root != null) { root.gameObject.SetActive(false); }
        }

        public void Advance(float seconds)
        {
            if (stage == Stage.Hidden || root == null) { return; }
            if (stage == Stage.Backdrop)
            {
                if (fadeAge >= feel.WinShowFadeSeconds) { return; }
                fadeAge += seconds;
                float t = WinShowTimeline.Progress(fadeAge, 0, feel.WinShowFadeSeconds);
                stageGroup.alpha = 1 - t;
                var back = theme.WinDimColor;
                back.a = Mathf.Lerp(back.a, theme.WinBackdropAlpha, t);
                dim.color = back;
                return;
            }

            if (age >= feel.WinShowSeconds) { return; }
            float before = age;
            age = Mathf.Min(feel.WinShowSeconds, age + seconds);
            Pose();
            for (int v = 0; perVolley > 0 && v < feel.WinConfettiVolleys; v++)
            {
                float start = WinShowTimeline.VolleyStart(feel, v);
                if (before < start && age >= start && VolleyFired != null) { VolleyFired(); }
            }
        }

        public void Dispose()
        {
            if (root != null) { UnityObjects.Release(root.gameObject); }
            root = null;
            stage = Stage.Hidden;
        }

        private void Pose()
        {
            var shade = theme.WinDimColor;
            shade.a *= WinShowTimeline.Progress(age, feel.WinDimStart, feel.WinDimSeconds);
            dim.color = shade;

            float wordStart = WinShowTimeline.WordStart(feel, letters);
            float landed = wordStart + feel.WinWordSeconds * .7f;
            // Nền logo giật nhẹ đúng lúc chữ lớn chạm xuống.
            float punch = Mathf.Sin(WinShowTimeline.Progress(age, landed, .2f) * Mathf.PI) * .06f;
            for (int i = 0; i < pieces.Length; i++)
            {
                var piece = pieces[i];
                float t, size = 1, lift = 0, turn = 0;
                if (piece.Role == Role.Back)
                {
                    t = WinShowTimeline.Progress(age, feel.WinBackStart, feel.WinBackSeconds);
                    size = ComboSummary.Overshoot(t, 1.12f) + punch;
                }
                else if (piece.Role == Role.Letter)
                {
                    t = WinShowTimeline.Progress(age, WinShowTimeline.LetterStart(feel, piece.Order), feel.WinLetterSeconds);
                    size = WinShowTimeline.Slam(t, 1.8f);
                    lift = (1 - t) * (1 - t) * 90;
                }
                else if (piece.Role == Role.Word)
                {
                    t = WinShowTimeline.Progress(age, wordStart, feel.WinWordSeconds);
                    size = WinShowTimeline.Slam(t, 2.3f);
                }
                else
                {
                    t = WinShowTimeline.Progress(age, landed + piece.Order * .06f, .3f);
                    size = ComboSummary.Overshoot(t, 1.35f);
                    lift = Mathf.Sin(age * 2.6f + piece.Order * 2.1f) * 7;
                    turn = Mathf.Sin(age * 3 + piece.Order) * 10;
                }

                piece.Rect.anchoredPosition = piece.Home + new Vector2(0, lift);
                piece.Rect.localScale = Vector3.one * size;
                piece.Rect.localRotation = Quaternion.Euler(0, 0, turn);
                var color = Color.white;
                color.a = Mathf.Clamp01(t * 4);
                piece.Image.color = color;
            }

            PoseConfetti();
        }

        private void PoseConfetti()
        {
            if (perVolley == 0) { return; }
            // Hai ống ở hai góc dưới, bật lên trước loạt đầu và giật lùi mỗi lần bắn.
            float appear = ComboSummary.Overshoot(WinShowTimeline.Progress(age, feel.WinConfettiStart - .3f, .25f), 1.2f);
            float kick = 0;
            for (int v = 0; v < feel.WinConfettiVolleys; v++)
            {
                kick = Mathf.Max(kick, Mathf.Sin(WinShowTimeline.Progress(age, WinShowTimeline.VolleyStart(feel, v), .22f) * Mathf.PI));
            }

            for (int side = 0; poppers != null && side < poppers.Length; side++)
            {
                float mirror = side == 0 ? 1 : -1;
                var rect = poppers[side].rectTransform;
                rect.anchoredPosition = Mouth(side) - new Vector2(mirror, 1) * (theme.WinPopperSize * (.22f + .08f * kick));
                rect.localScale = new Vector3(mirror * appear * (1 - .08f * kick), appear * (1 + .12f * kick), 1);
                poppers[side].enabled = appear > 0;
            }

            // Vận tốc đầu đủ để mảnh nhanh nhất bay tới độ cao WinConfettiRise của màn.
            float launch = height * theme.WinConfettiRise * Drag;
            for (int i = 0; i < paper.Length; i++)
            {
                var item = paper[i];
                int volley = i / perVolley;
                float t = age - WinShowTimeline.VolleyStart(feel, volley);
                item.enabled = t > 0 && age < feel.WinShowSeconds;
                if (!item.enabled) { continue; }
                // Số giả ngẫu nhiên cố định theo chỉ số: lần nào cũng đẹp như nhau, không cấp phát.
                float a = Mathf.Repeat(i * .6180339f, 1), b = Mathf.Repeat(i * .7548777f, 1), c = Mathf.Repeat(i * .5698403f, 1);
                int side = i & 1;
                float mirror = side == 0 ? 1 : -1;
                float angle = Mathf.Lerp(52, 88, a) * Mathf.Deg2Rad;
                var velocity = new Vector2(Mathf.Cos(angle) * mirror, Mathf.Sin(angle)) * (launch * Mathf.Lerp(.45f, 1, b));
                var position = Mouth(side) + WinShowTimeline.Flight(velocity, theme.WinConfettiFall * Mathf.Lerp(.7f, 1.25f, c), Drag, t);
                position.x += Mathf.Sin(t * Mathf.Lerp(3, 7, c) + i) * 40 * Mathf.Clamp01(t);
                var rect = item.rectTransform;
                rect.anchoredPosition = position;
                // Lật mảnh giấy: bề ngang co giãn theo cos, mặt sau tối hơn.
                float flip = Mathf.Cos(t * Mathf.Lerp(5, 13, a) + i * 1.7f);
                float grow = Mathf.Clamp01(t * 8);
                rect.localScale = new Vector3(Mathf.Sign(flip) * Mathf.Max(.18f, Mathf.Abs(flip)) * grow, grow, 1);
                rect.localRotation = Quaternion.Euler(0, 0, b * 360 + t * Mathf.Lerp(-260, 260, c));
                var tint = theme.WinConfettiColor(i / 2);
                if (flip < 0) { tint = new Color(tint.r * .72f, tint.g * .72f, tint.b * .72f, tint.a); }
                tint.a = Mathf.Clamp01((feel.WinShowSeconds - age) / FadeTail);
                item.color = tint;
            }
        }

        private Vector2 Mouth(int side)
        {
            // Cả ống nằm trong màn: tâm ống cách mép khoảng 0,56 cỡ ống.
            return new Vector2((side == 0 ? -1 : 1) * (width * .5f - theme.WinPopperSize * .8f), -height * .5f + theme.WinPopperSize * .85f);
        }

        private void Build()
        {
            layout = JsonUtility.FromJson<Layout>(theme.WinLogoLayout.text);
            if (layout == null || layout.pieces == null || layout.pieces.Length == 0)
            {
                throw new InvalidOperationException("logo_layout.json rỗng hoặc sai dạng.");
            }

            root = Node("021 WinShow", parent);
            root.SetSiblingIndex(siblingIndex);
            Stretch(root, 0);
            group = root.gameObject.AddComponent<CanvasGroup>();

            // Nền tối tràn ra ngoài safe area để che cả vùng tai thỏ.
            var shade = Node("Dim", root);
            Stretch(shade, Bleed);
            dim = shade.gameObject.AddComponent<Image>();
            var skip = shade.gameObject.AddComponent<Button>();
            skip.transition = Selectable.Transition.None;
            skip.onClick.AddListener(Skip);

            // Logo và pháo hoa chung một nhóm để tan cùng nhau, không kéo theo nền tối.
            stageRoot = Node("Show", root);
            Stretch(stageRoot, 0);
            stageGroup = stageRoot.gameObject.AddComponent<CanvasGroup>();
            stageGroup.blocksRaycasts = false;

            logo = Node("Logo", stageRoot);
            logo.sizeDelta = new Vector2(layout.width, layout.height);
            pieces = new Piece[layout.pieces.Length];
            letters = 0;
            int decorations = 0;
            for (int i = 0; i < pieces.Length; i++)
            {
                var data = layout.pieces[i];
                var rect = Node(data.sprite, logo);
                rect.sizeDelta = new Vector2(data.w, data.h);
                var image = rect.gameObject.AddComponent<Image>();
                image.sprite = theme.WinLogoSprite(data.sprite);
                image.raycastTarget = false;
                var role = data.role == "back" ? Role.Back : data.role == "letter" ? Role.Letter : data.role == "word" ? Role.Word : Role.Deco;
                int order = role == Role.Letter ? letters++ : role == Role.Deco ? decorations++ : 0;
                image.enabled = image.sprite != null;
                pieces[i] = new Piece { Rect = rect, Image = image, Home = new Vector2(data.x, data.y), Role = role, Order = order };
            }

            BuildConfetti();
        }

        private void BuildConfetti()
        {
            perVolley = theme.WinConfettiSpriteCount > 0 ? theme.WinConfettiPerShot * 2 : 0;
            paper = new Image[perVolley * feel.WinConfettiVolleys];
            for (int i = 0; i < paper.Length; i++)
            {
                var sprite = theme.WinConfettiSprite(i);
                paper[i] = Piece2D("Paper " + i, sprite);
                // Giữ tỉ lệ hình gốc, cạnh dài bằng WinConfettiSize.
                var size = sprite.rect.size;
                paper[i].rectTransform.sizeDelta = size * (theme.WinConfettiSize / Mathf.Max(1, Mathf.Max(size.x, size.y)));
            }

            poppers = new Image[perVolley > 0 && theme.WinPopper != null ? 2 : 0];
            for (int side = 0; side < poppers.Length; side++)
            {
                poppers[side] = Piece2D("Popper " + side, theme.WinPopper);
                poppers[side].rectTransform.sizeDelta = Vector2.one * theme.WinPopperSize;
            }
        }

        private Image Piece2D(string name, Sprite sprite)
        {
            var rect = Node(name, stageRoot);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }

        private static RectTransform Node(string name, Transform owner)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.layer = owner.gameObject.layer;
            var rect = (RectTransform)item.transform;
            rect.SetParent(owner, false);
            return rect;
        }

        private static void Stretch(RectTransform rect, float bleed)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-bleed, -bleed);
            rect.offsetMax = new Vector2(bleed, bleed);
        }

        private enum Role { Back, Letter, Word, Deco }

        private struct Piece
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Home;
            public Role Role;
            public int Order;
        }

        [Serializable]
        public sealed class Layout
        {
            public float width, height;
            public LayoutPiece[] pieces;
        }

        [Serializable]
        public sealed class LayoutPiece
        {
            public string sprite, role;
            public float x, y, w, h;
        }
    }
}
