using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: phần nối của booster — mở khóa khi vào màn, đóng băng giờ, xe cẩu, giải hộ, mua bằng xu.
    // Luật nằm ở tầng Game (BoosterInventory, CraneCheck, SolvePlan); ở đây chỉ điều phối hình và thời điểm.
    public sealed partial class GameBootstrap
    {
        // Aiming = đang chọn xe (đồng hồ vẫn chạy); Busy = máy đang tính hoặc đang diễn (người chơi chờ).
        // Craning (036-d): xe cẩu đang lái vào để gắp. Người chơi vẫn chơi (trừ xe bị nhắm, bàn xoay, trụ, booster khác, Hoàn tác);
        // từ lúc xe cẩu tới nơi tới lúc nhấc xe lên là Busy (khóa hẳn). Nhấc xong về Idle dù xe cẩu còn đang chở xe ra.
        private enum BoosterStage { Idle, Aiming, Previewing, Busy, Craning }

        private BoosterInventory inventory;
        private readonly Queue<BoosterKind> unlocks = new Queue<BoosterKind>();
        private BoosterStage stage;
        private Coroutine boosterRoutine;
        // 036-d: cảnh cẩu chạy riêng (người chơi có thể dùng Giải hộ khi xe cẩu còn đang chở xe ra).
        private Coroutine craneRoutine;
        private CraneShow craneShow;
        // 036: quét sẵn xe nào cẩu đi mà bãi còn thắng được; chỉ những xe đó được khoét khung sáng.
        private CraneScan craneScan;
        private readonly UndoGhosts undoGhosts = new UndoGhosts();
        // 036-e: đã xác nhận Hoàn tác, hologram còn đứng chờ xe lùi về tới; số giây bị trừ đang bay.
        private bool rewindGhosts;
        private UndoCostView undoCost;
        // 036: booster đang xem trước (Đóng băng, Giải hộ, Hoàn tác). Chỉ có nghĩa khi stage = Previewing.
        private BoosterKind previewKind;
        private readonly List<BoxCollider> focusBoxes = new List<BoxCollider>(8);
        private readonly List<Rect> focusRects = new List<Rect>(8);

        private BoosterHud Hud => navigationView.Boosters;
        private BoosterDialogs Popups => navigationView.Dialogs;
        private bool Aiming => stage == BoosterStage.Aiming;
        // 036: đang xem trước một booster (đồng hồ vẫn chạy, bãi khóa, chờ bấm nút xác nhận hoặc hủy).
        private bool Previewing => stage == BoosterStage.Previewing;
        private bool BoosterBusy => stage == BoosterStage.Busy;
        // Cả lúc xe cẩu đang lái vào: chưa cho dùng booster khác hay Hoàn tác (chúng có thể dời xe bị nhắm).
        private bool BoosterOccupied => stage == BoosterStage.Busy || stage == BoosterStage.Craning;
        private bool CraneHolding => stage == BoosterStage.Craning;
        // Xe cẩu còn trên màn (từ lúc bắt đầu diễn tới lúc chở xe ra khuất): chưa cho cẩu lần nữa.
        private bool craneShowing;
        private int craneTarget = -1;

        // Đang có băng "Màn khó", bảng "Tính năng mới" hoặc bảng mua: bãi và đồng hồ chờ.
        private bool IntroOpen => unlocks.Count > 0 || Popups != null && Popups.IsOpen
            || navigationView.Difficulty != null && navigationView.Difficulty.SplashPlaying;

        private void InitializeBoosters()
        {
            inventory = new BoosterInventory(progress, gameConfig);
        }

        private void ConnectBoosters()
        {
            input.Picked += PickCar;
            if (Hud != null)
            {
                Hud.Pressed += UseBooster;
                Hud.AimCancelled += CancelAim;
                Hud.Confirmed += ConfirmPreview;
            }

            if (Popups != null)
            {
                Popups.ButtonClicked += PlayClick;
            }
        }

        private void DisconnectBoosters()
        {
            input.Picked -= PickCar;
            if (Hud != null)
            {
                Hud.Pressed -= UseBooster;
                Hud.AimCancelled -= CancelAim;
                Hud.Confirmed -= ConfirmPreview;
            }

            if (Popups != null)
            {
                Popups.ButtonClicked -= PlayClick;
            }

            ResetBoosters();
        }

        private void PlayClick() => feedback.Play(SoundCue.Ui);

        // Rời bãi hoặc nạp lại: dừng mọi việc dở, dọn băng chữ, hộp và hình cẩu. Lượt chỉ bị trừ khi việc đã bắt đầu diễn.
        private void ResetBoosters()
        {
            if (boosterRoutine != null)
            {
                StopCoroutine(boosterRoutine);
                boosterRoutine = null;
            }

            if (craneRoutine != null)
            {
                StopCoroutine(craneRoutine);
                craneRoutine = null;
            }

            stage = BoosterStage.Idle;
            craneScan = null;
            craneShowing = false;
            craneTarget = -1;
            rewindGhosts = false;
            if (undoCost != null)
            {
                undoCost.Hide();
            }

            undoGhosts.Hide();
            unlocks.Clear();
            if (craneShow != null)
            {
                craneShow.Stop();
            }

            if (Hud != null)
            {
                Hud.ShowAim(false, null);
                Hud.ClearFrost();
            }

            if (Popups != null)
            {
                Popups.Hide();
            }

            if (navigationView.Difficulty != null)
            {
                navigationView.Difficulty.StopSplash();
            }
        }

        // Gọi cuối LoadLevel: tặng booster vừa tới màn mở khóa rồi xếp băng "Màn khó" và các bảng giới thiệu.
        private void BeginIntro()
        {
            ResetBoosters();
            if (navigationView.Difficulty != null)
            {
                navigationView.Difficulty.ShowHud(difficulty);
                if (!quietIntro) { navigationView.Difficulty.PlaySplash(difficulty); }
            }

            if (Hud == null)
            {
                return;
            }

            for (var kind = BoosterKind.Freeze; kind <= BoosterKind.Solve; kind++)
            {
                if (inventory.TryUnlock(kind, selected + 1) && Popups != null)
                {
                    unlocks.Enqueue(kind);
                }
            }
        }

        private void TickIntro(float deltaTime)
        {
            var view = navigationView.Difficulty;
            if (!CanPlay || clockPaused)
            {
                return;
            }

            if (view != null && view.SplashPlaying)
            {
                view.Tick(deltaTime);
                return;
            }

            if (unlocks.Count > 0 && Popups != null && !Popups.IsOpen)
            {
                var kind = unlocks.Peek();
                var slot = Hud.Slot(kind);
                feedback.Play(SoundCue.Coin);
                Popups.ShowUnlock(slot != null ? slot.Icon : null, BoosterName(kind), BoosterText(kind), () => unlocks.Dequeue());
            }
        }

        private string BoosterName(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Freeze: return "Đóng băng giờ";
                case BoosterKind.Crane: return "Xe cẩu";
                case BoosterKind.Solve: return "Giải hộ";
                default: return "Hoàn tác";
            }
        }

        private string BoosterText(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Freeze: return "Đồng hồ đứng yên " + Mathf.RoundToInt(gameConfig.FreezeSeconds) + " giây.";
                case BoosterKind.Crane: return "Chọn một xe, cẩu nhấc ra khỏi bãi.";
                case BoosterKind.Solve: return "Xe tự chạy " + gameConfig.SolveSteps + " nước đúng.";
                default: return "Lùi nước vừa đi.";
            }
        }

        private void RefreshBoosters()
        {
            if (Hud == null || session == null)
            {
                return;
            }

            for (var kind = BoosterKind.Freeze; kind <= BoosterKind.Solve; kind++)
            {
                var slot = Hud.Slot(kind);
                if (slot == null)
                {
                    continue;
                }

                bool open = DevUnlimited || inventory.IsUnlocked(kind);
                // 036: đang chọn xe hoặc xem trước thì ô nào cũng bấm được: bấm lại ô đang chọn là hủy, bấm ô khác là đổi sang booster đó.
                bool usable = HudOpen && !IntroOpen && !BoosterOccupied && tutorial.AllowsBooster(kind) && !(kind == BoosterKind.Crane && craneShowing);
                if (kind == BoosterKind.Freeze)
                {
                    usable &= timer.IsTimed && !timer.IsFrozen;
                }

                slot.Show(open, DevUnlimited ? -1 : inventory.Count(kind), gameConfig.BoosterUnlockLevel(kind), usable);
            }
        }

        private void TickBoosterView(float deltaTime)
        {
            if (rewindGhosts && !animator.IsBusy)
            {
                DropRewindGhosts();
            }

            if (undoCost != null)
            {
                undoCost.Tick(deltaTime);
            }

            if (Hud != null)
            {
                Hud.TickFrost(timer.FreezeRemaining, deltaTime);
            }

            TickAimFocus();
        }

        // 036: lúc chọn xe để cẩu, quét xong thì khoét khung sáng quanh từng xe an toàn; xe làm kẹt nằm dưới lớp tối.
        private const string AimMessage = "Chạm vào xe cần cẩu";

        private void TickAimFocus()
        {
            // 036: xem trước: Đóng băng khoanh đồng hồ (thứ bị tác động); Giải hộ và Hoàn tác khoanh cả bãi (bám theo bãi khi người chơi phóng to).
            if (Previewing && Hud != null)
            {
                focusRects.Clear();
                focusRects.Add(previewKind == BoosterKind.Freeze ? BoosterHud.ScreenRect(navigationView.ClockRect) : LotScreenRect.Of(board, boardCamera));
                Hud.ShowFocus(focusRects);
                return;
            }

            if (!Aiming || craneScan == null || Hud == null)
            {
                if (!Aiming)
                {
                    craneScan = null;
                }

                return;
            }

            if (!craneScan.IsDone)
            {
                craneScan.Poll(SearchBudget.Start(gameConfig.BoosterSearchMilliseconds));
                if (!craneScan.IsDone)
                {
                    return;
                }

                // Hộp va chạm lấy một lần khi quét xong, để mỗi frame chỉ tính lại vị trí trên màn hình.
                focusBoxes.Clear();
                for (int car = 0; car < craneScan.CarCount; car++)
                {
                    focusBoxes.Add(craneScan.IsSafe(car) ? board.Car(car).GetComponent<BoxCollider>() : null);
                }
            }

            focusRects.Clear();
            for (int car = 0; car < focusBoxes.Count; car++)
            {
                if (focusBoxes[car] != null && focusBoxes[car].gameObject.activeInHierarchy)
                {
                    focusRects.Add(CarScreenRect.Of(focusBoxes[car], boardCamera));
                }
            }

            Hud.ShowFocus(focusRects);
        }

        // 036: vào xem trước một booster: lớp tối khoét thứ bị tác động, bảng "tên + làm gì", ô booster phình lên và nút xác nhận giữa màn.
        // Chưa trừ lượt, chưa đổi gì trong bãi; chỉ nút xác nhận mới dùng thật.
        private bool TryBeginPreview(BoosterKind kind)
        {
            if (Hud == null || session == null)
            {
                return false;
            }

            string text = BoosterText(kind);
            if (kind == BoosterKind.Undo)
            {
                if (!session.TryPeekUndo(out var previous))
                {
                    return false;
                }

                // Bóng xe ở chỗ đứng trước nước vừa đi.
                undoGhosts.Show(board, previous, session.State, palette, feelConfig);
                int penalty = Mathf.RoundToInt(gameConfig.UndoPenalty);
                text = timer.IsTimed && penalty > 0 ? "Lùi nước vừa đi · −" + penalty + " giây" : "Lùi nước vừa đi";
            }
            else if (kind == BoosterKind.Freeze && (!timer.IsTimed || timer.IsFrozen))
            {
                return false;
            }

            var slot = kind == BoosterKind.Undo ? null : Hud.Slot(kind);
            stage = BoosterStage.Previewing;
            previewKind = kind;
            Hud.ShowPreview(kind == BoosterKind.Undo ? Hud.UndoIcon : (slot != null ? slot.Icon : null), BoosterName(kind), text, feelConfig.PreviewTitleColor(kind), ConfirmName(kind),
                kind == BoosterKind.Undo ? navigationView.UndoRect : (slot != null ? slot.Rect : null), feelConfig.PreviewSlotScale, navigationView.ClockRect);
            SetMessage("");
            ApplyPlayGate();
            RefreshHud();
            return true;
        }

        private static string ConfirmName(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Freeze: return "Đóng băng";
                case BoosterKind.Solve: return "Giải hộ";
                default: return "Hoàn tác";
            }
        }

        private void DropRewindGhosts()
        {
            if (rewindGhosts)
            {
                rewindGhosts = false;
                undoGhosts.Hide();
            }
        }

        // 036-e: số giây Hoàn tác trừ bay từ xe vừa lùi (hoặc nút Hoàn tác) lên đồng hồ. Màn không tính giờ thì không có.
        private void ShowUndoCost(int car)
        {
            int seconds = Mathf.RoundToInt(gameConfig.UndoPenalty);
            if (!timer.IsTimed || seconds <= 0 || feelConfig.UndoPenaltySeconds <= 0)
            {
                return;
            }

            if (undoCost == null)
            {
                undoCost = new UndoCostView(navigationView.ClockRect, feelConfig);
            }

            // Chỗ xe sẽ về tới (xe đã ra cổng lúc này chưa hiện nên không lấy theo hình).
            var start = car >= 0
                ? (Vector2)boardCamera.WorldToScreenPoint(board.transform.TransformPoint(board.Position(session.State.CarAt(car), board.Car(car).Length)))
                : BoosterHud.ScreenRect(navigationView.UndoRect).center;
            undoCost.Play(start, "\u2212" + seconds + "s");
        }

        // keepGhosts: bấm xác nhận Hoàn tác thì giữ hologram tới khi xe lùi về tới.
        private void EndPreview(bool keepGhosts = false)
        {
            stage = BoosterStage.Idle;
            if (!keepGhosts)
            {
                undoGhosts.Hide();
            }

            if (Hud != null)
            {
                Hud.ShowAim(false, null);
            }

            ApplyPlayGate();
            RefreshHud();
        }

        // Bấm nút xác nhận: bỏ chế độ xem trước rồi mới dùng booster thật.
        private void ConfirmPreview()
        {
            if (!Previewing)
            {
                return;
            }

            var kind = previewKind;
            EndPreview(kind == BoosterKind.Undo);
            switch (kind)
            {
                case BoosterKind.Freeze:
                    feedback.Play(SoundCue.Hint);
                    UseFreeze();
                    break;
                case BoosterKind.Solve:
                    feedback.Play(SoundCue.Hint);
                    BeginSolve();
                    break;
                default:
                    var before = session.State;
                    UndoNow();
                    // Lùi được thì hologram đứng chờ xe về tới; không lùi được thì bỏ ngay.
                    rewindGhosts = session.State != before;
                    if (!rewindGhosts)
                    {
                        undoGhosts.Hide();
                    }

                    break;
            }

            ApplyPlayGate();
            RefreshHud();
        }

        private void BeginSolve()
        {
            stage = BoosterStage.Busy;
            boosterRoutine = StartCoroutine(SolveForPlayer(session));
        }

        // Xe làm bãi kẹt: lắc lư từ chối, không nói thêm gì. Người chơi thấy xe đang tối nên hiểu ngay.
        private void RefuseCrane(int car)
        {
            feedback.Play(SoundCue.StopWall);
            board.Car(car).Hit(boardCamera.transform.right);
        }

        // Trong lúc dạy mà hết lượt (bật lại hướng dẫn) thì cho dùng thử miễn phí.
        private bool Free => DevUnlimited || tutorial.Active && tutorial.IsGuiding;

        private bool Pay(BoosterKind kind)
        {
            bool paid = DevUnlimited || inventory.Consume(kind) || Free;
            var slot = paid && Hud != null ? Hud.Slot(kind) : null;
            if (slot != null)
            {
                slot.Pop(feelConfig.BadgePopScale, feelConfig.BadgePopSeconds);
            }

            return paid;
        }

        private void UseBooster(BoosterKind kind)
        {
            if (!HudOpen || IntroOpen || BoosterOccupied || !tutorial.AllowsBooster(kind) || kind == BoosterKind.Crane && craneShowing)
            {
                return;
            }

            // 036: bấm lại đúng ô đang chọn là hủy; bấm ô khác thì bỏ cái đang chọn rồi chuyển sang ô đó.
            if (Previewing && previewKind == kind || Aiming && kind == BoosterKind.Crane)
            {
                CancelAim();
                return;
            }

            if (Aiming || Previewing)
            {
                if (tutorial.IsGuiding)
                {
                    return;
                }

                CancelAim();
            }

            if (!DevUnlimited && !inventory.IsUnlocked(kind))
            {
                return;
            }

            if (!Free && inventory.Count(kind) == 0)
            {
                OfferPurchase(kind);
                return;
            }

            feedback.Play(SoundCue.Hint);
            // 036: Đóng băng và Giải hộ không dùng ngay khi chạm mà vào xem trước, cả lúc chơi thường lẫn lúc đang dạy.
            if (kind != BoosterKind.Crane)
            {
                if (!TryBeginPreview(kind))
                {
                    return;
                }
            }
            else
            {
                stage = BoosterStage.Aiming;
                SetMessage("");
                tutorial.BoosterUsed(kind);
                // Đang dạy thì dòng hướng dẫn đã nói rồi, không chồng thêm băng chọn xe (và đã có khung sáng của bài dạy).
                // Băng nằm dưới thẻ đếm ngược băng giá để không bị che. Ô xe cẩu phình lên và thành dấu X để hủy.
                Hud.ShowAim(!tutorial.IsGuiding, AimMessage);
                AimCraneSlot();
                craneScan = tutorial.IsGuiding ? null : new CraneScan(session, gameConfig.SearchMaxStates);
            }

            ApplyPlayGate();
            RefreshHud();
        }

        private void AimCraneSlot()
        {
            var slot = tutorial.IsGuiding ? null : Hud.Slot(BoosterKind.Crane);
            if (slot != null)
            {
                Hud.Highlight(slot.Rect, feelConfig.PreviewSlotScale);
            }
        }

        private void UseFreeze()
        {
            if (timer.Freeze(gameConfig.FreezeSeconds) && Pay(BoosterKind.Freeze))
            {
                // 036: tia sáng nối nút với đồng hồ để người mới hiểu nút này làm gì.
                Hud.PlayBeam(BoosterKind.Freeze, navigationView.ClockRect);
                tutorial.BoosterUsed(BoosterKind.Freeze);
            }
        }

        private void OfferPurchase(BoosterKind kind)
        {
            if (Popups == null)
            {
                return;
            }

            var slot = Hud.Slot(kind);
            Popups.ShowBuy(slot != null ? slot.Icon : null, BoosterName(kind), BoosterText(kind), gameConfig.BoosterPrice(kind), progress.Coins, () =>
            {
                if (!inventory.TryBuy(kind))
                {
                    RefreshHud();
                    return;
                }

                feedback.Play(SoundCue.Coin);
                navigationView.RefreshCoins(progress.Coins);
                RefreshHud();
                // 035: mua là dùng luôn. Không dùng được (hủy cẩu, không tìm ra đường) thì lượt vừa mua vẫn còn.
                UseBooster(kind);
            }, null);
            navigationView.DressBuyDialog(Popups.BuyPanel, progress.Coins, hearts.Count, hearts.Max, hearts.SecondsToNext, feelConfig);
            ApplyPlayGate();
            RefreshHud();
        }

        private void CancelAim()
        {
            if (Previewing)
            {
                EndPreview();
                return;
            }

            if (!Aiming || tutorial.IsGuiding)
            {
                return;
            }

            stage = BoosterStage.Idle;
            Hud.ShowAim(false, null);
            ApplyPlayGate();
            RefreshHud();
        }

        // Lượt ngã ngũ hoặc kẹt: bỏ chế độ chọn xe, kể cả khi đang dạy. Lượt cẩu chưa bị trừ.
        private void DropAim()
        {
            if (Previewing)
            {
                stage = BoosterStage.Idle;
                undoGhosts.Hide();
                if (Hud != null)
                {
                    Hud.ShowAim(false, null);
                }

                return;
            }

            if (!Aiming)
            {
                return;
            }

            stage = BoosterStage.Idle;
            if (Hud != null)
            {
                Hud.ShowAim(false, null);
            }
        }

        // Nút Back của Android khi đang mở hộp booster hoặc đang chọn xe.
        private bool BackFromBooster()
        {
            if (Popups != null && Popups.IsOpen && CanPlay)
            {
                Popups.Back();
                return true;
            }

            if (CanPlay && (Previewing || Aiming && !tutorial.IsGuiding))
            {
                CancelAim();
                return true;
            }

            return false;
        }

        private void PickCar(int car)
        {
            if (!Aiming || !HudOpen || !tutorial.AllowsCrane(car))
            {
                return;
            }

            if (craneScan != null && craneScan.IsDone && !craneScan.IsSafe(car))
            {
                RefuseCrane(car);
                return;
            }

            stage = BoosterStage.Busy;
            Hud.ShowAim(false, null);
            ApplyPlayGate();
            craneRoutine = StartCoroutine(Crane(session, car));
        }

        private IEnumerator Crane(GameSession target, int car)
        {
            // Đợi xe đang chạy dừng hẳn để cẩu đúng chỗ.
            while (animator.IsBusy)
            {
                yield return null;
            }

            var check = new CraneCheck(target, car, gameConfig.SearchMaxStates);
            while (check.Poll(SearchBudget.Start(gameConfig.BoosterSearchMilliseconds)) == BoosterSearchStatus.Searching)
            {
                yield return null;
            }

            if (check.Status != BoosterSearchStatus.Ready)
            {
                // Chưa trừ lượt; cho chọn xe khác.
                // Quét sẵn đã bỏ sót (chạm xe lúc đang quét): xe lắc từ chối, quay lại chọn xe khác.
                RefuseCrane(car);
                stage = BoosterStage.Aiming;
                craneRoutine = null;
                Hud.ShowAim(true, AimMessage);
                AimCraneSlot();
                ApplyPlayGate();
                yield break;
            }

            Pay(BoosterKind.Crane);
            if (craneShow == null)
            {
                // 036-d: model xe cẩu là ICraneRig; muốn đổi sang xe cẩu đẹp hơn thì thay dòng new BlockCraneRig này.
                craneShow = new CraneShow(feelConfig, new BlockCraneRig(palette, feelConfig.CraneTruckScale));
            }

            // 036-d: xe cẩu lái vào thì người chơi vẫn chơi (trừ xe bị nhắm, bàn xoay, trụ, booster khác); tới nơi mới khóa,
            // nhấc xe lên là trả lại điều khiển và chơi tiếp trong lúc xe cẩu chở xe ra. Đang dạy thì khóa suốt như cũ.
            bool freePlay = !tutorial.IsGuiding;
            craneShowing = true;
            craneTarget = car;
            stage = freePlay ? BoosterStage.Craning : BoosterStage.Busy;
            ApplyPlayGate();
            RefreshHud();
            // Tạm dừng hoặc rời lượt giữa chừng thì cẩu đứng yên.
            yield return craneShow.Play(board, car, boardCamera, () => CanPlay && !clockPaused && !devHold, () => feedback.Play(SoundCue.SelectCar),
                () =>
                {
                    stage = BoosterStage.Busy;
                    ApplyPlayGate();
                    RefreshHud();
                },
                () => animator.IsBusy,
                () => RemoveCranedCar(target, car, freePlay));
            craneShow.Stop();
            craneShowing = false;
            craneRoutine = null;
            if (!freePlay)
            {
                stage = BoosterStage.Idle;
            }

            tutorial.Craned();
            ApplyPlayGate();
            RefreshHud();
        }

        // 036-d: xe đã bị nhấc rời bãi. Luật cập nhật ngay (xe này không còn chặn đường ai); hình xe vẫn do xe cẩu cầm đi.
        // Không CancelAndSnap vì người chơi có thể đã chạy xe khác: chỉ cập nhật cơ chế và đếm xe này là đã ra.
        private void RemoveCranedCar(GameSession target, int car, bool freePlay)
        {
            target.Crane(car);
            animator.CountCraneExit();
            board.RefreshMechanics(target.State);
            tableButtons.Refresh();
            mechanicsDirty = false;
            stuckWait = 0;
            craneTarget = -1;
            SetStuck(false);
            // Không báo "Đã cẩu xe ra": băng này nằm cùng chỗ với thẻ đếm ngược băng giá nên bị đè, và xe biến mất là người chơi thấy rồi.
            SetMessage("");
            stage = freePlay ? BoosterStage.Idle : BoosterStage.Busy;
            ApplyPlayGate();
            RefreshHud();
        }

        private IEnumerator SolveForPlayer(GameSession target)
        {
            while (animator.IsBusy)
            {
                yield return null;
            }

            SetMessage("Đang tìm đường…");
            var plan = new SolvePlan(target, gameConfig.SolveSteps, gameConfig.SearchMaxStates);
            while (plan.Poll(SearchBudget.Start(gameConfig.BoosterSearchMilliseconds)) == BoosterSearchStatus.Searching)
            {
                yield return null;
            }

            if (plan.Status != BoosterSearchStatus.Ready)
            {
                SetMessage("Chưa tìm được đường, không trừ lượt");
                feedback.Play(SoundCue.StopWall);
            }
            else
            {
                Pay(BoosterKind.Solve);
                SetMessage("");
                foreach (var move in plan.Moves)
                {
                    // Tạm dừng thì chờ; không đi tiếp khi người chơi chưa quay lại màn.
                    while (!CanPlay || clockPaused || devHold)
                    {
                        yield return null;
                    }

                    yield return FocusMove(move);
                    PlayMove(target, move);
                    while (animator.IsBusy)
                    {
                        yield return null;
                    }

                    board.RefreshMechanics(target.State);
                    mechanicsDirty = false;
                    yield return new WaitForSecondsRealtime(feelConfig.SolveStepPauseSeconds);
                }

                tutorial.BoosterUsed(BoosterKind.Solve);
            }

            stage = BoosterStage.Idle;
            boosterRoutine = null;
            ApplyPlayGate();
            RefreshHud();
        }

        // 036: khoanh sáng xe (bàn xoay, trụ) sắp đi một khoảng ngắn trước mỗi nước của Giải hộ, để mắt kịp theo.
        private IEnumerator FocusMove(SolverMove move)
        {
            if (Hud == null || feelConfig.SolveFocusSeconds <= 0)
            {
                yield break;
            }

            float end = Time.unscaledTime + feelConfig.SolveFocusSeconds;
            while (Time.unscaledTime < end)
            {
                focusRects.Clear();
                if (!TryMoveRect(move, out var rect))
                {
                    yield break;
                }

                focusRects.Add(rect);
                Hud.ShowFocus(focusRects);
                yield return null;
            }

            Hud.HideFocus();
        }

        private bool TryMoveRect(SolverMove move, out Rect rect)
        {
            rect = default;
            switch (move.Kind)
            {
                case SolverMoveKind.MoveCar:
                    rect = CarScreenRect.Of(board, boardCamera, move.Index);
                    return true;
                case SolverMoveKind.RotateTable:
                    return tableButtons.TryGetButtonRect(move.Index, out rect);
                default:
                    var point = (Vector2)boardCamera.WorldToScreenPoint(board.PylonPosition(move.Index));
                    rect = Rect.MinMaxRect(point.x - 60, point.y - 60, point.x + 60, point.y + 60);
                    return true;
            }
        }

        // Một nước do máy đi: cùng đường diễn như người chơi, bỏ qua giới hạn của bài dạy.
        private void PlayMove(GameSession target, SolverMove move)
        {
            var before = target.State;
            var result = target.Apply(move);
            if (result.Moved)
            {
                animator.Enqueue(move, before, result);
                tableButtons.Refresh();
            }
        }
    }
}
