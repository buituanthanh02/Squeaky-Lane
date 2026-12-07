using System;
using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // Class thường do GameBootstrap sở hữu (như TableButtons): nối TutorialRunner với vị trí trên màn hình.
    public sealed class TutorialDirector
    {
        private readonly TutorialView view;
        private readonly NavigationView navigation;
        private readonly TableButtons tableButtons;
        private readonly List<Rect> holes = new List<Rect>(8);
        private readonly Vector3[] corners = new Vector3[4];
        private BoardView board;
        private Camera camera;
        private GameSession session;
        private TutorialRunner runner;
        private TutorialStep shown;
        private bool suspendedView;
        // 042: lời giải thích ngoài bài dạy (kẹt xe, hết giờ, xe nhấp nháy sau Hoàn tác).
        private readonly List<TutorialTarget> tipFocus = new List<TutorialTarget>(8);
        private string tipText;
        private float tipLeft;
        private bool tipTimed, tipDrawn;

        public event Action SkipRequested;
        // Không có view trong scene thì bỏ hẳn hướng dẫn, game chạy như trước.
        public bool Available => view != null;
        public bool Active => runner != null;
        public bool Finished => runner != null && runner.IsDone;
        // 029: đang dắt tay từng bước: đồng hồ đứng, bãi chỉ nhận đúng thao tác đang dạy.
        public bool IsGuiding => runner != null && runner.IsGuiding;
        public TutorialLesson Lesson => runner == null ? null : runner.Lesson;

        public TutorialDirector(TutorialView view, NavigationView navigation, TableButtons tableButtons)
        {
            this.view = view;
            this.navigation = navigation;
            this.tableButtons = tableButtons;
        }

        public void Connect()
        {
            if (view == null) { return; }
            view.Continue += Next;
            view.Skip += RequestSkip;
        }

        public void Disconnect()
        {
            if (view == null) { return; }
            view.Continue -= Next;
            view.Skip -= RequestSkip;
            Hide();
        }

        // Gọi mỗi lần nạp bãi; lesson = null là màn chơi thường.
        public void Begin(TutorialLesson lesson, BoardView boardView, Camera boardCamera, GameSession game)
        {
            End();
            board = boardView;
            camera = boardCamera;
            session = game;
            runner = lesson == null ? null : new TutorialRunner(lesson);
        }

        public void End()
        {
            runner = null;
            CloseTip();
            Hide();
        }

        public bool TipOpen => tipText != null;

        // Chiếu sáng vài chỗ kèm một dòng chữ. seconds = 0 thì đợi người chơi chạm; lớn hơn 0 thì tự đóng (chạm vẫn đóng sớm được).
        // Trả false khi không hiện được (không có view, hoặc đang trong bài dạy).
        public bool ShowTip(string text, IReadOnlyList<TutorialTarget> focus, float seconds)
        {
            if (view == null || runner != null) { return false; }
            Hide();
            tipText = text;
            tipFocus.Clear();
            tipFocus.AddRange(focus);
            tipTimed = seconds > 0;
            tipLeft = seconds;
            tipDrawn = false;
            return true;
        }

        public void CloseTip()
        {
            if (tipText == null) { return; }
            tipText = null;
            tipDrawn = false;
            if (view != null) { view.Hide(); }
        }

        public void Hide()
        {
            shown = null;
            suspendedView = false;
            if (view != null) { view.Hide(); }
        }

        // Bãi nhận lệnh khi không có bài, hoặc bước đang hiện cần người chơi thao tác trên bãi.
        public bool AcceptsBoard => runner == null || (shown != null && shown.Action != TutorialAction.Next && shown.Action != TutorialAction.Booster);

        public bool Allows(SolverMove command, bool swipe)
        {
            if (runner == null) { return true; }
            if (shown == null) { return false; }
            if (runner.Allows(command, swipe)) { return true; }
            view.Nudge();
            return false;
        }

        public bool AllowsUndo => runner == null || (shown != null && runner.AllowsUndo);
        public bool AllowsBooster(BoosterKind kind) => runner == null || (shown != null && runner.AllowsBooster(kind));
        public bool AllowsZoom => runner == null || (shown != null && runner.AllowsZoom);
        public bool TeachingZoom => shown != null && shown.Action == TutorialAction.Pinch;

        public bool AllowsCrane(int car)
        {
            if (runner == null) { return true; }
            if (shown != null && runner.AllowsCrane(car)) { return true; }
            view.Nudge();
            return false;
        }

        public void Moved() { Advance(() => runner.Moved()); }
        public void Undone() { Advance(() => runner.Undone()); }
        public void BoosterUsed(BoosterKind kind) { Advance(() => runner.BoosterUsed(kind)); }
        public void Craned() { Advance(() => runner.Craned()); }
        public void Zoomed() { Advance(() => runner.Zoomed()); }

        // Gọi trong LateUpdate, sau khi nút bàn xoay đã cập nhật vị trí. visible = đang chơi và không che bởi hộp thoại.
        // suspended: đang xem trước một booster. Ẩn lời hướng dẫn cho bảng xem trước rộng chỗ nhưng vẫn giữ bước hiện tại,
        // để nút xác nhận còn được phép dùng booster; xem trước xong (hủy) thì hiện lại bước.
        public void Tick(bool visible, bool busy, bool suspended = false)
        {
            if (view == null || board == null) { return; }
            if (tipText != null)
            {
                TickTip(visible);
                return;
            }

            if (suspended && visible && runner != null && !runner.IsDone && shown != null)
            {
                if (!suspendedView)
                {
                    suspendedView = true;
                    view.Hide();
                }

                return;
            }

            if (suspendedView)
            {
                suspendedView = false;
                shown = null;
            }

            // Bước tự chơi giữ nguyên dòng chữ khi xe đang chạy; các bước khác đợi xe dừng để chiếu đúng chỗ.
            bool freePlay = shown != null && shown.Action == TutorialAction.Win;
            if (!visible || (busy && !freePlay) || runner == null || runner.IsDone)
            {
                Hide();
                return;
            }

            TickStep();
        }

        private void TickTip(bool visible)
        {
            if (!visible)
            {
                // Tạm dừng thì cất đi, quay lại hiện tiếp.
                if (tipDrawn) { tipDrawn = false; view.Hide(); }
                return;
            }

            if (!tipDrawn)
            {
                tipDrawn = true;
                view.ShowStep(tipText, true, navigation.PauseRect, false);
            }

            holes.Clear();
            for (int i = 0; i < tipFocus.Count; i++)
            {
                if (TryRect(tipFocus[i], out var rect)) { holes.Add(rect); }
            }

            view.Track(holes, true, EdgeInset(), default);
            if (!tipTimed) { return; }
            tipLeft -= Time.unscaledDeltaTime;
            if (tipLeft <= 0) { CloseTip(); }
        }

        private void TickStep()
        {
            var step = runner.Current;
            if (shown != step)
            {
                shown = step;
                view.ShowStep(step.Text, step.Action == TutorialAction.Next, navigation.PauseRect);
            }

            holes.Clear();
            for (int i = 0; i < step.Focus.Count; i++)
            {
                if (TryRect(step.Focus[i], out var rect)) { holes.Add(rect); }
            }

            // Bước tự chơi và bước phóng to không phủ tối: người chơi cần nhìn cả bãi.
            bool dim = step.Action != TutorialAction.Win && step.Action != TutorialAction.Pinch;
            view.Track(holes, dim, EdgeInset(), Guide(step));
        }

        private TutorialPointer Guide(TutorialStep step)
        {
            switch (step.Action)
            {
                case TutorialAction.Move:
                    int sign = step.Sign == 0 ? 1 : step.Sign;
                    return step.Gesture == TutorialGesture.Tap ? TutorialPointer.Tap(HalfPoint(step.Target, sign)) : DragGuide(step.Target, sign);
                case TutorialAction.RotateTable:
                    int table = TableOf(step.Target);
                    return table >= 0 && tableButtons.TryGetButtonRect(table, out var button) ? TutorialPointer.Tap(button.center) : default;
                case TutorialAction.RotatePylon: return TutorialPointer.Tap(Screen(board.PylonPosition(step.Target)));
                case TutorialAction.Undo: return TutorialPointer.Tap(RectOf(navigation.UndoRect).center);
                case TutorialAction.Crane: return TutorialPointer.Tap(CarRect(step.Target).center);
                case TutorialAction.Pinch: return TutorialPointer.Pinch(BoardPoint((session.Level.Rows - 1) * .5f, (session.Level.Cols - 1) * .5f, LotSurfaceView.Top));
                case TutorialAction.Booster:
                    var slot = navigation.BoosterRect((BoosterKind)step.Target);
                    return slot != null ? TutorialPointer.Tap(RectOf(slot).center) : default;
                default: return default;
            }
        }

        // Điểm giữa của nửa xe nằm về phía sign.
        private Vector2 HalfPoint(int car, int sign)
        {
            var item = board.Car(car).transform;
            float reach = board.Car(car).Length * .25f;
            return Screen(item.position + board.Car(car).PositiveDirection * (sign * reach));
        }

        private TutorialPointer DragGuide(int car, int sign)
        {
            var item = board.Car(car).transform;
            var step = board.Car(car).PositiveDirection * sign;
            return TutorialPointer.Drag(Screen(item.position - step * .3f), Screen(item.position + step * 1.5f));
        }

        private bool TryRect(TutorialTarget target, out Rect rect)
        {
            switch (target.Kind)
            {
                case TutorialTargetKind.Car:
                    rect = CarRect(target.A);
                    return board.Car(target.A).gameObject.activeInHierarchy;
                case TutorialTargetKind.Cell:
                    rect = WithDoor(CellsRect(target.A - .5f, target.B - .5f, target.A + .5f, target.B + .5f, .15f), target.A, target.B);
                    return true;
                case TutorialTargetKind.Gate:
                    rect = GateRect(target.Edge, target.A);
                    return true;
                case TutorialTargetKind.Table:
                    var table = session.Level.Tables[target.A];
                    rect = CellsRect(table.R - .5f, table.C - .5f, table.R + 1.5f, table.C + 1.5f, .15f);
                    if (tableButtons.TryGetButtonRect(target.A, out var button)) { rect = Union(rect, button); }
                    return true;
                case TutorialTargetKind.Pylon:
                    rect = PylonRect(target.A);
                    return true;
                case TutorialTargetKind.Undo:
                    rect = RectOf(navigation.UndoRect);
                    return true;
                case TutorialTargetKind.Booster:
                    var slot = navigation.BoosterRect((BoosterKind)target.A);
                    rect = slot != null ? RectOf(slot) : default;
                    return slot != null;
                default:
                    rect = RectOf(navigation.ClockRect);
                    return true;
            }
        }

        private Rect CarRect(int index) => CarScreenRect.Of(board, camera, index);

        // Khối chữ nhật theo ô bãi (hàng/cột thực), cao thêm height đơn vị.
        private Rect CellsRect(float top, float left, float bottom, float right, float height)
        {
            var first = BoardPoint(top, left, LotSurfaceView.Top);
            var rect = new Rect(first, Vector2.zero);
            for (int i = 1; i < 8; i++)
            {
                rect = Include(rect, BoardPoint((i & 1) == 0 ? top : bottom, (i & 2) == 0 ? left : right,
                    LotSurfaceView.Top + ((i & 4) == 0 ? 0 : height)));
            }

            return rect;
        }

        // 042: ô có cửa dịch chuyển trên tường thì viền sáng trùm luôn cánh cửa (nằm cùng chỗ với cổng mép bãi).
        private Rect WithDoor(Rect rect, int row, int column)
        {
            var portals = session.Level.Portals;
            for (int i = 0; i < portals.Count * 2; i++)
            {
                var face = i % 2 == 0 ? portals[i / 2].A : portals[i / 2].B;
                if (face.R != row || face.C != column) { continue; }
                if (face.Side == Side.W && column == 0) { rect = Union(rect, GateRect(GateEdge.Left, row)); }
                else if (face.Side == Side.E && column == session.Level.Cols - 1) { rect = Union(rect, GateRect(GateEdge.Right, row)); }
                else if (face.Side == Side.N && row == 0) { rect = Union(rect, GateRect(GateEdge.Top, column)); }
                else if (face.Side == Side.S && row == session.Level.Rows - 1) { rect = Union(rect, GateRect(GateEdge.Bottom, column)); }
            }

            return rect;
        }

        // Cổng nằm ngay ngoài mép bãi và cao hơn mặt bãi.
        private Rect GateRect(GateEdge edge, int at)
        {
            float cols = session.Level.Cols, rows = session.Level.Rows;
            const float inside = .35f, outside = .55f, height = .7f;
            switch (edge)
            {
                case GateEdge.Left: return CellsRect(at - .5f, -.5f - outside, at + .5f, -.5f + inside, height);
                case GateEdge.Right: return CellsRect(at - .5f, cols - .5f - inside, at + .5f, cols - .5f + outside, height);
                case GateEdge.Top: return CellsRect(-.5f - outside, at - .5f, -.5f + inside, at + .5f, height);
                default: return CellsRect(rows - .5f - inside, at - .5f, rows - .5f + outside, at + .5f, height);
            }
        }

        private Rect PylonRect(int index)
        {
            var pylon = session.Level.Pylons[index];
            return CellsRect(pylon.R - .5f, pylon.C - .5f, pylon.R + .5f, pylon.C + .5f, .9f);
        }

        private int TableOf(int car)
        {
            var under = Core.Rules.TableRule.TableUnder(session.Level, session.State.CarAt(car), session.Level.Cars[car].Len);
            if (!under.HasValue) { return -1; }
            for (int i = 0; i < session.Level.Tables.Count; i++)
            {
                if (session.Level.Tables[i].R == under.Value.R && session.Level.Tables[i].C == under.Value.C) { return i; }
            }

            return -1;
        }

        // Hình gồm cả huy hiệu và nhãn con của nút HUD.
        private Rect RectOf(RectTransform target)
        {
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(target);
            corners[0] = target.TransformPoint(bounds.min);
            corners[1] = target.TransformPoint(bounds.max);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[1].x, corners[1].y);
        }

        // Chừa mép khi viền đỏ đang nhấp nháy để lớp tối không làm mờ cảnh báo.
        private float EdgeInset() => navigation.StuckEdgeShowing ? navigation.StuckEdgeWidth : 0;

        private Vector2 BoardPoint(float row, float column, float height) => Screen(board.transform.TransformPoint(board.Cell(row, column, height)));
        private Vector2 Screen(Vector3 world) => camera.WorldToScreenPoint(world);

        private static Rect Include(Rect rect, Vector2 point) => Rect.MinMaxRect(Mathf.Min(rect.xMin, point.x), Mathf.Min(rect.yMin, point.y),
            Mathf.Max(rect.xMax, point.x), Mathf.Max(rect.yMax, point.y));

        private static Rect Union(Rect a, Rect b) => Include(Include(a, b.min), b.max);

        private void Advance(Action step)
        {
            if (runner != null) { step(); }
            // Bước tự chơi không đổi sau một nước: không tắt rồi hiện lại.
            if (shown == null || runner == null || runner.Current != shown) { Hide(); }
        }

        private void Next()
        {
            if (tipText != null)
            {
                CloseTip();
                return;
            }

            Advance(() => runner.Next());
        }
        private void RequestSkip() => SkipRequested?.Invoke();
    }
}
