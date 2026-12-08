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
        [SerializeField, Tooltip("032: nhạc nền; trống thì game không có nhạc.")]
        private MusicPlayer musicPlayer = null;
        [SerializeField, Tooltip("018: chữ Combo và bảng kỷ lục; trống thì không hiện.")]
        private ComboFeedback comboFeedback;
        [SerializeField, Tooltip("019: lớp hướng dẫn; trống thì màn không dạy từng bước.")]
        private TutorialView tutorialView = null;
        [SerializeField, Tooltip("Prefab hạt dùng chung.")]
        private FeelEffects feelEffectsPrefab = null;
        private FeelEffects feelEffects;
        private Navigator navigator;
        private FeedbackRouter feedback;
        private TableButtons tableButtons;
        private TutorialDirector tutorial;
        // 029: bài dạy và độ khó của từng màn, xếp theo level_order.
        private TutorialLesson[] lessons = Array.Empty<TutorialLesson>();
        private LevelDifficulty[] difficulties = Array.Empty<LevelDifficulty>();
        private LevelDifficulty difficulty;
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
        private float taughtZoom;
        private GameSession session;
        private LevelTimer timer;
        private UndoAllowance undos;
        private StuckDetector stuck;
        private int[] order;
        private int selected;
        private string levelName;
        private float hudIn, stuckWait, timeUpWait;
        private bool mechanicsDirty;
        private bool CanPlay => !transitioning && navigator != null && navigator.Screen == ScreenState.Playing;
        // 024: đã biết hết đường thắng và có hộp Kẹt xe: khóa bãi, dừng đồng hồ chờ mở hộp.
        private bool DeadEnd => navigator != null && navigator.IsStuck && navigationView.HasStuckDialog && (tutorial == null || !tutorial.IsGuiding);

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
            hearts = new HeartBank(progress, gameConfig.MaxHearts, gameConfig.HeartRegenSeconds);
            if (navigationView != null) { navigationView.HeartPlus = OfferHearts; }
            feedback = new FeedbackRouter(sfxPlayer, haptics, feelConfig, progress, musicPlayer);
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
            input.Command += ApplyFromInput;
            input.Pinched += OnPinch;
            input.PinchEnded += OnPinchEnded;
            input.Panned += OnPan;
            input.CanPan = CanPanBoard;
            tableButtons.Command += Apply;
            feedback.Connect(input, animator, navigationView);
            ConnectEffects();
            if (comboFeedback != null)
            {
                comboFeedback.Initialize(animator, feelConfig, feedback, feelEffects);
            }

            navigationView.Navigate += Navigate;
            BindLevelIntro();
            navigationView.Undo += Undo;
            navigationView.Rescue += RescueFromStuck;
            tutorial.SkipRequested += SkipLesson;
            tutorial.Connect();
            ConnectBoosters();
            if (session != null)
            {
                CreateSearch();
                animator.CancelAndSnap(session.State);
                mechanicsDirty = false;
            }
        }

        // Nối hiệu ứng vào bãi. Tắt object hiệu ứng là nó tự gỡ khỏi animator, nên bật lại phải nối lại.
        private void ConnectEffects()
        {
            if (feelEffects == null)
            {
                return;
            }

            feelEffects.enabled = true;
            feelEffects.Initialize(animator, board, boardCamera, feelConfig, palette);
            feelEffects.SetTextLayer(navigationView.EffectsLayer);
        }

        private void OnDisable()
        {
            input.Command -= ApplyFromInput;
            input.Pinched -= OnPinch;
            input.PinchEnded -= OnPinchEnded;
            input.Panned -= OnPan;
            input.CanPan = null;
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
            navigationView.Rescue -= RescueFromStuck;
            tutorial.SkipRequested -= SkipLesson;
            tutorial.Disconnect();
            DisconnectBoosters();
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
            ReadLevelList();
            tableButtons.Initialize(canvas);
            navigator = new Navigator(order.Length);
            navigationView.Initialize(order, progress, UnlockAll, difficulties);
            InitializeBoosters();
            winShow = new WinShow(navigationView.DialogLayer, navigationView.DialogIndex, navigationView.Theme, feelConfig);
            if (navigationView.Reward != null) { navigationView.Reward.CoinArrived += () => feedback.CoinLanded(); }
            ApplyPlayGate();
            SetBoardVisible(false);
            if (navigationView.Loading != null && feelConfig.StartLoadingSeconds > 0)
            {
                // Menu đã sẵn phía sau; khóa điều hướng tới khi màn đang tải tan.
                transitioning = true;
                transition = StartCoroutine(Boot(navigationView.Loading));
            }
        }

        // Đọc trước độ khó (cho menu) và bài dạy (cho "Xem lại hướng dẫn") của mọi màn trong danh sách.
        private void ReadLevelList()
        {
            difficulties = new LevelDifficulty[order.Length];
            lessons = new TutorialLesson[order.Length];
            for (int i = 0; i < order.Length; i++)
            {
                var json = configs.Level(order[i]);
                difficulties[i] = LevelJsonLoader.LoadInfo(json.text).Difficulty;
                if (tutorial.Available)
                {
                    lessons[i] = TutorialLesson.FromLevel(json.text, json.name);
                }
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
            difficulty = metadata.Difficulty;
            // 029: dạy ngay trên màn thật; bài đã học (hoặc đã Bỏ qua) thì không dạy lại.
            var lesson = lessons[selected] != null && !progress.TutorialSeen(lessons[selected].Key) ? lessons[selected] : null;
            session = new GameSession(level);
            progress.EnterLevelForStuckLesson(order[selected]);
            var setup = new LevelSetup(metadata, selected, gameConfig.TutorialLevelsUntimed, gameConfig.BaseSeconds, gameConfig.SecondsPerMove, gameConfig.UnknownMinimumMoves);
            timer = new LevelTimer(setup.TimeLimit, gameConfig.UndoPenalty, gameConfig.Star3Ratio, gameConfig.Star2Ratio, gameConfig.MaxTickSeconds);
            // 028: lệnh dev đang bật thì cả lượt không ghi tiến trình.
            devTouched = devFreezeTime || DevUnlimited;
            DevStatus = null;
            undos = UndoAllowance.ForAttempt(timer.IsTimed, DevUnlimited ? UndoAllowance.Unlimited : gameConfig.UndosPerAttempt);
            navigationView.OutOfUndos = false;
            // 028: bỏ dở một màn thì mất 1 tim (chỉ là hình).
            navigator.LeaveCostsLife = navigationView.HasConfirmDialog && AtStake(selected);
            CreateSearch();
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
            taughtZoom = 0;
            SetMessage("Chạm nửa xe để chạy");
            mechanicsDirty = false;
            lastCountdownSecond = -1;
            stuckWait = 0;
            timeUpWait = 0;
            ResetUndoWarning();
            animator.Paused = false;
            SetBoardVisible(true);
            BeginIntro();
            ApplyPlayGate();
            RefreshHud();
        }

        private void SetBoardVisible(bool visible)
        {
            board.SetVisible(visible);
            tableButtons.SetVisible(visible);
        }

        // Dò kẹt bám theo một phiên chơi; tạo và hủy cùng nhau.
        private void CreateSearch()
        {
            stuck = new StuckDetector(session, gameConfig.SearchMaxStates);
        }

        private void DisposeSearch()
        {
            if (stuck != null)
            {
                stuck.Dispose();
            }

            stuck = null;
        }

        // 040: chạm (không phải vuốt) vào xe thì đổi sang hướng đáng đi nếu có. Đang dạy chạm nửa xe thì giữ nguyên.
        private void ApplyFromInput(SolverMove command)
        {
            if (gameConfig.TapAssist && command.Kind == SolverMoveKind.MoveCar && !input.LastCommandWasSwipe
                && CanPlay && session != null && !tutorial.Active)
            {
                int sign = TapAssist.Resolve(session.Level, session.State, command.Index, command.Sign, gameConfig.SearchMaxStates, gameConfig.TapAssistMilliseconds,
                    stuck != null ? stuck.KnownPath : null);
                command = new SolverMove(SolverMoveKind.MoveCar, command.Index, sign);
            }

            Apply(command);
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

            // 036-d: xe cẩu đang lái vào: chỉ xe khác được chạy; xe bị nhắm, bàn xoay và trụ đứng yên cho tới khi xe bị nhấc lên.
            if (CraneHolding && (command.Kind != SolverMoveKind.MoveCar || command.Index == craneTarget))
            {
                feedback.Play(SoundCue.StopWall);
                return;
            }

            // 036-e: chạm nước mới giữa lúc đang tua thì bỏ hologram ngay.
            DropRewindGhosts();
            // 040: nước đã biết là làm kẹt thì chặn, không tốn gì, nhắc lại xe nào.
            if (RefuseBlocked(command))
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
                if (command.Kind == SolverMoveKind.MoveCar)
                {
                    feedback.Blocked();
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
            // 036: chạm lại nút Hoàn tác lúc đang xem trước nó thì hủy. Đang xem trước booster khác thì chuyển sang Hoàn tác.
            bool switching = Previewing && previewKind != BoosterKind.Undo;
            if (Previewing && !switching)
            {
                CancelAim();
                return;
            }

            // 036: chạm nút thì xem trước (bóng xe ở chỗ cũ, ngoài bãi tối) rồi bấm nút xác nhận mới lùi thật; bài dạy vẫn lùi ngay.
            if (CanPreviewUndo())
            {
                if (Aiming || Previewing)
                {
                    CancelAim();
                }

                if (TryBeginPreview(BoosterKind.Undo))
                {
                    return;
                }
            }
            else if (switching)
            {
                CancelAim();
                return;
            }

            UndoNow();
        }

        private bool CanPreviewUndo() =>
            CanPlay && !DeadEnd && !IntroOpen && !BoosterOccupied && session != null && !session.IsWin && !timer.IsOver && tutorial.AllowsUndo && undos.CanUse;

        private void UndoNow()
        {
            // Đã kẹt thì chỉ còn đường qua hộp Kẹt xe, không lùi giá rẻ bằng nút HUD.
            var before = session != null ? session.State : null;
            var steps = session != null ? StepsFrom(session.UndoCount - 1) : null;
            if (!CanPlay || DeadEnd || IntroOpen || BoosterOccupied || session == null || session.IsWin || !tutorial.AllowsUndo || !undos.TryUndo(session))
            {
                return;
            }

            timer.ChargeUndo();
            BeginUndoWarning(steps);
            // 036-e: xe chạy lùi về chỗ cũ thay vì nhảy tức thì; cơ chế (cổng, bàn, trụ) cập nhật khi xe về tới (mechanicsDirty).
            int car = animator.Rewind(before, session.State);
            mechanicsDirty = true;
            tutorial.Undone();
            SetMessage("");
            RefreshControls();
            feedback.Play(SoundCue.Undo);
            SetStuck(false);
            ShowUndoCost(car);
        }

        // 024: Hoàn tác trong hộp Kẹt xe — lùi về nước gần nhất còn giải được, mất một phần giờ đang còn.
        private void RescueFromStuck()
        {
            if (transitioning || navigator == null || navigator.Screen != ScreenState.Stuck || session == null)
            {
                return;
            }

            // 040: giữ bãi ngay sau nước sắp bị lùi để xét đúng nước đó (lùi nhiều nước một lần).
            int depth = stuck.RescueDepth;
            var steps = StepsFrom(depth);
            if (!undos.TryRewind(session, depth))
            {
                return;
            }


            timer.ChargeFraction(gameConfig.StuckUndoTimeFraction);
            animator.CancelAndSnap(session.State);
            mechanicsDirty = false;
            stuckWait = 0;
            SetMessage("Đã hoàn tác");
            BeginUndoWarning(steps);
            feedback.Play(SoundCue.Undo);
            Navigate(NavigationAction.Rescue, -1);
        }

        // Cho xe dừng hẳn rồi mới mở hộp, để người chơi thấy nước vừa đi dẫn tới đâu.
        private void OpenStuckDialogWhenSettled()
        {
            if (!DeadEnd)
            {
                stuckWait = 0;
                ClearStuckReason();
                return;
            }

            if (!CanPlay || clockPaused || session.IsWin || animator.IsBusy || mechanicsDirty || BoosterBusy || craneShowing)
            {
                return;
            }

            // 038: vừa phát hiện kẹt thì xe giật mình, bãi rung nhẹ, rồi mới tới hộp.
            if (stuckWait <= 0)
            {
                Jolt();
                BeginStuckReason();
            }

            stuckWait += Time.unscaledDeltaTime;
            // 042: chỉ ra xe nào kẹt rồi mới mở hộp.
            if (ExplainingStuck(stuckWait)) { return; }
            if (stuckWait >= feelConfig.StuckDialogDelaySeconds)
            {
                stuckWait = 0;
                // 027: còn lượt thì cho chọn trong hộp Kẹt xe; hết lượt thì vào thẳng hộp Thất bại.
                navigationView.OutOfUndos = !undos.CanUse;
                Navigate(undos.CanUse ? NavigationAction.Stuck : NavigationAction.OutOfUndos, -1);
            }
        }

        private void Update()
        {
            TickHearts();
            TickMusic();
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
                if (BackFromDevPanel())
                {
                }
                // Đang chiếu logo thắng thì nút Back chỉ bỏ qua phần trình diễn.
                else if (winShow != null && winShow.Playing)
                {
                    winShow.Skip();
                }
                else if (BackFromLevelIntro())
                {
                }
                else if (BackFromBooster())
                {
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

            TickIntro(Time.unscaledDeltaTime);
            // Đồng hồ chọn unscaled có chủ đích; dừng ở hộp thoại, lúc thắng/thua và khi đã kẹt chờ mở hộp.
            timer.Tick(Time.unscaledDeltaTime);
            TickBoosterView(Time.unscaledDeltaTime);
            ApplyPlayGate();
            if (CanPlay)
            {
                CheckLevelEnd();
            }

            // Bước giải thích không nhận lệnh nhưng vẫn dò kẹt để viền đỏ hiện đúng lúc.
            if (!BoosterBusy && !CraneHolding && (input.Accepting || tutorial.Active && CanPlay))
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

            PollUndoWarning();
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
            // 029: dạy xong các bước thì bỏ lớp hướng dẫn, màn chơi tiếp như thường.
            if (tutorial.Finished && !session.IsWin)
            {
                CompleteLesson();
            }

            if (session.IsWin)
            {
                // 029: Đóng băng chỉ giữ đồng hồ trong lúc chơi; thắng là băng tan ngay.
                timer.Thaw();
                // Core thắng trước hình. Đợi mọi xe chạy hết rồi mới chúc mừng, không cắt xe cuối bằng lớp mờ.
                // 029: xe còn trên đường một lối ra thì đợi đi khuất (chạy nhanh hơn), lượt chạm trước đó không phải đợi.
                animator.Hurry = true;
                if (animator.IsBusy || animator.CarsOnRoad > 0 || BoosterBusy || craneShowing)
                {
                    return;
                }

                if (!winCelebrating)
                {
                    winCelebrating = true;
                    CompleteLesson();
                    winShowPending = winShow != null && winShow.Available;
                    winDelayRemaining = winShowPending ? feelConfig.WinShowDelaySeconds : feelConfig.WinDialogDelaySeconds;
                    // Ghi sao ngay khi thắng: thoát game giữa lúc trình diễn vẫn giữ kết quả.
                    if (!devTouched)
                    {
                        progress.RecordWin(order[selected], timer.StarsOnWin());
                        progress.AddCoins(gameConfig.CoinsFor(difficulty));
                        // 034: màn đang đứng là màn ngay sau màn vừa thắng, dù trước đó đã đi xa hơn.
                        progress.CurrentLevel = order[ProgressStore.NextIndex(selected, order.Length)];
                    }

                    // 029: có màn trình diễn thì tiếng thắng đợi nổ cùng pháo; không có thì phát ngay.
                    if (!winShowPending)
                    {
                        feedback.Result(true);
                    }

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
                    if (winShowPending)
                    {
                        winShowPending = false;
                        winShow.Play();
                        feedback.Result(true);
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
                // 038: nhịp báo trước (đồng hồ phồng, xe giật, băng chữ) rồi mới mở bảng. Bãi đã khóa vì hết giờ.
                if (timeUpWait <= 0)
                {
                    Jolt();
                    navigationView.PulseClock(feelConfig.TimeUpLeadSeconds, feelConfig.TimeUpClockPeak);
                    ExplainTimeUp();
                    feedback.Play(SoundCue.Stuck);
                }

                timeUpWait += Time.unscaledDeltaTime;
                if (timeUpWait < feelConfig.TimeUpLeadSeconds || tutorial.TipOpen)
                {
                    return;
                }

                feedback.Result(false);
                FinishAttempt(NavigationAction.Lost);
            }
        }

        // 038: mọi xe còn trong bãi nảy một cái và camera rung nhẹ, báo là lượt chơi có chuyện.
        private void Jolt()
        {
            for (int i = 0; i < board.CarCount; i++)
            {
                var car = board.Car(i);
                if (car != null && car.gameObject.activeSelf) { car.Hit(i % 2 == 0 ? Vector3.right : Vector3.left); }
            }

            if (feelEffects != null) { feelEffects.Shake(feelConfig.LoseCameraShake); }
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

        // Đánh dấu đã học và gỡ lớp hướng dẫn.
        private void CompleteLesson()
        {
            if (!tutorial.Active)
            {
                return;
            }

            progress.MarkTutorialSeen(tutorial.Lesson.Key);
            tutorial.End();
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
                if (lessons[i] != null)
                {
                    progress.ResetTutorial(lessons[i].Key);
                }
            }

            ResetTips();
        }

        private void PollSearch()
        {
            stuck.Poll(SearchBudget.Start(gameConfig.SearchMilliseconds));
            bool isStuck = stuck.Status == StuckStatus.Stuck;
            if (isStuck && !navigator.IsStuck)
            {
                feedback.Play(SoundCue.Stuck);
            }

            SetStuck(isStuck);
        }

        // 042: menu và trong màn mỗi nơi một bài; còn ít giây thì nhạc trong màn nhanh lên (đang đóng băng thì không).
        private void TickMusic()
        {
            if (feedback == null) { return; }
            feedback.InMenu(navigator.Screen == ScreenState.LevelSelect);
            feedback.RushMusic(navigator.Screen == ScreenState.Playing && timer != null && timer.IsTimed && !timer.IsFrozen
                && timer.Remaining <= feelConfig.MusicRushSeconds);
        }

        private void PlayCountdown()
        {
            int second = Mathf.CeilToInt(timer.Remaining);
            if (timer.IsTimed && timer.Remaining / timer.TimeLimit < gameConfig.LowTimeRatio && second != lastCountdownSecond)
            {
                lastCountdownSecond = second;
                feedback.Countdown(second > 0 && second <= feelConfig.LowTimeHapticSeconds);
                navigationView.LowTimeBeat(feelConfig, second);
            }
        }

        private void SetMessage(string value)
        {
            // Đang dạy đã có dòng hướng dẫn, không chồng thêm bong bóng thông báo.
            if (tutorial != null && tutorial.Active)
            {
                value = "";
            }

            // Gửi theo sự kiện để thông báo trùng nội dung vẫn hiện lại; tick HUD 10 Hz không kéo dài tuổi bong bóng.
            navigationView.ShowMessage(value);
        }

        private void FitBoardCamera()
        {
            var viewport = NavigationView.BoardViewport(cameraConfig.PlayingBottomInset);
            board.FitCamera(boardCamera, cameraConfig, viewport);
            bool big = board.Level.Cols * board.Level.Rows >= cameraConfig.AutoZoomFromCells;
            edgeZoom = big ? Mathf.Min(cameraConfig.AutoZoomMax, board.EdgeZoom(boardCamera, cameraConfig, viewport, Mathf.Max(cameraConfig.AutoZoomEdge, board.RoadReach))) : 1;
            zoom.Bind(boardCamera, board.transform.position, board.FrameSize, board.FrameOffset, new Vector2(viewport.width, viewport.height), board.FrameHalf);
        }

        // Mức tự phóng theo số xe còn trên bãi. Đang dạy giữ khung thường để vùng sáng và bàn tay khớp chỗ.
        private float AutoZoom()
        {
            if (session == null || tutorial.Active) { return 1; }
            int alive = 0, total = session.State.CarCount;
            for (int i = 0; i < total; i++) { if (session.State.CarAt(i).Alive) { alive++; } }
            return CameraZoom.AutoZoom(edgeZoom, alive, total, cameraConfig.AutoZoomReturnShare);
        }

        private void OnPinch(float factor, Vector2 middle, Vector2 moved)
        {
            if (session == null || !tutorial.AllowsZoom) { return; }
            float before = zoom.Zoom;
            zoom.Pinch(factor, middle, moved, new Vector2(Screen.width, Screen.height), cameraConfig.PinchMaxZoom);
            // 035: bước dạy phóng to cộng dồn mức đã đổi thật, nên chụm lúc đã thu hết cỡ thì chưa tính.
            if (tutorial.TeachingZoom) { taughtZoom += Mathf.Abs(zoom.Zoom - before); }
        }

        private bool CanPanBoard() => session != null && tutorial.AllowsZoom && zoom.CanPan;

        private void OnPan(Vector2 moved) => zoom.Drag(moved, new Vector2(Screen.width, Screen.height));

        private void OnPinchEnded()
        {
            zoom.EndPinch();
            // Đợi nhấc tay mới qua bước, để dòng chữ không đổi khi người chơi còn đang kéo.
            if (tutorial.TeachingZoom && taughtZoom >= gameConfig.TutorialPinchChange)
            {
                taughtZoom = 0;
                tutorial.Zoomed();
            }
        }

        private void RefreshHud()
        {
            if (session == null)
            {
                return;
            }

            bool canUndo = CanPlay && !IntroOpen && !BoosterOccupied && !session.IsWin && session.UndoCount > 0 && undos.CanUse;
            navigationView.RefreshHud(timer, session.State.Moves, canUndo, HudOpen, order.Length, selected, gameConfig, undos.Remaining, gameConfig.CoinsFor(difficulty));
            RefreshBoosters();
        }

        // Lượt đang chơi bình thường (không tạm dừng, không hộp thoại trong màn, chưa thắng hay thua).
        private bool HudOpen => CanPlay && !clockPaused && !devHold && !DeadEnd && session != null && !session.IsWin && timer != null && !timer.IsOver
            && (tutorial == null || !tutorial.TipOpen);

        private void ApplyPlayGate()
        {
            bool playing = HudOpen && !IntroOpen && !BoosterBusy;
            bool boardOpen = playing && !Aiming && !Previewing && (tutorial == null || tutorial.AcceptsBoard);
            // 029: đang chọn xe cho cẩu thì chạm vào bãi chỉ để chọn xe.
            input.Picking = playing && Aiming;
            input.Accepting = boardOpen || input.Picking;
            tableButtons.SetAccepting(boardOpen && !CraneHolding);
            if (timer != null)
            {
                // Đang dạy từng bước, đang xem bảng giới thiệu, booster đang chạy hay Đóng băng đang bay vào nút thì đồng hồ đứng.
                timer.Paused = !playing || devFreezeTime || tutorial != null && tutorial.IsGuiding || Hud != null && Hud.FreezeLoading;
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

            // 039: không đủ tim để vào lượt mới thì mời mua thay vì chuyển màn.
            if (BlockedByHearts(action, index))
            {
                return;
            }

            var commands = navigator.Handle(action, index);
            if (commands.Count == 0)
            {
                return;
            }

            // Bỏ cuộc vì kẹt hay tự bỏ dở cũng kết thúc lượt: phát tiếng thua, không ghi kỷ lục.
            if ((action == NavigationAction.GiveUp || action == NavigationAction.OutOfUndos || action == NavigationAction.ConfirmLeave) && session != null)
            {
                timer.Thaw();
                if (comboFeedback != null) { comboFeedback.FinishAttempt(progress, order[selected], false); }
                feedback.Result(false);
            }

            ChargeHeart(action);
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

        private BoardMotion.Pieces arriving;
        private bool quietIntro;

        private IEnumerator Transition(IReadOnlyList<NavigationCommand> commands)
        {
            transitioning = true;
            arriving = null;
            bool cover = ReplacesBoard(commands);
            var loading = navigationView.Loading != null && feelConfig.LoadingSeconds > 0 && ChangesPlace(commands) ? navigationView.Loading : null;
            if (loading != null)
            {
                // 038: màn tải mờ vào thay vì đập vào mặt trong một khung hình.
                float rise = feelConfig.LoadingFadeInSeconds;
                loading.SetProgress(0);
                for (float elapsed = 0; elapsed < rise; elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxLoadingStep))
                {
                    loading.SetAlpha(Mathf.Max(.01f, elapsed / rise));
                    yield return null;
                }

                loading.SetAlpha(1);
                yield return Load(loading, 0, .45f, feelConfig.LoadingSeconds * .45f);
            }
            else if (cover)
            {
                // 038: chơi lại không chớp đen nữa: bảng đóng, xe cũ co lại, nạp bãi, xe mới nảy vào.
                if (navigationView.DismissDialogs()) { yield return new WaitForSecondsRealtime(navigationView.DialogCloseSeconds); }
                yield return BoardMotion.Out(board, session, feelConfig.BoardOutSeconds);
            }

            for (int i = 0; i < commands.Count; i++)
            {
                var command = commands[i];
                switch (command.Kind)
                {
                    case NavigationCommandKind.StartLevel:
                    case NavigationCommandKind.RestartLevel:
                        // Chơi lại thì không diễn lại băng độ khó.
                        quietIntro = command.Kind == NavigationCommandKind.RestartLevel;
                        LoadLevel(command.LevelIndex);
                        quietIntro = false;
                        // Giấu xe ngay trong khung vừa dựng để không lóe lên trước khi nảy vào.
                        if (feelConfig.BoardInSeconds > 0) { arriving = BoardMotion.Hide(board, session); }
                        break;
                    case NavigationCommandKind.EndLevel:
                        tutorial.End();
                        ResetBoosters();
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
                        navigationView.LeftByChoice = navigator.LeftByChoice;
                        // 035: hết giờ hay kẹt lúc đang chọn xe cho cẩu thì dọn băng chọn xe trước khi mở hộp.
                        if (command.Screen != ScreenState.Playing && command.Screen != ScreenState.Paused && command.Screen != ScreenState.ConfirmLeave)
                        {
                            DropAim();
                        }

                        navigationView.ShowScreen(command.Screen);
                        ShowHeartStatus(command.Screen);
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
                // 038: HUD lùi ra ngoài trong lúc còn bị che, rồi trượt vào khi màn tải tan.
                if (arriving != null) { navigationView.SlideHudIn(); }
                yield return FadeLoading(loading);
            }
            else if (cover)
            {
                // Khung dựng bãi rất dài: bỏ qua nó trước khi bắt đầu đếm.
                yield return null;
            }
            else if (winShow != null && navigator.Screen == ScreenState.Won)
            {
                // Bảng Thắng vừa mở trên màn trình diễn: logo và pháo tan, nền tối ở lại.
                winShow.Dismiss();
            }

            if (arriving != null)
            {
                yield return BoardMotion.In(arriving, feelConfig.BoardInSeconds, feelConfig.BoardInSpread);
                arriving = null;
            }

            // 030: màn che đã tan: trang chủ (nếu đang về đó) bắt đầu cú đổi số và xu bay.
            navigationView.RevealHome();
            transitioning = false;
            transition = null;
            animator.Paused = navigator.Frozen;
            ApplyPlayGate();
            RefreshHud();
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
                tutorial.Tick(CanPlay && !clockPaused && !session.IsWin && !IntroOpen && !BoosterBusy, animator.IsBusy || mechanicsDirty, Previewing);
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
