using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    public sealed partial class GameBootstrap : MonoBehaviour
    {
        [SerializeField]
        private GameConfig gameConfig;
        [SerializeField]
        private FeelConfig feelConfig;
        [SerializeField]
        private CameraConfig cameraConfig;
        [SerializeField, Tooltip("Catalog prefab xe Kenney; thiếu sẽ dùng xe khối dự phòng.")]
        private CarCatalog carCatalog;
        [SerializeField, Tooltip("Catalog bãi và cơ chế 011; thiếu dùng khối dự phòng.")]
        private MechanicCatalog mechanicCatalog;
        [SerializeField]
        private VisualPalette palette;
        [SerializeField]
        private Camera boardCamera;
        [SerializeField]
        private Canvas canvas;
        [SerializeField]
        private BoardView board;
        [SerializeField]
        private ActionAnimator animator;
        [SerializeField]
        private InputController input;
        [Header("UI dựng trong scene")]
        [SerializeField]
        private NavigationView navigationView;
        [SerializeField]
        private SfxPlayer sfxPlayer;
        [SerializeField]
        private Haptics haptics;
        [SerializeField, Tooltip("018: chữ Combo và bảng kỷ lục; trống thì không hiện.")]
        private ComboFeedback comboFeedback;
        [SerializeField, Tooltip("019: lớp hướng dẫn; trống thì không có bãi tập, vào thẳng màn.")]
        private TutorialView tutorialView = null;
        [SerializeField, Tooltip("Prefab hạt dùng chung tạo bởi Tools/Squeaky Lane/Core Feel.")]
        private FeelEffects feelEffectsPrefab = null;
        private FeelEffects feelEffects;
        private Navigator navigator;
        private FeedbackRouter feedback;
        private TableButtons tableButtons;
        private TutorialDirector tutorial;
        private TutorialLesson[] lessons = Array.Empty<TutorialLesson>();
        private ProgressStore progress;
        private Coroutine transition;
        private bool transitioning, clockPaused;
        private bool winCelebrating;
        private float winDelayRemaining;
        // 021: lớp logo + pháo hoa giữa lúc thắng và bảng thắng; showPending = còn chờ tới lúc chiếu.
        private WinShow winShow;
        private bool winShowPending;
        private int lastCountdownSecond = -1;
        private ConfigProvider configs;
        // 028: phóng to bãi.
        private readonly CameraZoom zoom = new CameraZoom();
        private float edgeZoom = 1;
        public CameraZoom Zoom => zoom;
        private GameSession session;
        private LevelTimer timer;
        private UndoAllowance undos;
        private StuckDetector stuck;
        private HintProvider hints;
        private int[] order;
        private int selected;
        private string levelName, message = "";
        private float hudIn, stuckWait;
        private bool mechanicsDirty;
        private int savedHints;
        public GameSession Session => session;
        private bool CanPlay => !transitioning && navigator != null && navigator.Screen == ScreenState.Playing;
        // 024: đã biết hết đường thắng và có hộp Kẹt xe: khóa bãi, dừng đồng hồ chờ mở hộp. Bãi tập chỉ dùng viền đỏ.
        private bool DeadEnd => navigator != null && navigator.IsStuck && navigationView.HasStuckDialog && (tutorial == null || !tutorial.Active);

        private void Awake()
        {
            if (navigationView == null)
            {
                throw new InvalidOperationException("GameBootstrap cần NavigationView trong scene.");
            }

            configs = new ConfigProvider(gameConfig, feelConfig, cameraConfig, carCatalog, mechanicCatalog);
            Input.simulateMouseWithTouches = true;
            Application.targetFrameRate = configs.Game.TargetFps;
            Application.runInBackground = true;
            progress = new ProgressStore();
            feedback = new FeedbackRouter(sfxPlayer, haptics, feelConfig, progress);
            tableButtons = new TableButtons();
            tutorial = new TutorialDirector(tutorialView, navigationView, tableButtons);
            CreateDevPanel();
            if (feelEffectsPrefab != null)
            {
                feelEffects = Instantiate(feelEffectsPrefab, transform, false);
            }
        }

        private void OnEnable()
        {
            input.Command += Apply;
            input.Pinched += OnPinch;
            input.PinchEnded += zoom.EndPinch;
            tableButtons.Command += Apply;
            feedback.Connect(input, animator, navigationView);
            if (feelEffects != null)
            {
                feelEffects.enabled = true;
                feelEffects.Initialize(animator, board, boardCamera, feelConfig, palette);
                feelEffects.SetTextLayer(navigationView.EffectsLayer);
            }
            if (comboFeedback != null)
            {
                comboFeedback.Initialize(animator, feelConfig, feedback, feelEffects);
            }

            navigationView.Navigate += Navigate;
            navigationView.Undo += Undo;
            navigationView.Hint += RequestHint;
            navigationView.Rescue += RescueFromStuck;
            navigationView.ReplayTutorial += ResetTutorials;
            tutorial.SkipRequested += SkipLesson;
            tutorial.Connect();
            if (session != null)
            {
                CreateSearch(savedHints);
                animator.CancelAndSnap(session.State);
                mechanicsDirty = false;
            }
        }

        private void OnDisable()
        {
            input.Command -= Apply;
            input.Pinched -= OnPinch;
            input.PinchEnded -= zoom.EndPinch;
            tableButtons.Command -= Apply;
            feedback.Disconnect();
            if (comboFeedback != null)
            {
                comboFeedback.Disconnect();
            }

            if (feelEffects != null)
            {
                feelEffects.enabled = false;
            }
            navigationView.Navigate -= Navigate;
            navigationView.Undo -= Undo;
            navigationView.Hint -= RequestHint;
            navigationView.Rescue -= RescueFromStuck;
            navigationView.ReplayTutorial -= ResetTutorials;
            tutorial.SkipRequested -= SkipLesson;
            tutorial.Disconnect();
            navigationView.SetFade(0);
            if (navigationView.Loading != null) { navigationView.Loading.Hide(); }

            if (transition != null)
            {
                StopCoroutine(transition);
            }

            transition = null;
            transitioning = false;
            winCelebrating = false;
            winShowPending = false;
            winDelayRemaining = 0;
            HideWinShow();
            input.Accepting = false;
            tableButtons.SetAccepting(false);
            if (hints != null)
            {
                savedHints = hints.Remaining;
            }

            DisposeSearch();
        }

        private void Start()
        {
            var data = JsonUtility.FromJson<OrderData>(configs.LevelOrder().text);
            if (data.ids == null || data.ids.Length == 0)
            {
                throw new InvalidOperationException("level_order rỗng");
            }

            order = data.ids;
            if (tutorial.Available)
            {
                var files = configs.TutorialLessons();
                lessons = new TutorialLesson[files.Length];
                for (int i = 0; i < files.Length; i++)
                {
                    lessons[i] = TutorialLesson.Parse(files[i].text, files[i].name);
                }
            }

            tableButtons.Initialize(canvas);
            navigator = new Navigator(order.Length);
            navigationView.Initialize(order, progress, UnlockAll);
            winShow = new WinShow(navigationView.DialogLayer, navigationView.DialogIndex, navigationView.Theme, feelConfig);
            winShow.VolleyFired += () => feedback.Play(SoundCue.ConfettiPop);
            if (navigationView.Reward != null) { navigationView.Reward.CoinArrived += () => feedback.Play(SoundCue.Coin); }
            ApplyPlayGate();
            SetBoardVisible(false);
            if (navigationView.Loading != null && feelConfig.StartLoadingSeconds > 0)
            {
                // Menu đã sẵn phía sau; khóa điều hướng tới khi màn đang tải tan.
                transitioning = true;
                transition = StartCoroutine(Boot(navigationView.Loading));
            }
        }

        private IEnumerator Boot(LoadingView loading)
        {
            loading.Show();
            yield return Load(loading, 0, 1, feelConfig.StartLoadingSeconds);
            yield return FadeLoading(loading);
            transitioning = false;
            transition = null;
        }

        private const float MaxLoadingStep = .05f;

        // Thanh tải chạy mềm từ `from` tới `to` trong `seconds` giây.
        private static IEnumerator Load(LoadingView loading, float from, float to, float seconds)
        {
            // Khung hình dựng bãi rất dài: chặn bước thời gian để thanh không nhảy thẳng tới cuối.
            for (float elapsed = 0; elapsed < seconds; elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxLoadingStep))
            {
                loading.SetProgress(Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, elapsed / seconds)));
                yield return null;
            }

            loading.SetProgress(to);
        }

        private IEnumerator FadeLoading(LoadingView loading)
        {
            float duration = feelConfig.LoadingFadeSeconds;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                loading.SetAlpha(1 - elapsed / duration);
                yield return null;
            }

            loading.Hide();
        }

        // Vào màn hoặc rời màn thì hiện màn đang tải; chơi lại cùng màn thì không.
        private static bool ChangesPlace(IReadOnlyList<NavigationCommand> commands)
        {
            for (int i = 0; i < commands.Count; i++)
            {
                var kind = commands[i].Kind;
                if (kind == NavigationCommandKind.StartLevel || kind == NavigationCommandKind.EndLevel) { return true; }
            }

            return false;
        }

        private void LoadLevel(int position)
        {
            winCelebrating = false;
            winShowPending = false;
            winDelayRemaining = 0;
            HideWinShow();
            DisposeSearch();
            selected = (position % order.Length + order.Length) % order.Length;
            var json = configs.Level(order[selected]);
            var level = LevelJsonLoader.Load(json.text, json.name, out var metadata);
            levelName = metadata.Name;
            // Màn cần cơ chế chưa học thì vào bãi tập trước; xong bài sẽ nạp lại đúng vị trí này.
            var lesson = TutorialMechanics.Pending(lessons, level, progress.TutorialSeen);
            session = new GameSession(lesson != null ? lesson.Board : level);
            var setup = new LevelSetup(metadata, selected, gameConfig.TutorialLevelsUntimed, gameConfig.BaseSeconds, gameConfig.SecondsPerMove, gameConfig.UnknownMinimumMoves, gameConfig.HintsPerLevel);
            // Bãi tập: không đồng hồ, gợi ý không giới hạn.
            timer = new LevelTimer(lesson != null ? 0 : setup.TimeLimit, gameConfig.UndoPenalty, gameConfig.HintPenalty, gameConfig.Star3Ratio, gameConfig.Star2Ratio, gameConfig.MaxTickSeconds);
            // 028: lệnh dev đang bật thì cả lượt không ghi tiến trình.
            devTouched = devFreezeTime || DevUnlimited;
            DevStatus = null;
            undos = UndoAllowance.ForAttempt(timer.IsTimed, DevUnlimited ? UndoAllowance.Unlimited : gameConfig.UndosPerAttempt);
            navigationView.OutOfUndos = false;
            // 028: bỏ dở một màn thật thì mất 1 tim (chỉ là hình); bãi tập không tính.
            navigator.LeaveCostsLife = lesson == null && navigationView.HasConfirmDialog;
            CreateSearch(lesson != null || DevUnlimited ? -1 : setup.Hints);
            navigationView.PracticeTitle = lesson != null ? "Bãi tập" : null;
            board.Build(session.Level, session.State, palette, configs.Cars, configs.Mechanics);
            animator.Initialize(board, feelConfig, session.State);
            if (comboFeedback != null)
            {
                comboFeedback.BeginAttempt();
            }

            input.Initialize(boardCamera, board, gameConfig);
            tableButtons.Bind(session, board, boardCamera, gameConfig);
            FitBoardCamera();
            tutorial.Begin(lesson, board, boardCamera, session);
            zoom.Reset(AutoZoom());
            SetMessage("Chạm nửa xe để chạy");
            mechanicsDirty = false;
            lastCountdownSecond = -1;
            stuckWait = 0;
            animator.Paused = false;
            SetBoardVisible(true);
            ApplyPlayGate();
            RefreshHud();
        }

        private void SetBoardVisible(bool visible)
        {
            board.SetVisible(visible);
            tableButtons.SetVisible(visible);
        }

        // Dò kẹt và tìm gợi ý bám theo một phiên chơi; tạo và hủy cùng nhau.
        private void CreateSearch(int hintCount)
        {
            stuck = new StuckDetector(session, gameConfig.SearchMaxStates);
            hints = new HintProvider(session, timer, hintCount, gameConfig.SearchMaxStates);
        }

        private void DisposeSearch()
        {
            if (stuck != null)
            {
                stuck.Dispose();
            }

            if (hints != null)
            {
                hints.Dispose();
            }

            stuck = null;
            hints = null;
        }

        public void Apply(SolverMove command)
        {
            if (!CanPlay || session == null || timer.IsOver || session.IsWin)
            {
                return;
            }

            if (!tutorial.Allows(command, input.LastCommandWasSwipe))
            {
                return;
            }

            var before = session.State;
            var result = session.Apply(command);
            if (!result.Moved)
            {
                SetMessage("Hướng này đang bị chặn");
                if (command.Kind == SolverMoveKind.MoveCar && result.Events.Count > 0)
                {
                    // Không thêm lượt/đổi Core, chỉ diễn Stop đã có cả khi xe bị chặn ngay ô đầu.
                    animator.Enqueue(command, before, result);
                }
                else
                {
                    feedback.Play(SoundCue.StopWall);
                }
                RefreshHud();
                return;
            }

            animator.Enqueue(command, before, result);
            mechanicsDirty = true;
            tutorial.Moved();
            SetMessage("");
            RefreshControls();
        }

        private void RefreshControls()
        {
            tableButtons.Refresh();
            ApplyPlayGate();
            RefreshHud();
        }

        public void Undo()
        {
            // Đã kẹt thì chỉ còn đường qua hộp Kẹt xe, không lùi giá rẻ bằng nút HUD.
            if (!CanPlay || DeadEnd || session == null || session.IsWin || !tutorial.AllowsUndo || !undos.TryUndo(session))
            {
                return;
            }

            timer.ChargeUndo();
            animator.CancelAndSnap(session.State);
            mechanicsDirty = false;
            tutorial.Undone();
            SetMessage("Đã hoàn tác");
            RefreshControls();
            feedback.Play(SoundCue.Undo);
            SetStuck(false);
        }

        // 024: Hoàn tác trong hộp Kẹt xe — lùi về nước gần nhất còn giải được, mất một phần giờ đang còn.
        private void RescueFromStuck()
        {
            if (transitioning || navigator == null || navigator.Screen != ScreenState.Stuck || session == null || !undos.TryRewind(session, stuck.RescueDepth))
            {
                return;
            }

            timer.ChargeFraction(gameConfig.StuckUndoTimeFraction);
            animator.CancelAndSnap(session.State);
            mechanicsDirty = false;
            stuckWait = 0;
            SetMessage("Đã hoàn tác");
            feedback.Play(SoundCue.Undo);
            Navigate(NavigationAction.Rescue, -1);
        }

        // Cho xe dừng hẳn rồi mới mở hộp, để người chơi thấy nước vừa đi dẫn tới đâu.
        private void OpenStuckDialogWhenSettled()
        {
            if (!DeadEnd)
            {
                stuckWait = 0;
                return;
            }

            if (!CanPlay || clockPaused || session.IsWin || animator.IsBusy || mechanicsDirty)
            {
                return;
            }

            stuckWait += Time.unscaledDeltaTime;
            if (stuckWait >= feelConfig.StuckDialogDelaySeconds)
            {
                stuckWait = 0;
                // 027: còn lượt thì cho chọn trong hộp Kẹt xe; hết lượt thì vào thẳng hộp Thất bại.
                navigationView.OutOfUndos = !undos.CanUse;
                Navigate(undos.CanUse ? NavigationAction.Stuck : NavigationAction.OutOfUndos, -1);
            }
        }

        private void RequestHint()
        {
            if (!CanPlay || DeadEnd || session == null || timer.IsOver || session.IsWin || !tutorial.AllowsHint)
            {
                return;
            }

            SetMessage(hints.Request() ? "Đang tìm gợi ý…" : "Đã hết gợi ý");
            RefreshHud();
            feedback.Play(SoundCue.Hint);
        }

        private void Update()
        {
            if (navigationView.RefreshSafeArea() && session != null)
            {
                FitBoardCamera();
            }

            if (winShow != null)
            {
                winShow.Advance(Time.unscaledDeltaTime);
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                // Đang chiếu logo thắng thì nút Back chỉ bỏ qua phần trình diễn.
                if (winShow != null && winShow.Playing)
                {
                    winShow.Skip();
                }
                else
                {
                    Navigate(NavigationAction.Back, -1);
                }
            }

            ApplyPlayGate();
            if (session == null)
            {
                return;
            }

            zoom.Follow(AutoZoom());
            zoom.Advance(Time.unscaledDeltaTime, cameraConfig.AutoZoomSmoothSeconds);

            // Đồng hồ chọn unscaled có chủ đích; dừng ở hộp thoại, lúc thắng/thua và khi đã kẹt chờ mở hộp.
            timer.Tick(Time.unscaledDeltaTime);
            ApplyPlayGate();
            if (CanPlay)
            {
                CheckLevelEnd();
            }

            // Bước giải thích không nhận lệnh nhưng vẫn dò kẹt để viền đỏ hiện đúng lúc.
            if (input.Accepting || tutorial.Active && CanPlay)
            {
                PollSearch();
            }

            if (input.Accepting)
            {
                PlayCountdown();
            }

            if (mechanicsDirty && !animator.IsBusy)
            {
                board.RefreshMechanics(session.State);
                mechanicsDirty = false;
            }

            OpenStuckDialogWhenSettled();
            ApplyPlayGate();
            hudIn -= Time.unscaledDeltaTime;
            if (hudIn <= 0)
            {
                hudIn = .1f;
                RefreshHud();
            } // Chữ đồng hồ chỉ cập nhật 10 Hz, không tạo chuỗi mỗi frame.
        }

        private void CheckLevelEnd()
        {
            // Bài tập kết thúc khi bãi tập thắng hoặc hết bước.
            if (session.IsWin || tutorial.Finished)
            {
                // Core thắng trước hình. Đợi mọi xe chạy hết rồi mới chúc mừng, không cắt xe cuối bằng lớp mờ.
                if (animator.IsBusy)
                {
                    return;
                }

                if (session.IsWin && !winCelebrating)
                {
                    winCelebrating = true;
                    winShowPending = !tutorial.Active && winShow != null && winShow.Available;
                    winDelayRemaining = winShowPending ? feelConfig.WinShowDelaySeconds : feelConfig.WinDialogDelaySeconds;
                    // Ghi sao ngay khi thắng: thoát game giữa lúc trình diễn vẫn giữ kết quả.
                    if (!tutorial.Active && !devTouched)
                    {
                        progress.RecordWin(order[selected], timer.StarsOnWin());
                        progress.AddCoins(gameConfig.CoinsPerWin);
                    }

                    feedback.Result(true);
                    if (feelEffects != null)
                    {
                        feelEffects.Celebrate();
                    }
                }
                else
                {
                    winDelayRemaining -= Time.unscaledDeltaTime;
                }

                if (winDelayRemaining <= 0)
                {
                    if (tutorial.Active)
                    {
                        CompleteLesson();
                        return;
                    }

                    if (winShowPending)
                    {
                        winShowPending = false;
                        winShow.Play();
                        return;
                    }

                    if (winShow != null && winShow.Playing)
                    {
                        return;
                    }

                    FinishAttempt(NavigationAction.Won);
                }
            }
            else if (timer.IsOver)
            {
                feedback.Result(false);
                FinishAttempt(NavigationAction.Lost);
            }
        }

        private void HideWinShow()
        {
            if (winShow != null)
            {
                winShow.Hide();
            }
        }

        private void FinishAttempt(NavigationAction result)
        {
            // Navigate bị bỏ qua khi đang chuyển cảnh; chỉ chốt combo khi lượt thật sự kết thúc.
            if (!CanPlay)
            {
                return;
            }

            if (comboFeedback != null)
            {
                comboFeedback.FinishAttempt(progress, order[selected], result == NavigationAction.Won && !devTouched);
            }

            Navigate(result, -1);
        }

        // Đánh dấu đã học rồi nạp lại vị trí đang chọn: còn bài thì vào bài kế, hết thì vào màn.
        private void CompleteLesson()
        {
            if (!CanPlay || !tutorial.Active)
            {
                return;
            }

            progress.MarkTutorialSeen(tutorial.Lesson.Key);
            tutorial.End();
            Navigate(NavigationAction.Restart, -1);
        }

        private void SkipLesson()
        {
            if (CanPlay && tutorial.Active)
            {
                feedback.Play(SoundCue.Hint);
                CompleteLesson();
            }
        }

        private void ResetTutorials()
        {
            for (int i = 0; i < lessons.Length; i++)
            {
                progress.ResetTutorial(lessons[i].Key);
            }

            navigationView.ShowTutorialReset("Đã bật lại!");
        }

        // Gợi ý và dò kẹt chia nhau một ngân sách thời gian mỗi frame.
        private void PollSearch()
        {
            var budget = SearchBudget.Start(gameConfig.SearchMilliseconds);
            hints.Poll(budget);
            stuck.Poll(budget);
            if (hints.TryTake(out var move))
            {
                // Có lớp hướng dẫn thì chỉ bằng bàn tay; chữ "xe N" chỉ còn dùng khi thiếu lớp này.
                SetMessage(tutorial.ShowHint(move) ? "Làm theo bàn tay" : HintText(move));
                RefreshHud();
            }
            else if (hints.HasFinished && !hints.HasHint)
            {
                SetMessage("Chưa tìm được gợi ý trong ngân sách");
                hints.Cancel();
                RefreshHud();
            }

            bool isStuck = stuck.Status == StuckStatus.Stuck;
            if (isStuck && !navigator.IsStuck)
            {
                feedback.Play(SoundCue.Stuck);
            }

            SetStuck(isStuck);
        }

        private static string HintText(SolverMove move)
        {
            string number = (move.Index + 1).ToString();
            switch (move.Kind)
            {
                case SolverMoveKind.MoveCar: return "Gợi ý: xe " + number + (move.Sign > 0 ? " → / ↓" : " ← / ↑");
                case SolverMoveKind.RotateTable: return "Gợi ý: xoay xe " + number;
                default: return "Gợi ý: xoay trụ " + number;
            }
        }

        private void PlayCountdown()
        {
            int second = Mathf.CeilToInt(timer.Remaining);
            if (timer.IsTimed && timer.Remaining / timer.TimeLimit < gameConfig.LowTimeRatio && second != lastCountdownSecond)
            {
                lastCountdownSecond = second;
                feedback.Play(SoundCue.Countdown);
            }
        }

        private void SetMessage(string value)
        {
            // Bãi tập đã có dòng hướng dẫn, không chồng thêm bong bóng thông báo.
            if (tutorial != null && tutorial.Active)
            {
                value = "";
            }

            message = value;
            // Gửi theo sự kiện để thông báo trùng nội dung vẫn hiện lại; tick HUD 10 Hz không kéo dài tuổi bong bóng.
            navigationView.ShowMessage(value);
        }

        private void FitBoardCamera()
        {
            var viewport = NavigationView.BoardViewport(cameraConfig.PlayingBottomInset);
            board.FitCamera(boardCamera, cameraConfig, viewport);
            bool big = board.Level.Cols * board.Level.Rows >= cameraConfig.AutoZoomFromCells;
            edgeZoom = big ? Mathf.Min(cameraConfig.AutoZoomMax, board.EdgeZoom(boardCamera, cameraConfig, viewport, cameraConfig.AutoZoomEdge)) : 1;
            zoom.Bind(boardCamera, board.transform.position, board.FrameSize, board.FrameOffset, new Vector2(viewport.width, viewport.height), board.FrameHalf);
        }

        // Mức tự phóng theo số xe còn trên bãi. Bãi tập giữ khung thường để vùng sáng và bàn tay khớp chỗ.
        private float AutoZoom()
        {
            if (session == null || tutorial.Active) { return 1; }
            int alive = 0, total = session.State.CarCount;
            for (int i = 0; i < total; i++) { if (session.State.CarAt(i).Alive) { alive++; } }
            return CameraZoom.AutoZoom(edgeZoom, alive, total, cameraConfig.AutoZoomReturnShare);
        }

        private void OnPinch(float factor, Vector2 middle, Vector2 moved)
        {
            if (session == null || tutorial.Active) { return; }
            zoom.Pinch(factor, middle, moved, new Vector2(Screen.width, Screen.height), cameraConfig.PinchMaxZoom);
        }

        private void RefreshHud()
        {
            if (session == null)
            {
                return;
            }

            bool canUndo = CanPlay && !session.IsWin && session.UndoCount > 0 && undos.CanUse;
            navigationView.RefreshHud("Màn " + order[selected] + " · " + levelName, timer, session.State.Moves, hints.Remaining, message, canUndo, !timer.Paused, order.Length, selected, gameConfig, undos.Remaining);
        }

        private void ApplyPlayGate()
        {
            bool playing = CanPlay && !clockPaused && !devHold && !DeadEnd && session != null && !session.IsWin && timer != null && !timer.IsOver;
            bool boardOpen = playing && (tutorial == null || tutorial.AcceptsBoard);
            input.Accepting = boardOpen;
            tableButtons.SetAccepting(boardOpen);
            if (timer != null)
            {
                timer.Paused = !playing || devFreezeTime;
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && navigator != null && navigator.Screen == ScreenState.Playing && session != null && !session.IsWin && !timer.IsOver)
            {
                Navigate(NavigationAction.Pause, -1);
            }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
            {
                OnApplicationPause(true);
            }
        }

#endif
        private void Navigate(NavigationAction action, int index)
        {
            if (navigator == null || transitioning)
            {
                return;
            }

            // Không mở Pause/Back chen vào giữa xe cuối ra cổng và bảng thắng.
            if (session != null && session.IsWin && navigator.Screen == ScreenState.Playing && (action == NavigationAction.Pause || action == NavigationAction.Back))
            {
                return;
            }

            if (action == NavigationAction.SelectLevel && !progress.IsUnlocked(order, index, UnlockAll))
            {
                return;
            }

            var commands = navigator.Handle(action, index);
            if (commands.Count == 0)
            {
                return;
            }

            // Bỏ cuộc vì kẹt cũng kết thúc lượt: phát tiếng thua, không ghi kỷ lục.
            if ((action == NavigationAction.GiveUp || action == NavigationAction.OutOfUndos) && session != null)
            {
                if (comboFeedback != null) { comboFeedback.FinishAttempt(progress, order[selected], false); }
                feedback.Result(false);
            }

            clockPaused = true;
            ApplyPlayGate();
            animator.Paused = navigator.Frozen;
            // Chỉ dọn hoạt hình khi bãi thật sự bị nạp lại hoặc gỡ; mở hộp mất tim thì bãi còn nguyên.
            if (session != null && ReplacesBoard(commands))
            {
                animator.CancelAndSnap(session.State);
                feedback.StopAll();
            }

            transition = StartCoroutine(Transition(commands));
        }

        // Chỉ che đen khi bãi bị nạp lại hoặc gỡ đi. Hộp thoại (Tạm dừng, Tiếp tục, Thắng, Thua) mở và đóng ngay.
        private static bool ReplacesBoard(IReadOnlyList<NavigationCommand> commands)
        {
            for (int i = 0; i < commands.Count; i++)
            {
                var kind = commands[i].Kind;
                if (kind == NavigationCommandKind.StartLevel || kind == NavigationCommandKind.RestartLevel || kind == NavigationCommandKind.EndLevel)
                {
                    return true;
                }
            }

            return false;
        }

        private IEnumerator Transition(IReadOnlyList<NavigationCommand> commands)
        {
            transitioning = true;
            bool cover = ReplacesBoard(commands);
            var loading = navigationView.Loading != null && feelConfig.LoadingSeconds > 0 && ChangesPlace(commands) ? navigationView.Loading : null;
            if (loading != null)
            {
                loading.Show();
                yield return Load(loading, 0, .45f, feelConfig.LoadingSeconds * .45f);
            }
            else if (cover)
            {
                yield return Fade(0, 1);
            }

            for (int i = 0; i < commands.Count; i++)
            {
                var command = commands[i];
                switch (command.Kind)
                {
                    case NavigationCommandKind.StartLevel:
                    case NavigationCommandKind.RestartLevel:
                        LoadLevel(command.LevelIndex);
                        break;
                    case NavigationCommandKind.EndLevel:
                        tutorial.End();
                        navigationView.PracticeTitle = null;
                        DisposeSearch();
                        session = null;
                        timer = null;
                        zoom.Release();
                        SetBoardVisible(false);
                        break;
                    case NavigationCommandKind.PauseClock:
                        clockPaused = true;
                        break;
                    case NavigationCommandKind.ResumeClock:
                        clockPaused = false;
                        break;
                    case NavigationCommandKind.ShowScreen:
                        navigationView.LeaveAction = navigator.PendingLeave;
                        navigationView.ShowScreen(command.Screen);
                        // Nền tối của màn thắng chỉ ở lại phía sau bảng Thắng.
                        if (command.Screen != ScreenState.Won)
                        {
                            HideWinShow();
                        }

                        navigationView.RefreshLevels(progress, UnlockAll);
                        if (comboFeedback != null)
                        {
                            comboFeedback.ShowScreen(command.Screen);
                        }

                        break;
                    case NavigationCommandKind.ShowStuck:
                        navigationView.ShowStuck(true);
                        break;
                    case NavigationCommandKind.HideStuck:
                        navigationView.ShowStuck(false);
                        break;
                    case NavigationCommandKind.ShowHome:
                        navigationView.ShowHome();
                        break;
                }
            }

            if (loading != null)
            {
                yield return Load(loading, .45f, 1, feelConfig.LoadingSeconds * .55f);
                yield return FadeLoading(loading);
            }
            else if (cover)
            {
                yield return Fade(1, 0);
            }
            else if (winShow != null && navigator.Screen == ScreenState.Won)
            {
                // Bảng Thắng vừa mở trên màn trình diễn: logo và pháo tan, nền tối ở lại.
                winShow.Dismiss();
            }

            transitioning = false;
            transition = null;
            animator.Paused = navigator.Frozen;
            ApplyPlayGate();
            RefreshHud();
        }

        private IEnumerator Fade(float from, float to)
        {
            float duration = feelConfig.TransitionSeconds * .5f;
            if (duration > 0)
            {
                for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
                {
                    navigationView.SetFade(Mathf.Lerp(from, to, elapsed / duration));
                    yield return null;
                }
            }

            navigationView.SetFade(to);
        }

        private void SetStuck(bool value)
        {
            var commands = navigator.SetStuck(value);
            for (int i = 0; i < commands.Count; i++)
            {
                navigationView.ShowStuck(commands[i].Kind == NavigationCommandKind.ShowStuck);
            }
        }

        private void LateUpdate()
        {
            tableButtons.UpdatePositions();
            if (session != null)
            {
                tutorial.Tick(CanPlay && !clockPaused && !session.IsWin, animator.IsBusy || mechanicsDirty, Time.unscaledDeltaTime);
            }
        }

        private void OnDestroy()
        {
            if (tableButtons != null)
            {
                tableButtons.Dispose();
            }
        }

        [Serializable]
        private sealed class OrderData
        {
            public int[] ids = null;
        }
    }
}
