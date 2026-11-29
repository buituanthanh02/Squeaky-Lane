using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 028: phần nối cho bảng dev. Mọi lệnh gian lận đánh dấu lượt chơi để không ghi sao, xu, kỷ lục thật.
    public sealed partial class GameBootstrap
    {
        private DevPanel devPanel;
        private bool devHold, devFreezeTime, devHideHud, devEffects = true;
        // Lượt hiện tại đã dùng lệnh dev.
        private bool devTouched;
        private float devSpeed = 1;

        public DevPanel Dev => devPanel;
        public bool DevTouched => devTouched;
        public string DevStatus { get; private set; }
        public IReadOnlyList<int> DevOrder => order;
        public int DevIndex => selected;
        public string DevLevelName => session == null ? "đang ở menu" : "Màn " + (selected + 1) + " · " + levelName;
        public CarCatalog DevCars => configs.Cars;
        public MechanicCatalog DevMechanics => configs.Mechanics;
        public UiTheme DevTheme => navigationView.Theme;
        public FeelConfig DevFeel => feelConfig;
        public VisualPalette DevPalette => palette;
        public bool DevUnlimited { get; set; }
        private bool devUnlockAll;
        public bool DevUnlockAll
        {
            get => devUnlockAll;
            set
            {
                if (devUnlockAll == value) { return; }
                devUnlockAll = value;
                navigationView.RefreshLevels(progress, UnlockAll);
            }
        }

        private bool UnlockAll => gameConfig.UnlockAll || devUnlockAll;

        // Bảng dev đang mở: bãi đứng yên và đồng hồ dừng.
        public bool DevHold
        {
            get => devHold;
            set
            {
                devHold = value;
                if (value) { ShowHud(true); }
                else if (devHideHud) { ShowHud(false); }
                ApplyPlayGate();
            }
        }

        public bool DevFreezeTime
        {
            get => devFreezeTime;
            set
            {
                devFreezeTime = value;
                if (value) { devTouched = true; }
            }
        }

        public bool DevHideHud { get => devHideHud; set => devHideHud = value; }

        public bool DevEffects
        {
            get => devEffects;
            set
            {
                devEffects = value;
                if (feelEffects != null) { feelEffects.gameObject.SetActive(value); }
            }
        }

        public float DevSpeed
        {
            get => devSpeed;
            set
            {
                devSpeed = Mathf.Clamp(value, .1f, 4);
                animator.Speed = devSpeed;
            }
        }

        // 028: đổi theme khung cảnh để so sánh; giữ qua các màn trong lần chạy này.
        public SceneStyle DevStyle
        {
            get => board.Style;
            set
            {
                board.SetStyle(value);
                if (session == null) { return; }
                // 029: đổi khung cảnh đổi cả đường xe chạy và khung camera.
                animator.CancelAndSnap(session.State);
                FitBoardCamera();
            }
        }

        private void CreateDevPanel()
        {
            if (!gameConfig.DevTools) { return; }
            devPanel = gameObject.AddComponent<DevPanel>();
            devPanel.Initialize(this);
        }

        private void ShowHud(bool visible) { if (canvas != null) { canvas.enabled = visible; } }

        // Màn xem model che cả bãi lẫn giao diện.
        public void DevShowWorld(bool visible)
        {
            ShowHud(visible);
            boardCamera.enabled = visible;
            if (visible) { PlanarShadow.SetPlane(board.transform.TransformPoint(new Vector3(0, LotSurfaceView.Top, 0)).y); }
            if (session != null) { tableButtons.SetVisible(visible); }
        }

        public void DevJump(int index)
        {
            if (order == null || navigator == null) { return; }
            StartCoroutine(Jump((index % order.Length + order.Length) % order.Length));
        }

        private IEnumerator Jump(int index)
        {
            while (transitioning) { yield return null; }
            bool unlocked = devUnlockAll;
            if (navigator.Screen != ScreenState.LevelSelect)
            {
                navigator.LeaveCostsLife = false;
                Navigate(NavigationAction.LevelSelect, -1);
                while (transitioning) { yield return null; }
            }

            // Nhảy màn bỏ qua khóa mà không bật hẳn "Mở mọi màn".
            devUnlockAll = true;
            Navigate(NavigationAction.SelectLevel, index);
            devUnlockAll = unlocked;
        }

        public void DevWin() { Force(NavigationAction.Won); }
        public void DevTimeUp() { Force(NavigationAction.Lost); }

        public void DevStuck()
        {
            if (!CanPlay || session == null) { DevStatus = "Vào một màn trước."; return; }
            devTouched = true;
            SetStuck(true);
            Navigate(NavigationAction.Stuck, -1);
        }

        private void Force(NavigationAction end)
        {
            if (!CanPlay || session == null) { DevStatus = "Vào một màn trước."; return; }
            devTouched = true;
            DevStatus = null;
            Navigate(end, -1);
        }

        public void DevSolve()
        {
            if (session == null) { DevStatus = "Vào một màn trước."; return; }
            devTouched = true;
            // Bỏ phần dạy để lệnh tự giải không bị chặn.
            tutorial.End();
            StartCoroutine(Solve(session));
        }

        private IEnumerator Solve(GameSession target)
        {
            DevStatus = "Đang tìm đường…";
            while (animator.IsBusy) { yield return null; }
            var search = new PathSearch(target.Level, target.State, gameConfig.SearchMaxStates);
            while (!search.IsDone)
            {
                var budget = SearchBudget.Start(8);
                while (!search.IsDone && !budget.Expired) { search.Step(1); }
                yield return null;
            }

            var moves = search.Result.Moves;
            if (moves == null || moves.Count == 0) { DevStatus = "Không tìm được đường thắng từ thế này."; yield break; }
            DevStatus = "Đang tự giải " + moves.Count + " nước";
            foreach (var move in moves)
            {
                // Người chơi đổi màn hoặc mở hộp thoại thì chờ; đổi sang lượt khác thì bỏ.
                while (session == target && (animator.IsBusy || !CanPlay || devHold)) { yield return null; }
                if (session != target || target.IsWin) { break; }
                Apply(move);
                yield return null;
            }

            DevStatus = null;
        }
    }
}
