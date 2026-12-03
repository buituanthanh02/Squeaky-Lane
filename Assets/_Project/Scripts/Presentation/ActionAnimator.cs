using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    public sealed class ActionAnimator : MonoBehaviour
    {
        private BoardView board;
        private FeelConfig feel;
        private Lane[] lanes;
        private Pose[] poses;
        private bool[] affected;
        private readonly List<Clip> draft = new List<Clip>(128);
        private readonly List<PylonClip> pylons = new List<PylonClip>();
        private float clock;
        public bool Paused { get; set; }
        public event System.Action<MoveEventKind, StopReason?> EventStarted;
        public event System.Action CarStarted;
        public event System.Action<CarView, MoveEvent> CarEventStarted;
        public event System.Action Cancelled;
        // 016: xe bắt đầu bò qua trạm rửa ở ô vòi xịt (tiếng rửa phát lúc này, không đợi tới khi rửa xong).
        public event System.Action WashStarted;
        // 036: xe bắt đầu bò vào hầm cổng nước (thời gian bò, thời gian tới khi lùi ra tới nơi) và lúc đã lùi ra sạch.
        public event System.Action<CarView, WashStationView, float, float> TunnelEntered;
        public event System.Action<CarView> TunnelLeft;
        // Đặt trước EventStarted: sự kiện Spray này đã được nghe từ lúc xe vào trạm.
        public bool SprayAlreadyHeard { get; private set; }
        // Số ô xe vừa trượt trước khi dừng, đặt ngay trước khi bắn CarEventStarted/EventStarted của chính sự kiện đó.
        // Người nghe chỉ đọc trong callback; cách này giữ nguyên chữ ký sự kiện cũ.
        public int LastSlideCells { get; private set; }
        // Xe thứ mấy trong chuỗi ra cổng liên tiếp (1 = xe đầu). Dùng đồng hồ của animator nên Pause không làm chuỗi hết hạn.
        public int ExitCombo { get; private set; }
        // 033: số xe đã ra khỏi bãi theo hình (gồm xe bị cẩu), đặt trước EventStarted; Hoàn tác thì tụt theo.
        public int ExitNumber { get; private set; }
        public bool ExitWasLast => lanes != null && ExitNumber >= lanes.Length;
        // 036-d: xe bị cẩu rời bãi giữa lúc người chơi vẫn chạy xe khác (không CancelAndSnap): tính nó vào số xe đã ra, để tiếng xe cuối đúng.
        public void CountCraneExit() => ExitNumber++;
        private float lastExitClock = float.NegativeInfinity;
        // Luật chỉ lưu thân xe nằm ngang hay dọc; hình còn phải nhớ đầu xe đang quay ngược hay không sau khi xoay trên bàn.
        // Gắn theo chính đối tượng trạng thái nên Hoàn tác (trả lại trạng thái cũ) tự trả đúng hướng đầu xe.
        private ConditionalWeakTable<GameState, bool[]> headings = new ConditionalWeakTable<GameState, bool[]>();
        // 029: xe đã ra đường một lối ra. Không tính vào IsBusy: người chơi chạm xe khác ngay được.
        private readonly RoadTraffic traffic = new RoadTraffic();
        private bool[] onRoad;
        // 036-e: nước đi tạo ra trạng thái này đã đưa xe nào ra khỏi bãi theo hướng nào (0 = không ra); Hoàn tác lùi xe vào lại đúng cổng.
        private ConditionalWeakTable<GameState, Vector3[]> exits = new ConditionalWeakTable<GameState, Vector3[]>();
        public int CarsOnRoad => traffic.Count;
        // Đã thắng: xe còn trên đường chạy nhanh hơn (FeelConfig).
        public bool Hurry { get; set; }
        public bool IsBusy
        {
            get { if (lanes == null) return false; for (int i = 0; i < lanes.Length; i++) if (lanes[i].Head < lanes[i].Clips.Count) return true; return pylons.Count > 0; }
        }
        public void Initialize(BoardView view, FeelConfig config, GameState state)
        {
            board = view; feel = config; clock = 0; draft.Clear(); pylons.Clear();
            lanes = new Lane[state.CarCount]; poses = new Pose[state.CarCount]; affected = new bool[state.CarCount];
            headings = new ConditionalWeakTable<GameState, bool[]>();
            exits = new ConditionalWeakTable<GameState, Vector3[]>();
            onRoad = new bool[state.CarCount];
            for (int i = 0; i < lanes.Length; i++) lanes[i] = new Lane();
            for (int i = 0; i < lanes.Length; i++) { board.Car(i).ConfigureFeel(config); }
            board.ConfigureWash(config);
            CancelAndSnap(state);
        }
        public void CancelAndSnap(GameState state)
        {
            if (lanes == null) return;
            draft.Clear(); pylons.Clear(); traffic.Reset(board.Road); Hurry = false;
            ExitCombo = 0; LastSlideCells = 0; lastExitClock = float.NegativeInfinity;
            ExitNumber = 0;
            for (int i = 0; i < lanes.Length; i++) { if (!state.CarAt(i).Alive) { ExitNumber++; } }
            for (int i = 0; i < lanes.Length; i++) { lanes[i].Clips.Clear(); lanes[i].Head = 0; poses[i] = FromState(state.CarAt(i), i, Reversed(state, i)); lanes[i].End = clock; board.Car(i).ResetFeel(); }
            board.Snap(state);
            // Snap đặt xe theo trục của luật; quay lại đúng hướng đầu xe.
            for (int i = 0; i < lanes.Length; i++) { var p = poses[i]; board.Car(i).SetReversed(p.Reversed); board.Car(i).Show(p.Position, p.Visual, p.Color, p.Mud, p.Alive, p.Scale); }
            // Xe vừa nhảy về tư thế của Core: bỏ vệt cũ để không kéo vạch từ chỗ cũ tới chỗ mới; tắt trạm rửa đang chạy.
            for (int i = 0; i < lanes.Length; i++) { board.Car(i).ClearTrail(); }
            board.CancelWash();
            board.CancelGates();
            UpdateRoofs();
            Cancelled?.Invoke();
        }
        public void Enqueue(SolverMove command, GameState before, MoveResult result)
        {
            draft.Clear(); System.Array.Clear(affected, 0, affected.Length); System.Array.Clear(onRoad, 0, onRoad.Length);
            for (int i = 0; i < poses.Length; i++) poses[i] = FromState(before.CarAt(i), i, Reversed(before, i));
            if (command.Kind == SolverMoveKind.RotatePylon)
            {
                float begin = clock;
                for (int i = 0; i < pylons.Count; i++) if (pylons[i].Index == command.Index) begin = Mathf.Max(begin, pylons[i].End);
                pylons.Add(new PylonClip { Index = command.Index, Start = begin, End = begin + feel.RotateSeconds,
                    From = before.PylonTurnsAt(command.Index) * -90, To = before.PylonTurnsAt(command.Index) * -90 - 90 });
                Remember(result.State);
                return;
            }
            int selected = command.Index; float cursor = 0;
            int slid = 0; // số ô xe đã trượt trước sự kiện hiện tại; Stop dùng để biết va nhẹ hay mạnh
            int accelStep = 0; // chỉ số ô tính từ lúc (re)lăn bánh: về 0 sau khi bò qua trạm rửa để bứt tốc lại
            float accelBase = 0; // 015: số ô đã đi trên đường cong bứt tốc trước ô accelStep = 0 (lùi khỏi thảm cổng rửa)
            var events = result.Events;
            var leftBy = new Vector3[poses.Length];
            for (int e = 0; e < events.Count; e++)
            {
                int firstClip = draft.Count;
                var ev = events[e]; var pose = poses[selected]; var to = pose;
                if (ev.Kind == MoveEventKind.Exit) { leftBy[selected] = Direction(pose.Yaw) * ev.Sign; }
                switch (ev.Kind)
                {
                    case MoveEventKind.Step:
                    {
                        // 014: bứt tốc: ô đầu chậm, nhanh dần tới tốc độ tối đa sau AccelCells ô (FeelConfig.TimeToCell).
                        // Ô kế tiếp có Spray (xe còn bùn vào ô vòi xịt) thì bò chậm WashCrawlSeconds để chổi/bọt kịp rửa.
                        bool crawl = feel.WashCrawlSeconds > 0 && e + 1 < events.Count && events[e + 1].Kind == MoveEventKind.Spray;
                        float step = crawl ? feel.WashCrawlSeconds : feel.SpanDuration(accelBase + accelStep, accelBase + accelStep + 1);
                        to.Position = Position(ev.R, ev.C, pose.Yaw, selected);
                        Add(selected, cursor, step, to, true); if (!crawl) { Curve(accelBase + accelStep, accelBase + accelStep + 1); } cursor += step; slid++;
                        accelStep = crawl ? 0 : accelStep + 1;
                        if (crawl) { accelBase = 0; }
                        if (crawl) { var washClip = draft[draft.Count - 1]; washClip.Crawl = true; draft[draft.Count - 1] = washClip; }
                        break;
                    }
                    case MoveEventKind.Water when ev.Gate.HasValue && board.WashGateAt(ev.Gate.Value) != null:
                    {
                        // 015: cổng nước có hầm rửa: xe bò xuyên hẳn qua hầm ra thảm ngoài bãi (cả thân qua cổng),
                        // đứng một nhịp rồi lùi về mép bãi; Step lùi tiếp theo luật Core như cũ. Không đổi luật, chỉ thêm hình.
                        to.Position += Direction(pose.Yaw) * (ev.Sign * feel.WashGateReachCells); to.Mud = 0;
                        Add(selected, cursor, feel.WashGateCrawlSeconds, to, true);
                        var gateClip = draft[draft.Count - 1]; gateClip.Crawl = true; gateClip.WashGate = true; draft[draft.Count - 1] = gateClip;
                        cursor += feel.WashGateCrawlSeconds;
                        if (feel.WashGatePauseSeconds > 0) { Add(selected, cursor, feel.WashGatePauseSeconds, to); cursor += feel.WashGatePauseSeconds; }
                        // Lùi từ thảm là bứt tốc từ chỗ đứng yên: chia theo từng ô trên đường cong gia tốc (mỗi ô tuyến tính
                        // như Step thường), rồi các ô lùi tiếp theo nối tiếp đường cong đó (accelBase) để không nhảy tốc.
                        float back = feel.WashGateReachCells, done = 0;
                        var backFrom = to; pose.Mud = 0;
                        while (done < back - .0001f)
                        {
                            float next = Mathf.Min(back, Mathf.Floor(done) + 1);
                            var mid = pose; mid.Position = Vector3.Lerp(backFrom.Position, pose.Position, next / back);
                            float span = feel.SpanDuration(done, next);
                            Add(selected, cursor, span, mid, true); Curve(done, next); cursor += span; done = next;
                        }
                        // 036: lùi ra sạch thì khựng một nhịp khoe rồi mới chạy tiếp, bứt tốc lại từ đứng yên.
                        Add(selected, cursor, feel.WashGateShineSeconds, pose);
                        var cleanClip = draft[draft.Count - 1]; cleanClip.Shine = true; draft[draft.Count - 1] = cleanClip;
                        cursor += feel.WashGateShineSeconds;
                        accelStep = 0; accelBase = feel.WashGateShineSeconds > 0 ? 0 : back;
                        break;
                    }
                    case MoveEventKind.Water:
                        to.Position += Direction(pose.Yaw) * (ev.Sign * feel.WaterDipCells); to.Mud = 0;
                        Add(selected, cursor, feel.ExitSeconds * .5f, to, true); cursor += feel.ExitSeconds * .5f;
                        pose.Mud = 0; Add(selected, cursor, feel.ExitSeconds * .5f, pose, true); cursor += feel.ExitSeconds * .5f; break;
                    case MoveEventKind.Exit when board.Road != null:
                        cursor = DriveOntoRoad(selected, Direction(pose.Yaw) * ev.Sign, cursor, slid > 0);
                        break;
                    case MoveEventKind.Exit when feel.StreetExitEnabled && board.StreetCenterOffset > 0:
                    {
                        // 016: xe ra cổng chạy thẳng tới tim phố, cua 90° về phía lối ra gần hơn (đầu xe đi trước,
                        // kể cả khi lùi ra cổng), rồi nhanh dần chạy khuất màn hình. Luật Core không đổi: xe đã ra khỏi bãi.
                        var exitDir = Direction(pose.Yaw) * ev.Sign;
                        float radius = feel.StreetTurnRadius;
                        float straight = board.Car(selected).Length * .5f + board.StreetCenterOffset - radius;
                        to.Position += exitDir * straight;
                        // Đang chạy đủ đà khi tới cổng: đi đều ở tốc độ tối đa 1/StepSeconds, không nhanh dần rồi phanh gấp ở cua.
                        float passSeconds = Mathf.Max(.05f, straight * feel.StepSeconds);
                        Add(selected, cursor, passSeconds, to, true); cursor += passSeconds;
                        bool alongX = Mathf.Abs(exitDir.x) < .5f;
                        float side = alongX ? (to.Position.x >= 0 ? 1 : -1) : (to.Position.z >= 0 ? 1 : -1);
                        var lateral = alongX ? new Vector3(side, 0, 0) : new Vector3(0, 0, side);
                        float endYaw = YawOf(lateral);
                        var turnFrom = to; var centre = turnFrom.Position + lateral * radius;
                        float fromHeading = turnFrom.Visual;
                        const int TurnSteps = 3;
                        for (int k = 1; k <= TurnSteps; k++)
                        {
                            float angle = k * 90f / TurnSteps * Mathf.Deg2Rad;
                            var arc = to;
                            arc.Position = centre - lateral * (radius * Mathf.Cos(angle)) + exitDir * (radius * Mathf.Sin(angle));
                            arc.Yaw = Mathf.LerpAngle(fromHeading, endYaw, (float)k / TurnSteps); arc.Reversed = false;
                            Add(selected, cursor, feel.StreetTurnSeconds / TurnSteps, arc, true); OffBoard(); cursor += feel.StreetTurnSeconds / TurnSteps;
                            to = arc;
                        }
                        to.Yaw = endYaw; to.Reversed = false;
                        to.Position += lateral * feel.StreetRunCells;
                        Add(selected, cursor, feel.StreetRunSeconds, to, true); OffBoard(); cursor += feel.StreetRunSeconds;
                        to.Scale = 0; to.Alive = false; Add(selected, cursor, 0, to); OffBoard();
                        break;
                    }
                    case MoveEventKind.Exit:
                    {
                        to.Position += Direction(pose.Yaw) * (ev.Sign * (board.Car(selected).Length + 1)); to.Scale = 0; to.Alive = false;
                        Add(selected, cursor, feel.GatePassSeconds, to, true); cursor += feel.GatePassSeconds;
                        // Xe lướt xuyên cổng nhanh dần và giữ nguyên cỡ; chỉ thu nhỏ ở phần đuôi khi đã ra ngoài.
                        var exitClip = draft[draft.Count - 1];
                        exitClip.Accelerate = true; exitClip.ShrinkStart = 1 - feel.GateTailRatio;
                        draft[draft.Count - 1] = exitClip;
                        break;
                    }
                    case MoveEventKind.Stop:
                        // Va mạnh hơn khi xe đã trượt dài trước khi dừng.
                        // 040: hình xe ngắn hơn ô nên chồm tới khi đầu xe chạm thật vật cản rồi mới về giữa.
                        float reach = ev.Reason == StopReason.Push ? 0 : board.Car(selected).NoseGap + (ev.OtherCar >= 0 ? SideGap(ev.OtherCar, pose.Yaw) : 0);
                        to.Position += Direction(pose.Yaw) * (ev.Sign * Mathf.Max(reach, feel.BumpDistance * feel.ImpactScale(slid)));
                        Add(selected, cursor, feel.BumpSeconds * .5f, to); Unreserve(selected, pose); cursor += feel.BumpSeconds * .5f;
                        Add(selected, cursor, feel.BumpSeconds * .5f, pose); Unreserve(selected, pose); cursor += feel.BumpSeconds * .5f; break;
                    case MoveEventKind.Paint: case MoveEventKind.Mud: case MoveEventKind.Spray:
                        Effect(selected, ev, cursor);
                        if (ev.Kind == MoveEventKind.Spray && feel.WashCrawlSeconds > 0 && e > 0 && events[e - 1].Kind == MoveEventKind.Step)
                        { var heard = draft[draft.Count - 1]; heard.Washed = true; draft[draft.Count - 1] = heard; }
                        break;
                    case MoveEventKind.Splash:
                        if (ev.OtherCar >= 0) { var splash = poses[ev.OtherCar]; splash.Mud = 1; Add(ev.OtherCar, cursor, 0, splash); } break;
                    case MoveEventKind.Push:
                    {
                        // Hàng bị đẩy đi cùng nhịp với bước kế tiếp của xe tải (cùng chỉ số slid).
                        float pushStep = feel.SpanDuration(accelBase + accelStep, accelBase + accelStep + 1);
                        for (int k = 0; k < ev.PushedCars.Count; k++)
                        {
                            var push = ev.PushedCars[k]; var pushed = poses[push.Car];
                            pushed.Position = Position(push.R, push.C, pushed.Yaw, push.Car); Add(push.Car, cursor, pushStep, pushed, true); Curve(accelBase + accelStep, accelBase + accelStep + 1);
                            for (int fx = 0; fx < push.Effects.Count; fx++) Effect(push.Car, push.Effects[fx], cursor + pushStep);
                        }
                    }
                        // Step tiếp theo của xe tải dùng cùng cursor, để cả hàng chuyển động đồng thời.
                        break;
                    case MoveEventKind.Tele:
                        to.Scale = 0; Add(selected, cursor, feel.TeleSeconds * .5f, to); cursor += feel.TeleSeconds * .5f;
                        to.Yaw = BoardView.Yaw(ev.Axis.Value); to.Reversed = false; to.Position = Position(ev.R, ev.C, to.Yaw, selected);
                        Add(selected, cursor, 0, to); to.Scale = 1; Add(selected, cursor, feel.TeleSeconds * .5f, to); cursor += feel.TeleSeconds * .5f; break;
                    case MoveEventKind.Rotate:
                        to = FromState(result.State.CarAt(selected), selected, false);
                        // Đầu xe quay thêm đúng 90° so với hướng đang thấy: xoay hai lần thì quay ngược hẳn lại.
                        to.Reversed = Mathf.Abs(Mathf.DeltaAngle(to.Yaw, pose.Visual + 90)) > 90;
                        // Luật chỉ kiểm ô đích, không kiểm thân 3D quét lúc xoay: thu nhỏ giữa chừng để không quệt xe cạnh bàn.
                        var middle = pose; middle.Position = Vector3.Lerp(pose.Position, to.Position, .5f);
                        middle.Yaw = pose.Yaw + 45; middle.Scale = feel.RotateMidScale;
                        Add(selected, cursor, feel.RotateSeconds * .5f, middle); cursor += feel.RotateSeconds * .5f;
                        Add(selected, cursor, feel.RotateSeconds * .5f, to); cursor += feel.RotateSeconds * .5f; break;
                }
                if (draft.Count > firstClip)
                { var clip = draft[firstClip]; clip.HasEvent = true; clip.EventKind = ev.Kind; clip.Reason = ev.Reason; clip.EventData = ev; clip.Slide = slid; draft[firstClip] = clip; }
            }
            if (command.Kind == SolverMoveKind.MoveCar && result.Moved)
                for (int i = 0; i < draft.Count; i++) if (draft[i].Car == selected) { var clip = draft[i]; clip.StartsMove = true; clip.StartSign = command.Sign; draft[i] = clip; break; }
            // Tư thế cuối lấy từ Core; không tự suy luật dựa vào vị trí đang render.
            // Xe đã lên đường do hàng xe điều khiển tiếp, không đặt tư thế "đã rời bãi" (ẩn) của Core.
            for (int i = 0; i < affected.Length; i++) if (affected[i] && !onRoad[i]) Add(i, cursor, 0, FromState(result.State.CarAt(i), i, poses[i].Reversed));
            Remember(result.State);
            exits.Remove(result.State);
            exits.Add(result.State, leftBy);
            float start = clock;
            for (int i = 0; i < affected.Length; i++) if (affected[i]) start = Mathf.Max(start, lanes[i].End);
            // Đặt chỗ theo bao quét XZ và thời gian. Bảo thủ: đường giao nhau chờ; đường riêng chạy song song.
            // Chỉ dịch lịch về sau, mỗi xung đột làm vượt ít nhất một reservation cũ nên vòng lặp hữu hạn.
            bool changed;
            do
            {
                changed = false;
                for (int d = 0; d < draft.Count; d++)
                {
                    var next = draft[d]; if (next.Duration <= 0) continue;
                    for (int other = 0; other < lanes.Length; other++)
                    {
                        if (affected[other]) continue;
                        var lane = lanes[other]; float previousEnd = clock;
                        for (int k = lane.Head; k < lane.Clips.Count; k++)
                        {
                            var reserved = lane.Clips[k];
                            // Giữ chỗ cả khi xe đứng đợi giữa các đoạn, không chỉ lúc đang trượt.
                            if (start + next.Start < reserved.Start && start + next.End > previousEnd && next.Swept.Overlaps(Bounds(reserved.From, other)))
                            { start = reserved.Start - next.Start + .0001f; changed = true; }
                            previousEnd = Mathf.Max(previousEnd, reserved.End);
                            if (reserved.Duration <= 0 || start + next.Start >= reserved.End || start + next.End <= reserved.Start) continue;
                            if (!next.Swept.Overlaps(reserved.Swept)) continue;
                            start = reserved.End - next.Start + .0001f; changed = true;
                        }
                    }
                }
            } while (changed);
            for (int i = 0; i < draft.Count; i++)
            {
                var clip = draft[i]; clip.Start += start; lanes[clip.Car].Clips.Add(clip);
                lanes[clip.Car].End = Mathf.Max(lanes[clip.Car].End, clip.End);
            }
        }
        // 036-e: Hoàn tác "tua ngược": luật đã lùi rồi, đây chỉ là hình — xe chạy lùi từ chỗ đang đứng (`from`) về chỗ cũ (`to`).
        // Xe đã ra khỏi bãi thì hiện ngay ngoài cổng rồi lùi vào; xe trên bàn xoay quay ngược; trụ quay ngược; tới nơi thì nhún một cái.
        // Không giữ chỗ chờ nhau (các xe lùi cùng lúc). Chạm nước mới giữa chừng thì nước đó tự xếp sau đoạn lùi của cùng xe.
        // Trả về số thứ tự xe đầu tiên được tua (-1 nếu chỉ trụ hoặc không có gì) để đặt hiệu ứng phạt giờ.
        public int Rewind(GameState from, GameState to)
        {
            if (lanes == null) { return -1; }
            CancelAndSnap(from);
            draft.Clear(); System.Array.Clear(affected, 0, affected.Length);
            ExitNumber = 0;
            exits.TryGetValue(from, out var leftBy);
            float seconds = Mathf.Max(.05f, feel.UndoRewindSeconds);
            int first = -1;
            for (int i = 0; i < lanes.Length; i++)
            {
                var was = to.CarAt(i); var now = from.CarAt(i);
                if (!was.Alive) { ExitNumber++; continue; }
                var target = FromState(was, i, Reversed(to, i));
                if (now.Alive && was.R == now.R && was.C == now.C && was.Axis == now.Axis && was.Mud == now.Mud && was.Color == now.Color) { poses[i] = target; continue; }
                if (first < 0) { first = i; }
                var current = poses[i];
                var travel = target.Position - current.Position;
                if (!now.Alive)
                {
                    var outside = target;
                    var direction = leftBy != null ? leftBy[i] : Vector3.zero;
                    if (direction.sqrMagnitude > .5f)
                    {
                        // Ngay ngoài cổng, trên đúng làn của xe.
                        bool alongX = Mathf.Abs(direction.x) > .5f;
                        float edge = alongX ? board.Level.Cols * .5f - direction.x * target.Position.x : board.Level.Rows * .5f - direction.z * target.Position.z;
                        outside.Position += direction * (edge + board.Car(i).Length * .5f + .3f);
                        outside.Scale = .6f;
                    }
                    else { outside.Scale = 0; }
                    poses[i] = outside;
                    Add(i, 0, seconds, target, true); Soften();
                    Land(i, target, target.Position - outside.Position, seconds);
                }
                else if (was.Axis != now.Axis)
                {
                    // Bàn xoay: đi qua giữa quãng, thu nhỏ như lúc xoay xuôi.
                    var middle = target;
                    middle.Position = Vector3.Lerp(current.Position, target.Position, .5f);
                    middle.Yaw = Mathf.LerpAngle(current.Visual, target.Visual, .5f); middle.Reversed = false; middle.Scale = feel.RotateMidScale;
                    middle.Mud = current.Mud; middle.Color = current.Color;
                    Add(i, 0, seconds * .5f, middle); Add(i, seconds * .5f, seconds * .5f, target);
                }
                else if (Mathf.Abs(travel.x) > .01f && Mathf.Abs(travel.z) > .01f)
                {
                    // Không thẳng hàng (cổng dịch chuyển): co lại ở chỗ này, hiện ra ở chỗ cũ.
                    var gone = current; gone.Scale = 0; Add(i, 0, seconds * .5f, gone);
                    var back = target; back.Scale = 0; Add(i, seconds * .5f, 0, back); Add(i, seconds * .5f, seconds * .5f, target);
                }
                else
                {
                    Add(i, 0, seconds, target, true); Soften();
                    if (travel.sqrMagnitude > .01f) { Land(i, target, travel, seconds); }
                }
            }
            for (int i = 0; i < draft.Count; i++)
            {
                var clip = draft[i]; clip.Start += clock; lanes[clip.Car].Clips.Add(clip);
                lanes[clip.Car].End = Mathf.Max(lanes[clip.Car].End, clip.End);
            }
            for (int p = 0; p < board.Level.Pylons.Count; p++)
            {
                int turnedFrom = from.PylonTurnsAt(p), turnedTo = to.PylonTurnsAt(p);
                if (turnedFrom == turnedTo) { continue; }
                float angle = turnedFrom * -90;
                pylons.Add(new PylonClip { Index = p, Start = clock, End = clock + seconds, From = angle, To = angle + Mathf.DeltaAngle(angle, turnedTo * -90) });
            }
            return first;
        }
        // Đoạn vừa thêm chạy chậm - nhanh - chậm (thấy rõ là xe đang lùi về, không giật).
        private void Soften() { var clip = draft[draft.Count - 1]; clip.Soft = true; draft[draft.Count - 1] = clip; }
        // Tới nơi: trườn quá đà một chút rồi về lại.
        private void Land(int car, Pose target, Vector3 travel, float start)
        {
            if (feel.UndoLandBump <= 0) { return; }
            var over = target; over.Position += travel.normalized * feel.UndoLandBump;
            Add(car, start, .07f, over); Add(car, start + .07f, .1f, target);
        }
        // 029: xe chạy từ cổng ra tim đường, cua theo chiều chạy rồi giao cho hàng xe. Cổng trên gần đường ra thì đi thẳng.
        // 036: qua cổng, qua cua và trên đường cùng một tốc độ (RoadSpeedCells), xe không khựng ở cua rồi lao đi.
        private float DriveOntoRoad(int car, Vector3 exitDir, float cursor, bool rolling)
        {
            var road = board.Road;
            var to = poses[car];
            bool vertical = Mathf.Abs(exitDir.x) < .5f;
            int side = vertical ? RoadRoute.SideOf(to.Position.x) : exitDir.x > 0 ? 1 : -1;
            float toCentre = vertical ? road.HalfZ - exitDir.z * to.Position.z : road.HalfX - exitDir.x * to.Position.x;
            float radius = Mathf.Min(feel.StreetTurnRadius, toCentre);
            bool straightOut = vertical && exitDir.z > 0 && Mathf.Abs(to.Position.x) <= road.ExitRadius + radius;
            // Cổng hai bên: chạy lên. Cổng trên: về phía giữa. Cổng dưới: ra góc gần hơn.
            var along = !vertical ? new Vector3(0, 0, 1) : new Vector3(exitDir.z > 0 ? -side : side, 0, 0);
            float straight = Mathf.Max(0, straightOut ? toCentre : toCentre - radius);
            cursor = DriveThroughGate(car, exitDir, straight, rolling, cursor);
            to = poses[car];
            if (!straightOut)
            {
                var turnFrom = to; var centre = turnFrom.Position + along * radius;
                float fromHeading = turnFrom.Visual, endYaw = YawOf(along);
                const int TurnSteps = 3;
                float stepSeconds = radius * Mathf.PI * .5f / feel.RoadSpeedCells / TurnSteps;
                for (int k = 1; k <= TurnSteps; k++)
                {
                    float angle = k * 90f / TurnSteps * Mathf.Deg2Rad;
                    var arc = to;
                    arc.Position = centre - along * (radius * Mathf.Cos(angle)) + exitDir * (radius * Mathf.Sin(angle));
                    arc.Yaw = Mathf.LerpAngle(fromHeading, endYaw, (float)k / TurnSteps); arc.Reversed = false;
                    Add(car, cursor, stepSeconds, arc, true); OffBoard(); cursor += stepSeconds;
                    to = arc;
                }
                to.Yaw = endYaw;
            }
            else { to.Yaw = YawOf(exitDir); }
            to.Reversed = false;
            Add(car, cursor, 0, to); OffBoard();
            var join = draft[draft.Count - 1]; join.JoinSide = side; draft[draft.Count - 1] = join;
            onRoad[car] = true;
            return cursor;
        }
        // 036: đoạn thẳng từ chỗ đứng ra tới đầu cua. Xe đang trượt (tốc độ tối đa 1/StepSeconds) thì hãm đều trong
        // GateBrakeSeconds xuống tốc độ đường; xe nằm sát cổng thì chạy thẳng tốc độ đường. Luôn thêm ít nhất một đoạn.
        private float DriveThroughGate(int car, Vector3 direction, float distance, bool rolling, float cursor)
        {
            const int Pieces = 3;
            float road = feel.RoadSpeedCells;
            float enter = rolling ? Mathf.Max(road, 1 / feel.StepSeconds) : road;
            float brake = enter > road ? feel.GateBrakeSeconds : 0;
            var to = poses[car];
            bool added = false;
            if (brake > 0 && distance > .001f)
            {
                // Đoạn thẳng ngắn hơn quãng hãm thì co đều các nấc cho vừa.
                float squeeze = Mathf.Min(1, distance / ((enter + road) * .5f * brake));
                for (int k = 0; k < Pieces; k++)
                {
                    float speed = Mathf.Lerp(enter, road, (k + .5f) / Pieces);
                    float length = speed * brake / Pieces * squeeze;
                    to.Position += direction * length; distance -= length;
                    Add(car, cursor, length / speed, to, true); cursor += length / speed; added = true;
                }
            }
            if (!added || distance > .001f)
            {
                to.Position += direction * distance;
                float seconds = added ? distance / road : Mathf.Max(.05f, distance / road);
                Add(car, cursor, seconds, to, true); cursor += seconds;
            }
            return cursor;
        }
        private void DriveTraffic(float seconds)
        {
            if (traffic.Count == 0) { return; }
            float scale = board.Lane != null ? board.Lane.RoadCarScale : 1;
            traffic.Advance(seconds, feel.RoadSpeedCells * (Hurry ? feel.RoadWinHurry : 1), feel.RoadClearanceCells, scale);
            for (int i = 0; i < traffic.Count; i++)
            {
                var rider = traffic[i];
                var view = board.Car(rider.Car);
                var p = traffic.Position(rider, feel.RoadMergeCells, out var heading);
                float size = Mathf.Lerp(1, scale, Mathf.Clamp01(rider.Travelled / Mathf.Max(.01f, feel.RoadMergeCells)));
                var at = new Vector3(p.x, board.Cell(0, 0).y, p.y);
                view.SetReversed(false);
                view.Show(at, YawOf(new Vector3(heading.x, 0, heading.y)), rider.Color, 0, !rider.Done, rider.Done ? 0 : size);
                view.Roll(rider.Moved);
                view.Drive(rider.Done || seconds <= 0 ? 0 : rider.Moved / seconds * feel.StepSeconds);
                if (rider.Done) { view.ClearTrail(); }
            }
        }
        private void Effect(int car, MoveEvent ev, float time)
        {
            var to = poses[car];
            if (ev.Kind == MoveEventKind.Paint) to.Color = ev.Color.Value;
            if (ev.Kind == MoveEventKind.Mud) to.Mud = 1;
            if (ev.Kind == MoveEventKind.Spray) to.Mud = 0;
            Add(car, time, 0, to);
            var effect = draft[draft.Count - 1]; effect.HasEvent = true; effect.EventKind = ev.Kind; effect.EventData = ev; draft[draft.Count - 1] = effect;
            if (ev.Kind == MoveEventKind.Mud)
            { var clip = draft[draft.Count - 1]; clip.ConsumedMud = ev.MudIndex; draft[draft.Count - 1] = clip; }
        }
        private void Add(int car, float start, float duration, Pose to, bool rolling = false)
        {
            var from = poses[car];
            // Xe đang bị push/splash cũng được gom vào cùng lệnh; không tự chạy trước xe tải.
            var swept = Bounds(from, car); var end = Bounds(to, car);
            swept = Rect.MinMaxRect(Mathf.Min(swept.xMin, end.xMin), Mathf.Min(swept.yMin, end.yMin), Mathf.Max(swept.xMax, end.xMax), Mathf.Max(swept.yMax, end.yMax));
            draft.Add(new Clip { Car = car, Start = start, Duration = duration, From = from, To = to, Swept = swept, ConsumedMud = -1,
                RollDistance = rolling ? Vector3.Dot(to.Position - from.Position, Direction(from.Yaw)) : 0 });
            poses[car] = to; affected[car] = true;
        }
        // 016: đoạn chạy ngoài bãi (trên phố) không giữ chỗ: xe khác trong bãi không phải chờ xe đã ra.
        private void OffBoard()
        {
            var clip = draft[draft.Count - 1]; clip.Swept = new Rect(1e5f, 1e5f, 0, 0); draft[draft.Count - 1] = clip;
        }
        // Góc yaw để đầu xe (Direction(yaw)) chỉ theo `forward` trên mặt bãi.
        private static float YawOf(Vector3 forward) => Mathf.Atan2(-forward.z, forward.x) * Mathf.Rad2Deg;
        // Đánh dấu đoạn vừa thêm là phần [from, to] ô của đường cong bứt tốc (xem FeelConfig.CellsAtTime).
        private void Curve(float from, float to)
        {
            var clip = draft[draft.Count - 1]; clip.CurveFrom = from; clip.CurveTo = to; draft[draft.Count - 1] = clip;
        }
        private Rect Bounds(Pose pose, int car)
        {
            bool horizontal = Mathf.Abs(Mathf.Cos(pose.Yaw * Mathf.Deg2Rad)) > .5f;
            float x = horizontal ? board.Car(car).Length - .2f : .78f, z = horizontal ? .78f : board.Car(car).Length - .2f;
            x *= pose.Scale; z *= pose.Scale;
            return new Rect(pose.Position.x - x * .5f, pose.Position.z - z * .5f, x, z);
        }
        // 040: cú chồm chỉ là hình, không giữ chỗ sang ô bên cạnh, để lệnh này không phải đợi xe khác vì nó.
        private void Unreserve(int car, Pose rest)
        {
            var clip = draft[draft.Count - 1]; clip.Swept = Bounds(rest, car); draft[draft.Count - 1] = clip;
        }

        // Khoảng trống phía xe bị đụng: cùng trục thì là đầu/đuôi của nó, khác trục thì là hông (xe rộng 0,78 trong ô 1).
        private float SideGap(int other, float yaw)
        {
            bool inLine = Mathf.Abs(Vector3.Dot(Direction(poses[other].Yaw), Direction(yaw))) > .5f;
            return inLine ? board.Car(other).NoseGap : (1 - .78f) * .5f;
        }

        private Pose FromState(CarState state, int i, bool reversed) => new Pose { Position = board.Position(state, board.Car(i).Length), Yaw = BoardView.Yaw(state.Axis), Reversed = reversed, Color = state.Color, Mud = state.Mud, Alive = state.Alive, Scale = state.Alive ? 1 : 0 };
        private bool Reversed(GameState state, int car) => headings.TryGetValue(state, out var found) && found[car];
        private void Remember(GameState state)
        {
            var saved = new bool[poses.Length];
            for (int i = 0; i < poses.Length; i++) { saved[i] = poses[i].Reversed; }
            headings.Remove(state);
            headings.Add(state, saved);
        }
        private Vector3 Position(int r, int c, float yaw, int i)
        {
            bool horizontal = Mathf.Abs(Mathf.Cos(yaw * Mathf.Deg2Rad)) > .5f;
            return board.Cell(r + (horizontal ? 0 : (board.Car(i).Length - 1) * .5f), c + (horizontal ? (board.Car(i).Length - 1) * .5f : 0));
        }
        private static Vector3 Direction(float yaw) => Quaternion.Euler(0, yaw, 0) * Vector3.right;
        // 028: bảng dev chỉnh tốc độ diễn hoạt để soi; luật không đổi.
        public float Speed { get; set; } = 1;
        private void Update() => Advance(Time.unscaledDeltaTime * Speed);
        public void Advance(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0) throw new System.ArgumentOutOfRangeException(nameof(seconds));
            if (lanes == null || Paused) return;
            clock += seconds;
            for (int i = 0; i < lanes.Length; i++)
            {
                var lane = lanes[i];
                float drive = 0;
                while (lane.Head < lane.Clips.Count)
                {
                    var clip = lane.Clips[lane.Head]; if (clock < clip.Start) break;
                    if (!clip.Started)
                    {
                        clip.Started = true; lane.Clips[lane.Head] = clip;
                        if (clip.StartsMove)
                        {
                            board.Car(i).StartMotion(clip.StartSign);
                            CarStarted?.Invoke();
                        }
                        if (clip.Crawl)
                        {
                            // Xe bắt đầu bò qua trạm rửa: lắc theo chổi, bùn trôi giữa chừng, chổi quay + xịt bọt.
                            board.Car(i).BeginWash(clip.Duration, clip.WashGate);
                            if (!clip.WashGate) { WashStarted?.Invoke(); }
                            var station = clip.WashGate ? board.WashGateAt(clip.EventData.Gate.Value) : board.WashStationAt(clip.EventData.R, clip.EventData.C);
                            // 036: ở hầm, chổi quay tới khi xe lùi ra tới nơi.
                            float busy = clip.WashGate ? clip.Duration + feel.WashGatePauseSeconds + feel.TimeToCell(feel.WashGateReachCells) : clip.Duration;
                            if (station != null) { station.Begin(busy, feel.WashRollerSpinDegrees); }
                            if (station != null && clip.WashGate) { TunnelEntered?.Invoke(board.Car(i), station, clip.Duration, busy); }
                        }
                        if (clip.Shine)
                        {
                            board.Car(i).Celebrate();
                            TunnelLeft?.Invoke(board.Car(i));
                        }
                        if (clip.HasEvent)
                        {
                            LastSlideCells = clip.Slide;
                            if (clip.EventData.Kind == MoveEventKind.Exit)
                            {
                                ExitCombo = clock - lastExitClock <= feel.ComboWindowSeconds ? ExitCombo + 1 : 1;
                                lastExitClock = clock;
                                ExitNumber++;
                                if (clip.EventData.Gate.HasValue)
                                {
                                    var exitGate = board.ColorGateAt(clip.EventData.Gate.Value);
                                    float perCell = board.Road != null ? 1 / feel.RoadSpeedCells : feel.StepSeconds;
                                    if (exitGate != null) { exitGate.Pass(Mathf.Max(feel.GateHoldSeconds, board.Car(i).Length * perCell), feel); }
                                }
                            }
                            board.Car(i).PlayFeel(clip.EventData, clip.Slide);
                            if (clip.EventData.Kind == MoveEventKind.Stop && clip.EventData.OtherCar >= 0)
                            {
                                var direction = board.transform.TransformDirection(Direction(clip.From.Yaw) * clip.EventData.Sign);
                                board.Car(clip.EventData.OtherCar).Hit(direction);
                            }
                            SprayAlreadyHeard = clip.Washed;
                            CarEventStarted?.Invoke(board.Car(i), clip.EventData);
                            EventStarted?.Invoke(clip.EventKind, clip.Reason);
                        }
                    }
                    float t = clip.Duration <= 0 ? 1 : Mathf.Clamp01((clock - clip.Start) / clip.Duration);
                    var from = clip.From; var to = clip.To;
                    // Ra cổng: vị trí theo t² (nhanh dần), cỡ chỉ đổi ở phần đuôi; các đoạn khác tuyến tính như cũ.
                    float travel = clip.Accelerate ? t * t : clip.Soft ? Mathf.SmoothStep(0, 1, t) : t;
                    // 015: đoạn nằm trên đường cong bứt tốc: vị trí theo CellsAtTime để tốc độ tăng liên tục qua ranh giới ô.
                    if (clip.CurveTo > clip.CurveFrom && clip.Duration > 0)
                    {
                        float cells = feel.CellsAtTime(feel.TimeToCell(clip.CurveFrom) + t * clip.Duration);
                        travel = Mathf.Clamp01((cells - clip.CurveFrom) / (clip.CurveTo - clip.CurveFrom));
                    }
                    float shrink = clip.ShrinkStart > 0 ? Mathf.Clamp01((t - clip.ShrinkStart) / Mathf.Max(.0001f, 1 - clip.ShrinkStart)) : t;
                    board.Car(i).SetReversed(t >= 1 ? to.Reversed : from.Reversed);
                    board.Car(i).Show(Vector3.Lerp(from.Position, to.Position, travel), Mathf.LerpAngle(from.Visual, to.Visual, t),
                        t >= 1 ? to.Color : from.Color, t >= 1 ? to.Mud : from.Mud, t >= 1 ? to.Alive : from.Alive, Mathf.Lerp(from.Scale, to.Scale, shrink));
                    board.Car(i).Roll(clip.RollDistance * (travel - clip.RollProgress));
                    clip.RollProgress = travel;
                    lane.Clips[lane.Head] = clip;
                    // Đoạn tức thời đổi chỗ (portal): bỏ vệt để không kéo vạch xuyên bãi.
                    if (clip.Duration <= 0 && (clip.To.Position - clip.From.Position).sqrMagnitude > .0001f) { board.Car(i).ClearTrail(); }
                    if (t < 1)
                    {
                        // Tốc độ đang chạy, chuẩn hóa theo tốc độ tối đa 1/StepSeconds; có dấu theo chiều thân xe.
                        if (clip.Duration > 0) { drive = clip.RollDistance / clip.Duration * feel.StepSeconds; }
                        break;
                    }
                    if (clip.ConsumedMud >= 0) board.ConsumeMud(clip.ConsumedMud);
                    if (clip.JoinSide != 0)
                    {
                        // 036: phần nhịp này xe đã đi trong bãi thì hàng xe không cộng thêm lần nữa.
                        traffic.Join(i, clip.JoinSide, new Vector2(to.Position.x, to.Position.z), board.Car(i).Length, to.Color,
                            Mathf.Clamp(seconds - (clock - clip.Start), 0, seconds));
                    }
                    lane.Head++;
                }
                if (lane.Head == lane.Clips.Count && lane.Head > 0) { lane.Head = 0; lane.Clips.Clear(); }
                board.Car(i).Drive(drive);
            }
            DriveTraffic(seconds);
            board.AdvanceGates(seconds);
            for (int i = 0; i < lanes.Length; i++)
            {
                if (board.Car(i).gameObject.activeSelf) { board.Car(i).AdvanceFeel(seconds); }
            }
            UpdateRoofs();
            for (int i = 0; i < pylons.Count;)
            {
                var p = pylons[i]; if (clock < p.Start) { i++; continue; }
                if (!p.Started) { p.Started = true; pylons[i] = p; EventStarted?.Invoke(MoveEventKind.Pyl, null); }
                float t = Mathf.Clamp01((clock - p.Start) / (p.End - p.Start)); board.SetPylon(p.Index, Mathf.Lerp(p.From, p.To, t));
                if (t >= 1) pylons.RemoveAt(i); else i++;
            }
        }
        // Chỉ xe đã chạy xong mới tính là đứng dưới mái; xe đang đi qua vẫn được mái che.
        private void UpdateRoofs()
        {
            if (board == null || !board.HasWashStations) { return; }
            if (parkedArea == null) { parkedArea = ParkedArea; }
            board.UpdateWashRoofs(parkedArea, lanes.Length);
        }
        private System.Func<int, Rect?> parkedArea;
        private Rect? ParkedArea(int car)
        {
            if (lanes[car].Head < lanes[car].Clips.Count || !poses[car].Alive || traffic.Contains(car)) { return null; }
            return Bounds(poses[car], car);
        }
        private void OnDisable()
        {
            if (lanes == null) { return; }
            for (int i = 0; i < lanes.Length; i++)
            {
                lanes[i].Clips.Clear(); lanes[i].Head = 0; lanes[i].End = clock;
                if (board != null && board.Car(i) != null) { board.Car(i).ResetFeel(); }
            }
            pylons.Clear();
            traffic.Clear();
            if (board != null) { board.CancelWash(); board.CancelGates(); }
            Cancelled?.Invoke();
        }
        private sealed class Lane { public readonly List<Clip> Clips = new List<Clip>(64); public int Head; public float End; }
        // Yaw là trục chạy theo luật (dùng tính đường đi); Visual là hướng đầu xe nhìn thấy.
        private struct Pose { public Vector3 Position; public float Yaw, Scale; public TileColor Color; public int Mud; public bool Alive, Reversed; public float Visual => Reversed ? Yaw + 180 : Yaw; }
        private struct Clip { public int Car, ConsumedMud, StartSign, Slide, JoinSide; public bool Accelerate; public float ShrinkStart, CurveFrom, CurveTo; public float Start, Duration, RollDistance, RollProgress; public float End => Start + Duration; public Pose From, To; public Rect Swept; public bool Started, HasEvent, StartsMove, Crawl, WashGate, Washed, Shine, Soft; public MoveEventKind EventKind; public StopReason? Reason; public MoveEvent EventData; }
        private struct PylonClip { public int Index; public float Start, End, From, To; public bool Started; }
    }
}
