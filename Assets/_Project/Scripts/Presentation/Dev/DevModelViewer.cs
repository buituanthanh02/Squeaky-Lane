using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    // 028: bàn xoay xem từng model (xe, xe tải, vật trên bãi) với camera riêng đặt xa bãi chơi.
    // Kéo để xoay, chụm hai ngón hoặc lăn chuột để phóng to. Không đụng tiến trình hay scene.
    public sealed class DevModelViewer : MonoBehaviour
    {
        private struct Model
        {
            public string Name;
            public GameObject Prefab;
            public bool Car, Truck;
            public TileColor Color;
        }

        private const float Distance = 20, CarHeight = .32f;
        private static readonly Vector3 Stage = new Vector3(600, 0, 600);

        private readonly List<Model> models = new List<Model>();
        private CarCatalog cars;
        private UiTheme theme;
        private FeelConfig feel;
        private VisualPalette palette;
        private Camera view;
        private GameObject stage, shown;
        private CarView shownCar;
        private float yaw = 35, pitch = 35, size = PropSize, pinch;
        // Người xem đã tự phóng thì giữ mức đó khi đổi model.
        private bool zoomed;
        private const float PropSize = 1.8f, FitMargin = .4f;
        private Vector2 last;
        private bool holding;

        public int Index { get; private set; }
        public string Title => models.Count == 0 ? "" : (Index + 1) + "/" + models.Count + " · " + models[Index].Name;
        public bool Mud { get; private set; }
        public bool AutoTurn { get; set; } = true;
        public bool ShowingCar => shownCar != null;
        // Vùng màn hình (tọa độ chạm, gốc dưới trái) dành cho nút; kéo trong đó không xoay model.
        public Rect Blocked { get; set; }

        public void Open(CarCatalog vehicles, MechanicCatalog mechanics, UiTheme art, FeelConfig config, VisualPalette colors)
        {
            cars = vehicles;
            theme = art;
            feel = config;
            palette = colors;
            Collect(mechanics);
            stage = new GameObject("DevModelStage");
            stage.transform.position = Stage;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ground.name = "Pedestal";
            Release(ground.GetComponent<Collider>());
            ground.transform.SetParent(stage.transform, false);
            ground.transform.localPosition = new Vector3(0, -.06f, 0);
            ground.transform.localScale = new Vector3(4.2f, .05f, 4.2f);
            var surface = ground.GetComponent<Renderer>();
            surface.sharedMaterial = palette.Material;
            var block = new MaterialPropertyBlock();
            block.SetColor("_Color", new Color32(125, 135, 182, 255));
            surface.SetPropertyBlock(block);

            view = new GameObject("DevModelCamera").AddComponent<Camera>();
            view.transform.SetParent(stage.transform, false);
            view.orthographic = true;
            view.depth = 20;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color32(188, 224, 246, 255);
            view.farClipPlane = Distance * 2;
            PlanarShadow.SetPlane(Stage.y - .01f);
            Show(Index);
        }

        public void Close()
        {
            if (stage != null) { Release(stage); }
            stage = shown = null;
            shownCar = null;
            view = null;
        }

        private void Collect(MechanicCatalog mechanics)
        {
            models.Clear();
            foreach (TileColor color in System.Enum.GetValues(typeof(TileColor)))
            {
                foreach (bool truck in new[] { false, true })
                {
                    var prefab = cars != null ? cars.Prefab(color, truck) : null;
                    if (prefab != null) { models.Add(new Model { Name = (truck ? "Xe tải " : "Xe ") + color, Prefab = prefab, Car = true, Truck = truck, Color = color }); }
                }
            }

            if (mechanics == null) { return; }
            foreach (MechanicKind kind in System.Enum.GetValues(typeof(MechanicKind)))
            {
                if (kind == MechanicKind.Surface) { continue; }
                for (int variant = 0; variant < 8; variant++)
                {
                    var prefab = mechanics.Prefab(kind, variant);
                    if (prefab != null) { models.Add(new Model { Name = kind + " " + variant, Prefab = prefab }); }
                }
            }
        }

        public void Step(int direction)
        {
            if (models.Count == 0) { return; }
            Show((Index + direction + models.Count) % models.Count);
        }

        public void ToggleMud()
        {
            Mud = !Mud;
            Show(Index);
        }

        public void Bump()
        {
            if (shownCar != null) { shownCar.Hit(shownCar.PositiveDirection); }
        }

        public void Zoom(float factor)
        {
            size = Mathf.Clamp(size * factor, .6f, 4.5f);
            zoomed = true;
        }

        // Màn dọc hẹp: cỡ khung tính theo bề ngang để xe dài không bị cắt hai bên khi xoay.
        private void Fit(bool car, int length)
        {
            if (zoomed || view == null) { return; }
            size = car ? Mathf.Clamp((length * .5f + FitMargin) / Mathf.Max(.1f, view.aspect), PropSize, 4.5f) : PropSize;
        }

        private void Show(int index)
        {
            if (stage == null || models.Count == 0) { return; }
            Index = Mathf.Clamp(index, 0, models.Count - 1);
            if (shown != null)
            {
                shown.SetActive(false);
                Release(shown);
            }

            var model = models[Index];
            shown = Instantiate(model.Prefab, stage.transform, false);
            shownCar = null;
            Fit(model.Car, model.Truck ? 3 : 2);
            if (model.Car)
            {
                shownCar = shown.GetComponent<CarView>();
                int length = model.Truck ? 3 : 2;
                shownCar.Initialize(0, length, palette, cars, model.Truck, model.Color, null);
                shownCar.ConfigureShadow(theme);
                shownCar.ConfigureFeel(feel);
                shownCar.Show(new Vector3(0, CarHeight, 0), 0, model.Color, Mud ? 1 : 0, true);
            }
            else
            {
                shown.transform.localPosition = new Vector3(0, -.01f, 0);
                if (theme != null) { PlanarShadow.CastChildren(shown.transform, theme.PlanarShadowMaterial); }
            }
        }

        private void Update()
        {
            if (view == null) { return; }
            float seconds = Time.unscaledDeltaTime;
            ReadGestures();
            if (AutoTurn && !holding) { yaw += seconds * 30; }
            var turn = Quaternion.Euler(pitch, yaw, 0);
            var focus = Stage + Vector3.up * .35f;
            view.transform.SetPositionAndRotation(focus - turn * Vector3.forward * Distance, turn);
            view.orthographicSize = size;
            if (shownCar != null) { shownCar.AdvanceFeel(seconds); }
        }

        private void ReadGestures()
        {
            if (Input.touchCount >= 2)
            {
                float apart = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
                if (pinch > 0 && apart > 0) { Zoom(pinch / apart); }
                pinch = apart;
                holding = false;
                return;
            }

            pinch = 0;
            if (Input.mouseScrollDelta.y != 0) { Zoom(1 - Input.mouseScrollDelta.y * .1f); }
            Vector2 at = Input.mousePosition;
            if (Input.GetMouseButtonDown(0))
            {
                holding = !Blocked.Contains(at);
                last = at;
            }

            if (!Input.GetMouseButton(0)) { holding = false; return; }
            if (!holding) { return; }
            var moved = at - last;
            last = at;
            yaw += moved.x * 360 / Mathf.Max(1, Screen.width);
            pitch = Mathf.Clamp(pitch - moved.y * 180 / Mathf.Max(1, Screen.height), 5, 89);
        }

        private void OnDestroy() { Close(); }
    }
}
