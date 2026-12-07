using UnityEngine;
using UnityEngine.EventSystems;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 028: nút DEV và bảng công cụ thử game (hiệu năng, nhảy màn, xem model, bật tắt hiển thị).
    // Vẽ bằng IMGUI để không đụng bố cục UI trong scene. Tắt hẳn bằng GameConfig.devTools.
    public sealed class DevPanel : MonoBehaviour
    {
        private enum Tab { Performance, Levels, Progress, Models, Display }

        // DragSlop: ngón đi quá chừng này (đơn vị bảng) thì là cuộn, không còn là bấm.
        private const float Width = 1080, CloseWidth = 90, DragSlop = 24, ScrollbarReach = 32;
        private float dragLast, dragged;
        private bool dragging;
        private static readonly string[] TabNames = { "Hiệu năng", "Màn chơi", "Tiến trình", "Xem model", "Hiển thị" };
        private static readonly int ShadowOffId = Shader.PropertyToID("_SqlShadowOff");

        private GameBootstrap game;
        private DevStats stats;
        private DevModelViewer viewer;
        private EventSystem events;
        private Tab tab;
        private Vector2 scroll;
        private GUIStyle button, tabButton, label, box, small, row;
        private bool pinned;
        private const string PinKey = "squeaky-lane.dev.pinfps";
        // Xóa toàn bộ tiến trình phải bấm hai lần.
        private bool confirmReset;

        public bool IsOpen { get; private set; }

        public void Initialize(GameBootstrap owner)
        {
            game = owner;
            pinned = PlayerPrefs.GetInt(PinKey, 0) != 0;
            if (pinned) { stats = new DevStats(); }
        }

        public void Open()
        {
            if (IsOpen || game == null) { return; }
            IsOpen = true;
            if (stats == null) { stats = new DevStats(); }
            events = EventSystem.current;
            if (events != null) { events.enabled = false; }
            game.DevHold = true;
            // Đóng bảng lúc đang xem model thì bàn xem đã bị dọn: dựng lại khi mở.
            if (tab == Tab.Models) { OpenViewer(); }
        }

        public void Close()
        {
            if (!IsOpen) { return; }
            CloseViewer();
            IsOpen = false;
            confirmReset = false;
            if (events != null) { events.enabled = true; }
            if (game != null) { game.DevHold = false; }
        }

        private void OpenViewer()
        {
            if (viewer != null) { return; }
            viewer = gameObject.AddComponent<DevModelViewer>();
            game.DevShowWorld(false);
            viewer.Open(game.DevCars, game.DevMechanics, game.DevTheme, game.DevFeel, game.DevPalette);
        }

        private void CloseViewer()
        {
            if (viewer == null) { return; }
            viewer.Close();
            Destroy(viewer);
            viewer = null;
            game.DevShowWorld(true);
        }

        private void Update()
        {
            if (stats != null && (IsOpen || pinned)) { stats.Sample(Time.unscaledDeltaTime); }
        }

        private void OnDestroy()
        {
            Close();
            if (stats != null) { stats.Dispose(); }
            Shader.SetGlobalFloat(ShadowOffId, 0);
        }

        private void OnGUI()
        {
            if (game == null) { return; }
            Styles();
            float scale = Scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale, height = Screen.height / scale;
            float top = SafeTop;

            if (!IsOpen)
            {
                // Đang ẩn giao diện để quay video: nút DEV vẫn bấm được nhưng không vẽ gì.
                bool hidden = game.DevHideHud;
                if (GUI.Button(OpenButton, hidden ? "" : "DEV", hidden ? GUIStyle.none : button)) { Open(); }
                if (!hidden && pinned && stats != null)
                {
                    var line = new Rect(width * .5f - 350, top + 72, 700, 50);
                    GUI.Box(line, GUIContent.none, box);
                    GUI.Label(line, PinnedLine(), small);
                }

                return;
            }

            bool models = tab == Tab.Models;
            var area = models ? new Rect(10, height * .66f, width - 20, height * .34f - 10) : new Rect(10, top + 10, width - 20, height - top - 20);
            if (viewer != null)
            {
                viewer.Blocked = new Rect(0, 0, Screen.width, (height - area.y) * scale);
            }

            GUI.Box(area, GUIContent.none, box);
            GUILayout.BeginArea(new Rect(area.x + 14, area.y + 14, area.width - 28, area.height - 28));
            // Đứng trước mọi nút để còn thấy được cú nhấn trước khi nút nuốt mất.
            DragScroll(area.width - 28 - ScrollbarReach);
            GUILayout.BeginHorizontal();
            // Ghim bề rộng thanh trang: để tự co thì nó đẩy nút X ra ngoài mép bảng.
            var chosen = (Tab)GUILayout.Toolbar((int)tab, TabNames, tabButton, GUILayout.Height(82), GUILayout.Width(area.width - 28 - CloseWidth - 12));
            bool close = GUILayout.Button("X", button, GUILayout.Width(CloseWidth), GUILayout.Height(82));
            GUILayout.EndHorizontal();
            GUILayout.Space(8);
            scroll = GUILayout.BeginScrollView(scroll);
            switch (tab)
            {
                case Tab.Performance: Performance(); break;
                case Tab.Levels: Levels(); break;
                case Tab.Progress: Progression(); break;
                case Tab.Models: Models(); break;
                default: Display(); break;
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();

            // Đổi trạng thái sau khi vẽ xong để số điều khiển trong một lượt GUI không lệch.
            if (chosen != tab && Event.current.type == EventType.Used)
            {
                if (chosen == Tab.Models) { OpenViewer(); } else { CloseViewer(); }
                tab = chosen;
                confirmReset = false;
                scroll = Vector2.zero;
            }

            if (close) { Close(); }
        }

        private static float Scale => Mathf.Max(.2f, Mathf.Min(Screen.width, Screen.height * .6f) / Width);
        // Vùng an toàn đổi từ gốc dưới trái sang gốc trên trái của IMGUI.
        private static float SafeTop => (Screen.height - Screen.safeArea.yMax) / Scale;
        private static Rect OpenButton => new Rect(Screen.width / Scale * .5f - 80, SafeTop + 6, 160, 62);

        // Điểm chạm (pixel, gốc dưới trái) có rơi vào nút DEV hoặc bảng đang mở không.
        public bool Covers(Vector2 screen) => IsOpen || OpenButton.Contains(new Vector2(screen.x, Screen.height - screen.y) / Scale);

        private void Styles()
        {
            if (button != null) { return; }
            button = new GUIStyle(GUI.skin.button) { fontSize = 34, wordWrap = true };
            tabButton = new GUIStyle(button) { fontSize = 30 };
            label = new GUIStyle(GUI.skin.label) { fontSize = 32, wordWrap = true, richText = true };
            small = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            // Chữ đứng cùng hàng với nút thì canh giữa theo chiều cao.
            row = new GUIStyle(label) { alignment = TextAnchor.MiddleLeft };
            var dark = new Texture2D(1, 1);
            dark.SetPixel(0, 0, new Color(.06f, .07f, .12f, .92f));
            dark.Apply();
            box = new GUIStyle(GUI.skin.box);
            box.normal.background = dark;
            GUI.skin.verticalScrollbar.fixedWidth = 24;
            GUI.skin.verticalScrollbarThumb.fixedWidth = 24;
        }

        // ScrollView của IMGUI không kéo được bằng ngón tay: trang đi theo ngón (kéo lên thì cuộn xuống).
        // Nhấn từ mép phải (barX trở ra) là kéo thanh cuộn: để thanh tự lo.
        private void DragScroll(float barX)
        {
            var current = Event.current;
            if (current.rawType == EventType.MouseDown)
            {
                dragLast = current.mousePosition.y;
                dragged = 0;
                dragging = current.mousePosition.x < barX;
            }
            else if (current.rawType == EventType.MouseUp)
            {
                dragging = false;
            }
            else if (dragging && current.type == EventType.MouseDrag)
            {
                float step = dragLast - current.mousePosition.y;
                dragLast = current.mousePosition.y;
                scroll.y = Mathf.Max(0, scroll.y + step);
                dragged += Mathf.Abs(step);
                // Đã là kéo cuộn thì nhả tay không bấm nút nằm dưới ngón.
                if (dragged > DragSlop) { GUIUtility.hotControl = 0; }
            }
        }

        private string PinnedLine() => string.Format("{0:0} FPS · thấp {1:0} · {2:0.0} ms · {3}", stats.AverageFps, stats.LowFps, stats.FrameMs, Megabytes(stats.GameMemoryMb));

        private static string Number(float value, string format, string unit) => value < 0 ? "không đọc được" : value.ToString(format) + unit;
        private static string Megabytes(float value) => Number(value, "0", " MB");
        private static string Counted(long value) => value < 0 ? "không đọc được (cần bản Development)" : value.ToString("N0");

        private void Line(string name, string value) { GUILayout.Label("<b>" + name + "</b>  " + value, label); }
        private bool Button(string text) => GUILayout.Button(text, button, GUILayout.Height(86));
        private bool Switch(string text, bool value)
        {
            if (Button((value ? "[BẬT] " : "[tắt] ") + text)) { return !value; }
            return value;
        }

        private void Performance()
        {
            bool pin = Switch("Ghim FPS trên màn hình", pinned);
            if (pin != pinned)
            {
                pinned = pin;
                PlayerPrefs.SetInt(PinKey, pin ? 1 : 0);
                PlayerPrefs.Save();
            }

            Line("FPS", string.Format("{0:0} (trung bình {1:0}, 1% chậm nhất {2:0})", stats.Fps, stats.AverageFps, stats.LowFps));
            Line("Mỗi khung", stats.FrameMs.ToString("0.0") + " ms (60 FPS cần dưới 16,7)");
            Line("CPU mỗi khung", Number(stats.CpuFrameMs, "0.0", " ms"));
            Line("GPU mỗi khung", stats.GpuFrameMs < 0 ? "không đọc được (cần bật Frame Timing Stats, tùy máy)" : stats.GpuFrameMs.ToString("0.0") + " ms");
            Line("CPU game dùng", Number(stats.CpuPercent, "0", " % của " + SystemInfo.processorCount + " nhân"));
            Line("RAM game chiếm", Megabytes(stats.GameMemoryMb));
            Line("Unity đang dùng / giữ chỗ", stats.UnityUsedMb.ToString("0") + " / " + stats.UnityReservedMb.ToString("0") + " MB");
            Line("Bộ nhớ script", stats.ScriptMemoryMb.ToString("0.0") + " MB");
            Line("Bộ nhớ đồ họa Unity cấp", Megabytes(stats.GraphicsMemoryMb));
            Line("Draw call", Counted(stats.DrawCalls));
            Line("Batch", Counted(stats.Batches));
            Line("Tam giác", Counted(stats.Triangles));
            GUILayout.Space(12);
            Line("Máy", SystemInfo.deviceModel);
            Line("Hệ điều hành", SystemInfo.operatingSystem);
            Line("CPU", SystemInfo.processorType);
            Line("GPU", SystemInfo.graphicsDeviceName + " (" + SystemInfo.graphicsDeviceType + ", " + SystemInfo.graphicsMemorySize + " MB)");
            Line("RAM máy", SystemInfo.systemMemorySize + " MB");
            double hertz = Screen.currentResolution.refreshRateRatio.value;
            Line("Màn hình", Screen.width + "×" + Screen.height + (hertz > 0 ? ", " + hertz.ToString("0") + " Hz" : "") + ", DPI " + Screen.dpi.ToString("0"));
            Line("Bản game", Application.version + (Debug.isDebugBuild ? " (Development)" : "") + " · chất lượng " + QualitySettings.names[QualitySettings.GetQualityLevel()]);
        }

        private void Levels()
        {
            var order = game.DevOrder;
            Line("Đang chơi", game.DevLevelName);
            if (!string.IsNullOrEmpty(game.DevStatus)) { Line("Trạng thái", game.DevStatus); }
            for (int i = 0; i < order.Count; i += 4)
            {
                GUILayout.BeginHorizontal();
                for (int k = i; k < i + 4; k++)
                {
                    if (k >= order.Count) { GUILayout.Label("", GUILayout.Width(230)); continue; }
                    if (Button("Màn " + game.DevNumberPrefix + (k + 1)))
                    {
                        Close();
                        game.DevJump(k);
                    }
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.BeginHorizontal();
            if (Button("< Màn trước")) { Close(); game.DevJump(game.DevIndex - 1); }
            if (Button("Màn sau >")) { Close(); game.DevJump(game.DevIndex + 1); }
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (Button("Thắng ngay") && game.DevWin()) { Close(); }
            if (Button("Hết giờ") && game.DevTimeUp()) { Close(); }
            if (Button("Kẹt xe") && game.DevStuck()) { Close(); }
            GUILayout.EndHorizontal();
            if (Button("Tự giải màn này")) { Close(); game.DevSolve(); }
            game.DevFreezeTime = Switch("Giờ đứng yên", game.DevFreezeTime);
            game.DevUnlimited = Switch("Không giới hạn: booster ngay, hoàn tác từ lượt nạp sau", game.DevUnlimited);
            game.DevUnlockAll = Switch("Mở mọi màn", game.DevUnlockAll);
            GUILayout.Label("Lượt đã dùng lệnh ở trang này không ghi sao, xu hay kỷ lục.", label);
        }

        private void Progression()
        {
            Line("Đang chơi", game.DevLevelName);
            Line("Lượt này", game.DevAttempt);
            Line("Trạng thái", string.IsNullOrEmpty(game.DevStatus) ? "-" : game.DevStatus);
            GUILayout.Space(8);
            GUILayout.Label("<b>Màn đang chơi</b> (thêm giờ hay lượt thì lượt này không ghi sao, xu, kỷ lục)", label);
            if (Button("Chơi lại màn này")) { Close(); game.DevRestart(); }
            GUILayout.BeginHorizontal();
            if (Button("+30 giây")) { game.DevAddTime(30); }
            if (Button("+60 giây")) { game.DevAddTime(60); }
            if (Button("+5 hoàn tác")) { game.DevAddUndos(5); }
            GUILayout.EndHorizontal();

            GUILayout.Space(12);
            GUILayout.Label("<b>Từ đây trở xuống ghi thẳng vào tiến trình trên máy.</b>", label);
            Line("Xu", game.DevCoins.ToString());
            GUILayout.BeginHorizontal();
            if (Button("+100 xu")) { game.DevAddCoins(100); }
            if (Button("+1000 xu")) { game.DevAddCoins(1000); }
            if (Button("Xu về 0")) { game.DevClearCoins(); }
            GUILayout.EndHorizontal();

            for (var kind = BoosterKind.Freeze; kind <= BoosterKind.Solve; kind++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(game.DevBoosterName(kind) + ": " + game.DevBoosterCount(kind), row, GUILayout.Width(520), GUILayout.Height(86));
                if (Button("+1")) { game.DevAddBooster(kind, 1); }
                if (Button("+5")) { game.DevAddBooster(kind, 5); }
                GUILayout.EndHorizontal();
            }

            if (Button("Booster về như mới cài")) { game.DevForgetBoosters(); }

            GUILayout.Space(12);
            Line("Màn " + (game.DevIndex + 1), game.DevLevelStars + " sao");
            if (Button("Xóa sao và kỷ lục màn " + (game.DevIndex + 1))) { game.DevClearLevelRecord(); }
            if (Button("Cho qua mọi màn với 3 sao")) { game.DevPassAllLevels(); }
            if (Button("Hiện lại mọi bài hướng dẫn")) { game.DevResetTutorials(); }
            GUILayout.Space(12);
            if (Button(confirmReset ? "BẤM LẦN NỮA ĐỂ XÓA HẾT" : "Xóa hết dữ liệu game và mở lại (như mới cài)"))
            {
                if (confirmReset) { game.DevWipeData(); }
                confirmReset = !confirmReset;
            }
        }

        private void Models()
        {
            if (viewer == null) { return; }
            GUILayout.Label(viewer.Title, small);
            GUILayout.BeginHorizontal();
            if (Button("<")) { viewer.Step(-1); }
            if (Button(">")) { viewer.Step(1); }
            if (Button("Phóng to")) { viewer.Zoom(.85f); }
            if (Button("Thu nhỏ")) { viewer.Zoom(1.18f); }
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (Button(viewer.AutoTurn ? "Dừng xoay" : "Tự xoay")) { viewer.AutoTurn = !viewer.AutoTurn; }
            if (viewer.ShowingCar)
            {
                if (Button(viewer.Mud ? "Rửa sạch" : "Dính bùn")) { viewer.ToggleMud(); }
                if (Button("Rung xe")) { viewer.Bump(); }
            }

            GUILayout.EndHorizontal();
            GUILayout.Label("Kéo phía trên để xoay, chụm hai ngón để phóng to.", label);
        }

        private void Display()
        {
            bool shadows = Shader.GetGlobalFloat(ShadowOffId) < .5f;
            Shader.SetGlobalFloat(ShadowOffId, Switch("Bóng đổ", shadows) ? 0 : 1);
            game.DevEffects = Switch("Hiệu ứng hạt trên bãi", game.DevEffects);
            game.DevHideHud = Switch("Ẩn giao diện và nút DEV sau khi đóng bảng (quay video; chạm chỗ nút DEV để mở lại)", game.DevHideHud);
            Line("Giới hạn khung hình", Application.targetFrameRate.ToString());
            GUILayout.BeginHorizontal();
            if (Button("30 FPS")) { Application.targetFrameRate = 30; }
            if (Button("60 FPS")) { Application.targetFrameRate = 60; }
            if (Button("120 FPS")) { Application.targetFrameRate = 120; }
            GUILayout.EndHorizontal();
            Line("Tốc độ chạy xe", "×" + game.DevSpeed.ToString("0.##"));
            GUILayout.BeginHorizontal();
            foreach (var speed in new[] { .25f, .5f, 1f, 2f })
            {
                if (Button("×" + speed)) { game.DevSpeed = speed; }
            }

            GUILayout.EndHorizontal();
        }
    }
}
