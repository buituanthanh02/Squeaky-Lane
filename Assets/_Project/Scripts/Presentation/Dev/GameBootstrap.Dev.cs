using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        private Coroutine devSolving;
        // Để người thử kịp thấy bảng thắng trước khi nhảy màn.
        private const float DevNextDelay = 1;

        public string DevStatus { get; private set; }
        public IReadOnlyList<int> DevOrder => order;
        public int DevIndex => selected;
        public string DevLevelName => session == null ? "đang ở menu" : "Màn " + navigationView.NumberPrefix + (selected + 1) + " · " + levelName;
        public string DevNumberPrefix => navigationView.NumberPrefix;
        public CarCatalog DevCars => configs.Cars;
        public MechanicCatalog DevMechanics => configs.Mechanics;
        public UiTheme DevTheme => navigationView.Theme;
        public FeelConfig DevFeel => feelConfig;
        public VisualPalette DevPalette => palette;
        private bool devUnlimited;
        // 035: booster được miễn phí ngay khi bật, nên lượt đang chơi cũng phải bị đánh dấu ngay.
        public bool DevUnlimited
        {
            get => devUnlimited;
            set
            {
                devUnlimited = value;
                if (value) { devTouched = true; }
            }
        }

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
                // Bảng DEV gán lại giá trị ở mỗi lượt vẽ: chỉ nối lại hiệu ứng khi công tắc thật sự đổi.
                if (devEffects == value) { return; }
                devEffects = value;
                if (feelEffects == null) { return; }
                feelEffects.gameObject.SetActive(value);
                if (value) { ConnectEffects(); }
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

        private void CreateDevPanel()
        {
            if (!gameConfig.DevTools) { return; }
            devPanel = gameObject.AddComponent<DevPanel>();
            devPanel.Initialize(this);
            // Nút DEV vẽ bằng IMGUI nên bãi không tự biết: chạm vào nó thì không chạm xe nằm dưới.
            input.Blocked = devPanel.Covers;
        }

        // Nút Back của Android khi đang mở bảng DEV: đóng bảng, không tác động vào game phía sau.
        private bool BackFromDevPanel()
        {
            if (devPanel == null || !devPanel.IsOpen) { return false; }
            devPanel.Close();
            return true;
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
            // Hộp "Rời màn?" không nhận lệnh rời: đóng nó trước rồi mới nhảy.
            if (navigator.Screen == ScreenState.ConfirmLeave)
            {
                Navigate(NavigationAction.Resume, -1);
                while (transitioning) { yield return null; }
            }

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

        // Các lệnh này trả false khi chưa làm được, để bảng DEV ở lại và hiện lý do.
        public bool DevWin() => Force(NavigationAction.Won);
        public bool DevTimeUp() => Force(NavigationAction.Lost);

        public bool DevStuck()
        {
            if (!CanPlay || session == null) { DevStatus = "Vào một màn trước."; return false; }
            // Hộp Kẹt xe cần có nước để lùi, không thì nút Hoàn tác của hộp không làm gì được.
            if (session.UndoCount == 0) { DevStatus = "Đi ít nhất một nước rồi mới thử Kẹt xe."; return false; }
            devTouched = true;
            DevStatus = null;
            SetStuck(true);
            Navigate(NavigationAction.Stuck, -1);
            return true;
        }

        private bool Force(NavigationAction end)
        {
            if (!CanPlay || session == null) { DevStatus = "Vào một màn trước."; return false; }
            devTouched = true;
            DevStatus = null;
            Navigate(end, -1);
            return true;
        }

        public void DevSolve()
        {
            if (session == null) { DevStatus = "Vào một màn trước."; return; }
            devTouched = true;
            // Bỏ phần dạy để lệnh tự giải không bị chặn.
            tutorial.End();
            // Bấm lại thì bỏ lượt tự giải cũ, không để hai bên cùng đi.
            if (devSolving != null) { StopCoroutine(devSolving); }
            devSolving = StartCoroutine(Solve(session));
        }

        // 029: trang Tiến trình. Xu, booster, sao và bài hướng dẫn ghi thẳng vào máy;
        // thêm giờ hay lượt hoàn tác thì lượt đang chơi không được ghi sao, xu, kỷ lục.
        public int DevCoins => progress.Coins;
        public int DevBoosterCount(BoosterKind kind) => progress.BoosterCount(kind);
        public string DevBoosterName(BoosterKind kind) => BoosterName(kind);
        public int DevLevelStars => progress.Stars(order[selected]);

        public string DevAttempt => session == null ? "chưa vào màn"
            : (timer.IsTimed ? "còn " + Mathf.CeilToInt(timer.Remaining) + " giây" : "không tính giờ")
                + " · hoàn tác " + (undos.Remaining < 0 ? "không giới hạn" : undos.Remaining.ToString());

        public void DevRestart()
        {
            if (!InAttempt()) { return; }
            DevJump(selected);
        }

        public void DevAddTime(float seconds)
        {
            if (!InAttempt()) { return; }
            if (!timer.IsTimed) { DevStatus = "Màn này không tính giờ."; return; }
            devTouched = true;
            timer.AddSeconds(seconds);
            DevRefresh("Thêm " + seconds.ToString("0") + " giây.");
        }

        public void DevAddUndos(int count)
        {
            if (!InAttempt()) { return; }
            if (undos.Remaining < 0) { DevStatus = "Lượt này hoàn tác đã không giới hạn."; return; }
            devTouched = true;
            undos.Add(count);
            navigationView.OutOfUndos = false;
            DevRefresh("Thêm " + count + " lượt hoàn tác.");
        }

        public void DevAddCoins(int amount)
        {
            progress.AddCoins(amount);
            DevRefresh("Thêm " + amount + " xu.");
        }

        public void DevClearCoins()
        {
            progress.SpendCoins(progress.Coins);
            DevRefresh("Xu về 0.");
        }

        // Cộng lượt thì mở khóa luôn để dùng được ngay ở mọi màn.
        public void DevAddBooster(BoosterKind kind, int count)
        {
            progress.SetBoosterCount(kind, progress.BoosterCount(kind) + count);
            progress.MarkBoosterGranted(kind);
            DevRefresh(BoosterName(kind) + ": thêm " + count + " lượt.");
        }

        // Về như chưa từng mở: vào tới màn mở khóa sẽ được tặng và giới thiệu lại.
        public void DevForgetBoosters()
        {
            for (var kind = BoosterKind.Freeze; kind <= BoosterKind.Solve; kind++) { progress.ForgetBooster(kind); }
            DevRefresh("Booster về như mới cài.");
        }

        public void DevPassAllLevels()
        {
            foreach (int id in order) { progress.RecordWin(id, 3); }
            DevRefresh("Mọi màn đã qua với 3 sao.");
        }

        public void DevClearLevelRecord()
        {
            progress.ClearLevel(order[selected]);
            DevRefresh("Đã xóa sao và kỷ lục màn " + (selected + 1) + ".");
        }

        public void DevResetTutorials()
        {
            ResetTutorials();
            DevRefresh("Hướng dẫn sẽ hiện lại.");
        }

        // 042: xóa mọi thứ đã lưu trên máy (kể cả cài đặt) rồi nạp lại scene, đúng như vừa cài game.
        public void DevWipeData()
        {
            // Lượt đang chơi dở không được ghi lại vào dữ liệu vừa xóa.
            devTouched = true;
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private bool InAttempt()
        {
            if (session != null && navigator != null && navigator.Screen != ScreenState.LevelSelect) { return true; }
            DevStatus = "Vào một màn trước.";
            return false;
        }

        private void DevRefresh(string done)
        {
            DevStatus = done;
            navigationView.RefreshCoins(progress.Coins);
            navigationView.RefreshLevels(progress, UnlockAll);
            RefreshHud();
        }

        private IEnumerator Solve(GameSession target)
        {
            // Hoàn tác hay tự đi giữa chừng thì đường cũ không còn đúng: quay lại tìm đường từ thế mới.
            while (session == target && !target.IsWin)
            {
                DevStatus = "Đang tìm đường…";
                while (animator.IsBusy) { yield return null; }
                var expected = target.State;
                var search = new PathSearch(target.Level, expected, gameConfig.SearchMaxStates);
                while (!search.IsDone)
                {
                    var budget = SearchBudget.Start(8);
                    while (!search.IsDone && !budget.Expired) { search.Step(1); }
                    yield return null;
                }

                if (session == target && target.State == expected)
                {
                    var moves = search.Result.Moves;
                    if (moves == null || moves.Count == 0) { DevStatus = "Không tìm được đường thắng từ thế này."; yield break; }
                    DevStatus = "Đang tự giải " + moves.Count + " nước";
                    foreach (var move in moves)
                    {
                        // Người chơi mở hộp thoại thì chờ; đổi sang lượt khác thì bỏ.
                        while (session == target && (animator.IsBusy || !CanPlay || devHold)) { yield return null; }
                        if (session != target || target.IsWin || target.State != expected) { break; }
                        Apply(move);
                        // Nước không ăn thì cũng coi như lệch đường.
                        if (target.State == expected) { break; }
                        expected = target.State;
                        yield return null;
                    }
                }

                yield return null;
            }

            DevStatus = null;
            // 042: tự giải thắng thì sang luôn màn kế để thử tiếp, không quay lại màn vừa giải.
            if (session != target || !target.IsWin) { yield break; }
            while (session == target && navigator.Screen == ScreenState.Playing) { yield return null; }
            if (session != target || navigator.Screen != ScreenState.Won) { yield break; }
            progress.CurrentLevel = order[ProgressStore.NextIndex(selected, order.Length)];
            yield return new WaitForSecondsRealtime(DevNextDelay);
            if (session == target && navigator.Screen == ScreenState.Won) { Navigate(NavigationAction.NextLevel, -1); }
        }
    }
}
