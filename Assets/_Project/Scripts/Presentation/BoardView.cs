using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Game;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField, Tooltip("Theme013: chỉ cảnh ngoài bãi/nhãn xe; thiếu giữ hình cũ.")] private UiTheme sceneTheme = null;
        private LevelDef level;
        private VisualPalette palette;
        private MaterialPropertyBlock block;
        private GameObject content;
        private SceneThemeView environmentView;
        private CarView[] cars;
        private Renderer[] lights, barriers;
        private MechanicView[] lightViews;
        private readonly List<MechanicView> tableViews = new List<MechanicView>();
        private GameObject[] muds;
        private Transform[] pylons;
        private Font labelFont;
        // Font động dùng chung cho chữ trên bãi; null cho tới lần Build đầu. FeelEffects dùng lại để khỏi tạo thêm một font/atlas.
        public Font LabelFont => labelFont;
        private CarCatalog carCatalog;
        private bool carWarningShown;
        private MechanicCatalog mechanicCatalog;
        private bool mechanicWarningShown, hasSurface;
        private Camera occlusionCamera;
        private readonly List<MechanicOcclusion> occluders = new List<MechanicOcclusion>();
        private readonly List<Renderer> switchWalls = new List<Renderer>();
        private readonly List<Cell> switchWallCells = new List<Cell>();
        // 014: trạm rửa theo ô (r * Cols + c); rỗng khi màn không có vòi xịt hoặc thiếu prefab (dùng khối dự phòng).
        private readonly Dictionary<int, WashStationView> washStations = new Dictionary<int, WashStationView>();
        public bool HasWashStations => washStations.Count > 0;
        // 023: mái trạm nào đang có xe đứng yên bên dưới thì mờ đi. `parked` trả khung chiếm chỗ (mặt XZ) của xe đứng yên.
        public void UpdateWashRoofs(System.Func<int, Rect?> parked, int carCount)
        {
            foreach (var station in washStations.Values)
            {
                if (station == null) { continue; }
                var at = station.transform.localPosition;
                bool covered = false;
                for (int i = 0; i < carCount && !covered; i++)
                {
                    var area = parked(i);
                    covered = area.HasValue && area.Value.Contains(new Vector2(at.x, at.z));
                }

                station.SetSeeThrough(covered);
            }
        }
        public WashStationView WashStationAt(int r, int c)
        {
            return level != null && washStations.TryGetValue(r * level.Cols + c, out var station) ? station : null;
        }
        // 015: hầm rửa ở cổng nước, khóa theo (cạnh, chỉ số); rỗng khi catalog chưa có WashGate (dùng cổng nước cũ).
        private readonly Dictionary<int, WashStationView> washGates = new Dictionary<int, WashStationView>();
        private static int GateKey(GateEdge edge, int index) => (int)edge * 1024 + index;
        // 030: cổng cọc chổi theo (cạnh, chỉ số); rỗng khi catalog còn prefab cổng cũ.
        private readonly Dictionary<int, GateView> colorGates = new Dictionary<int, GateView>();
        public GateView ColorGateAt(GateDef gate) => colorGates.TryGetValue(GateKey(gate.Edge, gate.Index), out var view) ? view : null;
        // ActionAnimator bơm thời gian để cổng dừng cùng nhịp tạm dừng.
        public void AdvanceGates(float seconds)
        {
            foreach (var gate in colorGates.Values) { if (gate != null) { gate.Advance(seconds); } }
        }
        public void CancelGates()
        {
            foreach (var gate in colorGates.Values) { if (gate != null) { gate.Cancel(); } }
        }
        public WashStationView WashGateAt(GateDef gate)
        {
            return washGates.TryGetValue(GateKey(gate.Edge, gate.Index), out var station) ? station : null;
        }
        // 028: theme khung cảnh đang dùng; đặt từ bảng dev thì dựng lại ngay cảnh quanh bãi.
        private SceneStyle? styleOverride;
        public SceneStyle Style => styleOverride ?? (sceneTheme != null ? sceneTheme.SceneStyle : SceneStyle.Town);
        public void SetStyle(SceneStyle style)
        {
            styleOverride = style;
            if (environmentView == null || level == null) { return; }
            environmentView.StyleOverride = styleOverride;
            environmentView.Configure(level, sceneTheme, carCatalog);
            BuildRoute();
        }
        // 029: hai kiểu phố một lối ra (tấm hình và bản thử 3D) dùng chung đường, khung camera và màu nền.
        private bool IsLane => (Style == SceneStyle.Lane || Style == SceneStyle.Lane3D) && sceneTheme != null && sceneTheme.Lane != null && sceneTheme.Lane.Ready;
        // 029: phố một lối ra đang dùng thì xe ra cổng chạy theo đường này; null với các khung cảnh khác.
        public RoadRoute Road { get; private set; }
        public LaneTheme Lane => Road != null ? sceneTheme.Lane : null;
        // Từ mép bãi tới mép ngoài của đường một lối ra, ô; 0 khi không dùng.
        public float RoadReach => Road != null ? sceneTheme.Lane.Reach : 0;
        private void BuildRoute()
        {
            bool lane = environmentView != null && IsLane;
            Road = lane ? sceneTheme.Lane.Route(level.Cols, level.Rows) : null;
        }
        public Color BackdropColor => sceneTheme == null ? palette.Background
            : IsLane ? sceneTheme.Lane.Ground
            : !sceneTheme.CityEnabled ? sceneTheme.CameraBackground : Style == SceneStyle.Beach ? sceneTheme.BeachSand : sceneTheme.CityGrass;
        // 028: đưa nhịp bong bóng của mái trạm (FeelConfig) cho từng trạm vừa dựng.
        public void ConfigureWash(FeelConfig feel)
        {
            foreach (var station in washStations.Values) { if (station != null) { station.Configure(feel); } }
        }
        // Tắt mọi trạm đang chạy (Hoàn tác/Chơi lại/hủy hoạt hình).
        public void CancelWash()
        {
            foreach (var station in washStations.Values) { if (station != null) { station.Cancel(); } }
            foreach (var station in washGates.Values) { if (station != null) { station.Cancel(); } }
        }
        public LevelDef Level => level;
        internal UiTheme Theme => sceneTheme;
        // 016: khoảng từ mép bãi tới tim phố (ô); âm khi không có phố (theme tắt/thiếu material) để xe ra cổng như cũ.
        public float StreetCenterOffset => sceneTheme != null && sceneTheme.StreetsEnabled && environmentView != null
            ? sceneTheme.StreetInner + sceneTheme.StreetWidth * .5f : -1;
        public CarView Car(int index) => cars[index];
        public int CarCount => cars != null ? cars.Length : 0;
        public void SetVisible(bool visible) { if (content != null) content.SetActive(visible); }
        public Vector3 Cell(float r, float c, float y = .32f) => new Vector3(c - (level.Cols - 1) * .5f, y, (level.Rows - 1) * .5f - r);
        public Vector3 Position(CarState car, int length) => Cell(car.R + (car.Axis == Axis.Vertical ? (length - 1) * .5f : 0), car.C + (car.Axis == Axis.Horizontal ? (length - 1) * .5f : 0));
        public static float Yaw(Axis axis) => axis == Axis.Horizontal ? 0 : 90;

        public void Build(LevelDef definition, GameState state, VisualPalette colors, CarCatalog vehicles = null, MechanicCatalog mechanics = null)
        {
            if (content != null) { content.SetActive(false); Release(content); }
            environmentView = null;
            Road = null;
            level = definition; palette = colors; block = new MaterialPropertyBlock();
            carCatalog = vehicles;
            mechanicCatalog = mechanics;
            occluders.Clear();
            washStations.Clear(); washGates.Clear(); colorGates.Clear();
            switchWalls.Clear(); switchWallCells.Clear();
            if (labelFont == null) labelFont = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Roboto", "Droid Sans", "sans-serif" }, 24);
            content = new GameObject("Board Runtime"); content.transform.SetParent(transform, false);
            PlanarShadow.SetPlane(transform.TransformPoint(new Vector3(0, LotSurfaceView.Top, 0)).y);
            var surface = SpawnMechanic(MechanicKind.Surface, Vector3.zero);
            hasSurface = surface != null;
            if (hasSurface)
            {
                surface.GetComponent<LotSurfaceView>().Configure(level, mechanicCatalog.Settings);
                TintLot(surface.GetComponent<MeshRenderer>());
            }
            else
            {
                for (int r = 0; r < level.Rows; r++) for (int c = 0; c < level.Cols; c++)
                    Box("Ô " + r + "," + c, Cell(r, c, -.08f), new Vector3(.97f, .14f, .97f), palette.Floor);
            }
            for (int i = 0; i < level.Cols; i++) { Edge(GateEdge.Top, i); Edge(GateEdge.Bottom, i); }
            for (int i = 0; i < level.Rows; i++) { Edge(GateEdge.Left, i); Edge(GateEdge.Right, i); }
            foreach (var p in level.Cones)
            {
                if (SpawnMechanic(MechanicKind.Cone, Cell(p.R, p.C, LotSurfaceView.Top)) == null)
                    Box("Cọc", Cell(p.R, p.C, .24f), new Vector3(.65f, .5f, .65f), palette.Cone);
            }
            muds = new GameObject[level.Muds.Count];
            for (int i = 0; i < muds.Length; i++)
            {
                var p = level.Muds[i];
                var visual = SpawnMechanic(MechanicKind.Mud, Cell(p.R, p.C, LotSurfaceView.Top));
                muds[i] = visual != null ? visual.gameObject : Box("Bùn", Cell(p.R, p.C, .015f), new Vector3(.85f, .035f, .85f), palette.Mud).gameObject;
            }
            foreach (var p in level.Sprays)
            {
                var station = SpawnMechanic(MechanicKind.WashStation, Cell(p.R, p.C, LotSurfaceView.Top));
                var washView = station != null ? station.GetComponent<WashStationView>() : null;
                if (washView != null) { washStations[p.R * level.Cols + p.C] = washView; continue; }
                if (station != null) { station.gameObject.SetActive(false); Release(station.gameObject); }
                Box("Vòi xịt", Cell(p.R, p.C, .04f), new Vector3(.65f, .07f, .65f), palette.Car(TileColor.Water)); Label("~", Cell(p.R, p.C, .1f));
            }
            foreach (var p in level.Paints) Box("Sơn", Cell(p.R, p.C, .035f), new Vector3(.8f, .05f, .8f), palette.Car(p.Color));
            tableViews.Clear();
            foreach (var p in level.Tables)
            {
                var table = SpawnMechanic(MechanicKind.Turntable, Cell(p.R + .5f, p.C + .5f, LotSurfaceView.Top));
                tableViews.Add(table);
                if (table == null)
                {
                    Box("Bàn xoay", Cell(p.R + .5f, p.C + .5f, .02f), new Vector3(1.95f, .04f, 1.95f), palette.Table);
                    Label("↻", Cell(p.R + .5f, p.C + .5f, .8f));
                }
            }
            lights = new Renderer[level.Lights.Count];
            lightViews = new MechanicView[lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                var p = level.Lights[i];
                lightViews[i] = SpawnMechanic(MechanicKind.TrafficLight, Cell(p.R, p.C, LotSurfaceView.Top));
                if (lightViews[i] == null) lights[i] = Box("Đèn", Cell(p.R, p.C, .12f), new Vector3(.75f, .23f, .75f), palette.Closed);
            }
            barriers = new Renderer[level.Barriers.Count];
            for (int i = 0; i < barriers.Length; i++) { var p = level.Barriers[i]; barriers[i] = Box("Barie", Cell(p.R, p.C, .18f), new Vector3(.9f, .35f, .3f), palette.Closed); Label(p.Need.ToString(), Cell(p.R, p.C, .5f)); }
            foreach (var p in level.Switches)
            {
                Box("Chốt", Cell(p.R, p.C, .03f), new Vector3(.65f, .06f, .65f), palette.Table); Label("A/B", Cell(p.R, p.C, .1f));
                AddSwitchWalls(p.A, "A"); AddSwitchWalls(p.B, "B");
            }
            for (int i = 0; i < level.Portals.Count; i++) { var p = level.Portals[i]; Face(p.A, (i + 1).ToString(), i); Face(p.B, (i + 1).ToString(), i); }
            pylons = new Transform[level.Pylons.Count];
            for (int i = 0; i < pylons.Length; i++)
            {
                var p = level.Pylons[i];
                var visual = SpawnMechanic(MechanicKind.Pylon, Cell(p.R, p.C, LotSurfaceView.Top));
                Transform turning;
                if (visual != null)
                {
                    turning = visual.MovingPart;
                }
                else
                {
                    var core = Box("Trụ xoay " + i, Cell(p.R, p.C, .22f), new Vector3(.75f, .42f, .75f), palette.Portal);
                    turning = core.transform;
                    var arm = Box("Hướng trụ", Cell(p.R, p.C, .47f), new Vector3(.15f, .07f, .95f), palette.Wall);
                    arm.transform.SetParent(core.transform, true);
                }
                pylons[i] = turning;
                // Turns=0: mặt A hướng Bắc, mặt B hướng Nam; xoay âm quanh Y là N→W như Core.
                // 016: mỗi miệng một màu riêng, trùng màu cổng tường nó nối tới; chữ chỉ còn ở khối dự phòng.
                string link = (level.Portals.Count + 1 + i).ToString();
                int colorA = level.Portals.Count + i * 2, colorB = colorA + 1;
                Face(p.To[0], link + "A", colorA); Face(p.To[1], link + "B", colorB);
                if (visual != null && TintFace(turning, "Face A", colorA) && TintFace(turning, "Face B", colorB)) { continue; }
                float labelY = visual != null ? Mathf.Max(mechanicCatalog.Settings.pylonLabelHeight,
                    mechanicCatalog.Settings.pylonDiscHeight + mechanicCatalog.Settings.pylonDoorHeight + mechanicCatalog.Settings.overlayLift) : .85f;
                float labelZ = visual != null ? mechanicCatalog.Settings.pylonEntryOffset : .55f;
                Label(link + "A", new Vector3(0, labelY, labelZ), turning); Label(link + "B", new Vector3(0, labelY, -labelZ), turning);
            }
            cars = new CarView[state.CarCount];
            for (int i = 0; i < cars.Length; i++)
            {
                var definitionCar = level.Cars[i];
                var color = state.CarAt(i).Color;
                var prefab = carCatalog != null ? carCatalog.Prefab(color, definitionCar.Truck) : null;
                var root = CarView.Usable(prefab, definitionCar.Len) ? Instantiate(prefab, content.transform, false) : new GameObject();
                root.name = "Xe " + (i + 1);
                root.transform.SetParent(content.transform, false);
                var view = root.GetComponent<CarView>();
                if (view == null) view = root.AddComponent<CarView>();
                view.Initialize(i, definitionCar.Len, colors, carCatalog, definitionCar.Truck, color, WarnMissingCar);
                view.ConfigureShadow(sceneTheme);
                cars[i] = view;
                if (sceneTheme == null || !sceneTheme.HideCarNumbers)
                {
                    view.SetLabel(Label((i + 1).ToString(), new Vector3(0, .47f, 0), root.transform));
                }
            }
            Snap(state);
            if (sceneTheme != null && sceneTheme.EnvironmentPrefab != null && sceneTheme.GroundMaterial != null)
            {
                var environment = Instantiate(sceneTheme.EnvironmentPrefab, content.transform, false);
                environmentView = environment.GetComponent<SceneThemeView>();
                environmentView.StyleOverride = styleOverride;
                environmentView.Configure(level, sceneTheme, carCatalog);
                BuildRoute();
            }
        }
        // 016: mặt bãi theo màu khu phố (nhựa, vạch, bó vỉa) bằng property block, không tạo material lúc chạy.
        private void TintLot(MeshRenderer renderer)
        {
            if (renderer == null || sceneTheme == null || !sceneTheme.CityEnabled) { return; }
            var colors = new[] { sceneTheme.CityLot, sceneTheme.CityLotLines, sceneTheme.CityLotCurb };
            var tint = new MaterialPropertyBlock();
            for (int i = 0; i < colors.Length && i < renderer.sharedMaterials.Length; i++)
            {
                tint.SetColor("_Color", colors[i]);
                renderer.SetPropertyBlock(tint, i);
            }
        }
        private void Edge(GateEdge edge, int index)
        {
            var gate = level.GateAt(edge, index);
            float r = edge == GateEdge.Top ? -.65f : edge == GateEdge.Bottom ? level.Rows - .35f : index;
            float c = edge == GateEdge.Left ? -.65f : edge == GateEdge.Right ? level.Cols - .35f : index;
            bool horizontal = edge == GateEdge.Top || edge == GateEdge.Bottom;
            if (gate.HasValue)
            {
                bool water = gate.Value.Color == TileColor.Water;
                if (water && SpawnWashGate(edge, index)) { return; }
                if (!water && SpawnColorGate(edge, index, (int)gate.Value.Color)) { return; }
                float yaw = edge == GateEdge.Top ? 0 : edge == GateEdge.Bottom ? 180 : edge == GateEdge.Left ? 90 : -90;
                if (SpawnMechanic(water ? MechanicKind.WaterGate : MechanicKind.ColorGate,
                    Cell(r, c, LotSurfaceView.Top), water ? 0 : (int)gate.Value.Color, yaw) != null) return;
            }
            else if (hasSurface) { return; }
            Box(gate.HasValue ? "Cổng " + gate.Value.Color : "Viền", Cell(r, c, .14f), horizontal ? new Vector3(.97f, .28f, .22f) : new Vector3(.22f, .28f, .97f), gate.HasValue ? palette.Car(gate.Value.Color) : palette.Wall);
        }
        // 030: cổng cọc chổi đặt gốc ở tâm mép bãi, +Z hướng ra ngoài ở cả bốn cạnh. Prefab cũ (không có GateView)
        // thì trả false để dựng theo chỗ đặt trước đây.
        private bool SpawnColorGate(GateEdge edge, int index, int color)
        {
            var prefab = mechanicCatalog != null ? mechanicCatalog.Prefab(MechanicKind.ColorGate, color) : null;
            if (!MechanicView.Usable(prefab, MechanicKind.ColorGate) || prefab.GetComponent<GateView>() == null) { return false; }
            float r = edge == GateEdge.Top ? -.5f : edge == GateEdge.Bottom ? level.Rows - .5f : index;
            float c = edge == GateEdge.Left ? -.5f : edge == GateEdge.Right ? level.Cols - .5f : index;
            float yaw = edge == GateEdge.Top ? 0 : edge == GateEdge.Bottom ? 180 : edge == GateEdge.Left ? -90 : 90;
            var view = SpawnMechanic(MechanicKind.ColorGate, Cell(r, c, LotSurfaceView.Top), color, yaw);
            if (view == null) { return false; }
            colorGates[GateKey(edge, index)] = view.GetComponent<GateView>();
            return true;
        }
        // Hầm rửa đặt gốc ở tâm mép bãi, +Z của prefab hướng ra ngoài; thảm kéo dài ra ngoài bãi để xe chạy xuyên qua.
        // Thiếu prefab hợp lệ thì trả false (không cảnh báo) để dùng cổng nước cũ như trước 015.
        private bool SpawnWashGate(GateEdge edge, int index)
        {
            var prefab = mechanicCatalog != null ? mechanicCatalog.Prefab(MechanicKind.WashGate, 0) : null;
            if (!MechanicView.Usable(prefab, MechanicKind.WashGate)) { return false; }
            float r = edge == GateEdge.Top ? -.5f : edge == GateEdge.Bottom ? level.Rows - .5f : index;
            float c = edge == GateEdge.Left ? -.5f : edge == GateEdge.Right ? level.Cols - .5f : index;
            float yaw = edge == GateEdge.Top ? 0 : edge == GateEdge.Bottom ? 180 : edge == GateEdge.Left ? -90 : 90;
            var view = SpawnMechanic(MechanicKind.WashGate, Cell(r, c, LotSurfaceView.Top), 0, yaw);
            var station = view != null ? view.GetComponent<WashStationView>() : null;
            if (station == null) { if (view != null) { view.gameObject.SetActive(false); Release(view.gameObject); } return false; }
            washGates[GateKey(edge, index)] = station;
            return true;
        }
        // Ô dư ngoài bãi cần chừa cho xe chạy xuyên hầm rửa: chỉ tính trục có cổng nước (cạnh trái/phải → ngang).
        private float WashGateReach(bool horizontalEdges)
        {
            if (washGates.Count == 0) { return 0; }
            float longest = 0;
            for (int i = 0; i < cars.Length; i++) { if (cars[i] != null) { longest = Mathf.Max(longest, cars[i].Length); } }
            foreach (var key in washGates.Keys)
            {
                var edge = (GateEdge)(key / 1024);
                bool sideEdge = edge == GateEdge.Left || edge == GateEdge.Right;
                if (sideEdge == horizontalEdges) { return longest; }
            }
            return 0;
        }
        private bool TintFace(Transform pylon, string child, int colorIndex)
        {
            var face = pylon.Find(child);
            var renderer = face != null ? face.GetComponent<Renderer>() : null;
            var colors = mechanicCatalog.Settings.portalColors;
            if (renderer == null || colors == null || colors.Length == 0) { return false; }
            Colorize(renderer, colors[colorIndex % colors.Length]);
            return true;
        }
        private void Face(PortalFace p, string link, int colorIndex)
        {
            var offset = p.Side == Side.N ? new Vector3(0, 0, .45f) : p.Side == Side.S ? new Vector3(0, 0, -.45f) : p.Side == Side.W ? Vector3.left * .45f : Vector3.right * .45f;
            bool horizontal = p.Side == Side.N || p.Side == Side.S;
            var pos = Cell(p.R, p.C, .18f) + offset;
            int count = mechanicCatalog != null && mechanicCatalog.Settings.portalColors != null ? Mathf.Max(1, mechanicCatalog.Settings.portalColors.Length) : 1;
            var visual = SpawnMechanic(MechanicKind.Portal, Cell(p.R, p.C, LotSurfaceView.Top) + offset,
                colorIndex % count, p.Side == Side.N ? 0 : p.Side == Side.S ? 180 : p.Side == Side.E ? 90 : -90); // +Z của cổng hướng ra ngoài mặt
            if (visual != null) { return; } // màu của prefab đã nói cổng nào nối với cổng nào
            Box("Portal " + link, pos, horizontal ? new Vector3(.82f, .3f, .12f) : new Vector3(.12f, .3f, .82f), palette.Portal); Label(link, pos + Vector3.up * .23f);
        }
        private MechanicView SpawnMechanic(MechanicKind kind, Vector3 position, int variant = 0, float yaw = 0)
        {
            var prefab = mechanicCatalog != null ? mechanicCatalog.Prefab(kind, variant) : null;
            if (!MechanicView.Usable(prefab, kind))
            {
                if (!mechanicWarningShown && (Application.isPlaying || mechanicCatalog != null))
                {
                    mechanicWarningShown = true;
                    Debug.LogWarning("MechanicCatalog thiếu prefab hợp lệ cho " + kind + "/" + variant + "; dùng khối dự phòng.", this);
                }
                return null;
            }
            var instance = Instantiate(prefab, content.transform, false);
            instance.transform.localPosition = position;
            instance.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            if (kind != MechanicKind.Surface && kind != MechanicKind.Mud && kind != MechanicKind.WashStation)
            {
                var bounds = SceneThemeView.LocalBounds(instance);
                if (bounds.size.sqrMagnitude > 0)
                {
                    ContactShadowView.Attach(instance.transform, sceneTheme, new Vector2(bounds.size.x, bounds.size.z), LotSurfaceView.Top,
                        new Vector2(bounds.center.x, bounds.center.z));
                }
            }
            // 028: mọi vật dựng trên bãi đổ bóng (mặt bãi và vũng bùn nằm phẳng thì không).
            if (sceneTheme != null && kind != MechanicKind.Surface && kind != MechanicKind.Mud)
            {
                PlanarShadow.CastChildren(instance.transform, sceneTheme.PlanarShadowMaterial);
            }
            var occlusion = instance.GetComponent<MechanicOcclusion>();
            // Mái trạm rửa cố ý che xe đang chui qua; nó chỉ mờ khi xe đứng lại bên dưới (UpdateWashRoofs), không theo luật "vật che xe thì mờ".
            if (occlusion != null && occlusion.IsConfigured && kind != MechanicKind.WashStation) { occluders.Add(occlusion); }
            return instance.GetComponent<MechanicView>();
        }
        private Renderer Box(string name, Vector3 position, Vector3 size, Color color, Transform parent = null, bool collider = false)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name;
            obj.transform.SetParent(parent != null ? parent : content.transform, false); obj.transform.localPosition = position; obj.transform.localScale = size;
            if (!collider) Release(obj.GetComponent<Collider>());
            var renderer = obj.GetComponent<Renderer>(); renderer.sharedMaterial = palette.Material; Colorize(renderer, color); return renderer;
        }
        private Transform Label(string value, Vector3 position, Transform parent = null)
        {
            var obj = new GameObject(value); obj.transform.SetParent(parent != null ? parent : content.transform, false);
            obj.transform.localPosition = position; obj.transform.localRotation = Quaternion.Euler(90, 0, 0);
            var text = obj.AddComponent<TextMesh>(); text.font = labelFont; text.text = value; text.fontSize = 36; text.characterSize = .08f; text.anchor = TextAnchor.MiddleCenter; text.color = Color.white;
            obj.GetComponent<Renderer>().sharedMaterial = labelFont.material;
            return obj.transform;
        }
        private void WarnMissingCar(TileColor color, bool truck)
        {
            // Các test/preview cũ cố ý không dùng catalog. Game thật luôn báo khi phải dự phòng.
            if (carWarningShown || (!Application.isPlaying && carCatalog == null)) return;
            carWarningShown = true;
            Debug.LogWarning("CarCatalog thiếu prefab/material hợp lệ cho " + color + (truck ? " xe tải" : " xe thường") + "; dùng xe khối dự phòng.", this);
        }
        private void AddSwitchWalls(IReadOnlyList<Cell> cells, string label)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                var p = cells[i]; if (!level.Contains(p.R, p.C)) continue;
                switchWallCells.Add(p); switchWalls.Add(Box("Barie " + label, Cell(p.R, p.C, .2f), new Vector3(.85f, .4f, .17f), palette.Closed));
                Label(label, Cell(p.R, p.C, .48f));
            }
        }
        private void Colorize(Renderer renderer, Color color) { block.SetColor("_Color", color); renderer.SetPropertyBlock(block); }
        public void Snap(GameState state)
        {
            for (int i = 0; i < cars.Length; i++) { var c = state.CarAt(i); cars[i].Show(Position(c, cars[i].Length), Yaw(c.Axis), c.Color, c.Mud, c.Alive); }
            RefreshMechanics(state);
        }
        // 030: bàn "kín" khi có xe nằm trọn trên bàn mà không xe nào xoay được. Bàn trống hoặc còn xe xoay được
        // thì không; cùng điều kiện với nút xoay (TableButtons), nên mũi tên xám giải thích vì sao không có nút.
        public static bool TableLocked(LevelDef definition, GameState state, Cell table)
        {
            bool occupied = false;
            for (int i = 0; i < state.CarCount; i++)
            {
                var under = TableRule.TableUnder(definition, state.CarAt(i), definition.Cars[i].Len);
                if (!under.HasValue || under.Value.R != table.R || under.Value.C != table.C) { continue; }
                if (TableRule.Rotate(definition, state, i, false).Moved) { return false; }
                occupied = true;
            }

            return occupied;
        }

        public void RefreshMechanics(GameState state)
        {
            for (int i = 0; i < tableViews.Count; i++)
            {
                if (tableViews[i] != null) { tableViews[i].SetLocked(TableLocked(level, state, level.Tables[i])); }
            }

            for (int i = 0; i < muds.Length; i++) muds[i].SetActive(state.MudAt(i));
            for (int i = 0; i < lights.Length; i++)
            {
                bool red = LightRule.IsRed(state, level.Lights[i]);
                if (lightViews[i] != null) lightViews[i].SetRed(red);
                else Colorize(lights[i], red ? palette.Closed : palette.Open);
            }
            for (int i = 0; i < barriers.Length; i++)
            {
                var b = level.Barriers[i]; bool open = GameRules.WashedCount(state) >= b.Need;
                for (int s = 0; s < level.Switches.Count; s++)
                {
                    var button = level.Switches[s];
                    var closed = BarrierRule.SwitchPressed(level, state, button) ? button.A : button.B;
                    for (int k = 0; k < closed.Count; k++) if (closed[k].R == b.R && closed[k].C == b.C) open = false;
                }
                Colorize(barriers[i], open ? palette.Open : palette.Closed);
                var scale = barriers[i].transform.localScale; scale.y = open ? .05f : .35f; barriers[i].transform.localScale = scale;
            }
            for (int i = 0; i < pylons.Length; i++) SetPylon(i, state.PylonTurnsAt(i) * -90);
            for (int i = 0; i < switchWalls.Count; i++)
            {
                var cell = switchWallCells[i]; bool closed = false;
                foreach (var button in level.Switches)
                {
                    var group = BarrierRule.SwitchPressed(level, state, button) ? button.A : button.B;
                    for (int k = 0; k < group.Count; k++) if (group[k].R == cell.R && group[k].C == cell.C) closed = true;
                }
                Colorize(switchWalls[i], closed ? palette.Closed : palette.Open);
                var scale = switchWalls[i].transform.localScale; scale.y = closed ? .4f : .04f; switchWalls[i].transform.localScale = scale;
            }
        }
        public void SetPylon(int i, float yaw) { pylons[i].localRotation = Quaternion.Euler(0, yaw, 0); }
        public void ConsumeMud(int i) { if (i >= 0 && i < muds.Length) muds[i].SetActive(false); }
        public Vector3 PylonPosition(int i) { var p = level.Pylons[i]; return transform.TransformPoint(Cell(p.R, p.C, .22f)); }
        // 028: khung thường vừa đặt, để CameraZoom phóng và dời quanh nó.
        public float FrameSize { get; private set; }
        public Vector2 FrameOffset { get; private set; }
        public Vector2 FrameHalf { get; private set; }
        // Mức phóng để bãi (chừa `margin` ô ngoài mép cho cổng) lấp đầy vùng chơi, so với khung thường.
        public float EdgeZoom(Camera camera, CameraConfig config, Rect viewport, float margin)
        {
            if (level == null || FrameSize <= 0) { return 1; }
            float aspect = camera.pixelRect.width / Mathf.Max(1, camera.pixelRect.height);
            float halfWidth = level.Cols * .5f + margin;
            float halfHeight = (level.Rows * .5f + margin) * Mathf.Sin(config.TiltDegrees * Mathf.Deg2Rad) + .35f;
            float size = Mathf.Max(halfHeight / Mathf.Max(.001f, viewport.height), halfWidth / (aspect * Mathf.Max(.001f, viewport.width)));
            return size > 0 ? Mathf.Max(1, FrameSize / size) : 1;
        }
        public void FitCamera(Camera camera, CameraConfig config, Rect viewport)
        {
            occlusionCamera = camera;
            // Camera phải xóa nền cả màn: nếu chỉ vẽ vùng bãi, chữ HUD ngoài vùng đó có thể lưu vệt của frame cũ.
            // viewport chỉ dùng để chừa chỗ cho HUD, không giới hạn vùng camera vẽ.
            camera.orthographic = true; camera.rect = new Rect(0, 0, 1, 1);
            camera.backgroundColor = BackdropColor;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.transform.rotation = Quaternion.Euler(config.TiltDegrees, 0, 0);
            float aspect = camera.pixelRect.width / Mathf.Max(1, camera.pixelRect.height);
            float street = StreetCenterOffset > 0 ? sceneTheme.StreetInner + sceneTheme.StreetWidth * sceneTheme.StreetVisible : 0;
            float framing = config.SceneryFraming(level.Cols * level.Rows);
            float halfWidth = level.Cols * .5f + FramedMargin(config, street, WashGateReach(true), framing);
            float halfDepth = level.Rows * .5f + FramedMargin(config, street, WashGateReach(false), framing);
            if (Road != null)
            {
                // 029: khung vừa khít đường quanh bãi (bãi to nhất có thể); khung hầm rửa vẫn phải thấy trọn.
                halfWidth = level.Cols * .5f + Mathf.Max(RoadReach, WashGateReach(true) > 0 ? config.WashGateFrameReach : 0) + config.Padding;
                halfDepth = level.Rows * .5f + Mathf.Max(RoadReach, WashGateReach(false) > 0 ? config.WashGateFrameReach : 0) + config.Padding;
            }
            float halfHeight = halfDepth * Mathf.Sin(config.TiltDegrees * Mathf.Deg2Rad) + .7f;
            camera.orthographicSize = Mathf.Max(halfHeight / Mathf.Max(.001f, viewport.height),
                halfWidth / (aspect * Mathf.Max(.001f, viewport.width)));
            // Dịch tâm nhìn để bãi vẫn nằm giữa khoảng chơi, kể cả safe area không đối xứng.
            Vector2 center = viewport.center;
            float offsetX = (center.x * 2 - 1) * camera.orthographicSize * aspect;
            float offsetY = (center.y * 2 - 1) * camera.orthographicSize;
            camera.transform.position = transform.position - camera.transform.forward * 25
                - camera.transform.right * offsetX - camera.transform.up * offsetY;
            FrameSize = camera.orthographicSize;
            FrameOffset = new Vector2(offsetX, offsetY);
            FrameHalf = new Vector2(halfWidth, halfHeight);
            if (environmentView != null) { environmentView.EnsureGroundCoverage(camera); }
            RefreshOcclusion();
        }
        private static float FramedMargin(CameraConfig config, float street, float washReach, float framing)
        {
            const float GateMargin = .9f;
            // Bãi lớn cho phép cắt phố hoặc thảm ngoài hầm, nhưng giữ cả khung hầm (tới ~1,03 ô).
            float minimum = washReach > 0 ? config.WashGateFrameReach : GateMargin;
            float scenic = Mathf.Max(minimum, Mathf.Max(street, washReach > 0 ? Mathf.Min(washReach + .4f, config.WashGateSceneryReach) : 0));
            float margin = framing > 0 ? Mathf.Lerp(scenic, minimum, framing) : scenic - framing * config.WideBoardPadding;
            return margin + config.Padding;
        }
        private void LateUpdate() { RefreshOcclusion(); }
        public void RefreshOcclusion()
        {
            bool enabled = mechanicCatalog != null && mechanicCatalog.Settings.fadeOccluders && occlusionCamera != null && cars != null;
            foreach (var occluder in occluders)
            {
                bool covered = false;
                if (enabled)
                {
                    Bounds obstacle = occluder.VisualBounds;
                    foreach (var car in cars)
                    {
                        if (car != null && car.TryGetVisualBounds(out var bounds) &&
                            MechanicOcclusion.CoversCar(occlusionCamera, obstacle, bounds, mechanicCatalog.Settings.occlusionPadding))
                        {
                            covered = true;
                            break;
                        }
                    }
                }
                occluder.SetFaded(covered);
            }
        }
        private void OnDestroy() { if (labelFont != null) Release(labelFont); }
    }
}
