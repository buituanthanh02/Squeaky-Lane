using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    public sealed class NavigationView : MonoBehaviour
    {
        [Header("Vùng an toàn và các panel do bạn dựng trong Canvas")]
        [SerializeField] private RectTransform safeAreaRoot;
        [SerializeField] private CanvasGroup levelSelect, playing, paused, won, lost, stuckBanner;
        [SerializeField] private Image fadeOverlay;
        [Header("Danh sách màn")]
        [SerializeField] private Transform levelButtonContent;
        [SerializeField] private Button levelButtonPrefab;
        [Header("Chữ và thanh giờ")]
        [SerializeField] private TMP_Text levelTitle, clockText, movesText, messageText, wonText, lostText;
        [SerializeField] private Image clockFill;
        [SerializeField] private Color normalClock = new Color(.3f, .8f, 1), lowClock = new Color(1, .3f, .35f);
        [SerializeField, Tooltip("Skin013; thiếu giữ hiển thị cũ. Không sở hữu điều hướng.")] private UiTheme theme = null;
        [Header("Nút — không cần gán On Click thủ công")]
        [SerializeField] private Button pauseButton, resumeButton, nextButton, undoButton;
        [SerializeField] private Button[] restartButtons = Array.Empty<Button>();
        [SerializeField] private Button[] levelSelectButtons = Array.Empty<Button>();
        [SerializeField] private Toggle[] soundToggles = Array.Empty<Toggle>(), hapticsToggles = Array.Empty<Toggle>();
        [Header("013 S2 · trang trí HUD; không phải control điều hướng")]
        [SerializeField] private TMP_Text undoBadge = null;
        [SerializeField] private CanvasGroup messageBubble = null;
        [Header("013 S3 · nút phụ")]
        [SerializeField, Tooltip("Nút phụ cũng là Tiếp tục (vd dấu X ở góc hộp thoại Tạm dừng).")] private Button[] extraResumeButtons = Array.Empty<Button>();
        [Header("016 · Main menu (để trống = mở thẳng Chọn màn như trước). Menu Editor '016 UI/Build Main Menu' dựng và gán.")]
        [SerializeField] private CanvasGroup mainMenu = null, menuSettings = null;
        [SerializeField] private Button menuPlayButton = null, menuLevelsButton = null, menuSettingsButton = null;
        [SerializeField] private TMP_Text menuPlayLabel = null;
        [SerializeField, Tooltip("Nút về main menu (ví dụ nút nhà trên màn Chọn màn).")] private Button[] homeButtons = Array.Empty<Button>();
        [SerializeField, Tooltip("Nút đóng hộp Cài đặt của main menu.")] private Button[] menuSettingsCloseButtons = Array.Empty<Button>();
        [SerializeField, Tooltip("Sprite nền ô màn đang chơi tới (nổi bật). Trống = giữ sprite prefab.")] private Sprite levelCurrentSprite = null;
        [SerializeField, Tooltip("016: viền đỏ nhấp nháy khi kẹt xe; gán rồi thì không hiện bảng chữ Kẹt xe. Menu '016 UI/Build Stuck Edge' dựng và gán.")] private CanvasGroup stuckEdge = null;
        [SerializeField, Tooltip("019: nút Xem lại hướng dẫn trong Cài đặt của main menu. Menu '019 UI/Build Tutorial' dựng và gán.")] private Button replayTutorialButton = null;
        [SerializeField] private TMP_Text replayTutorialLabel = null;
        private string replayTutorialText;
        [SerializeField, Tooltip("023: bảng Thắng kiểu nhận thưởng và ô tiền ở menu; trống = bảng Thắng cũ. Menu '023 UI/Build Reward' gán.")] private RewardView reward = null;
        public RewardView Reward => reward;
        [Header("030 · Trang chủ động (menu '030 UI/Apply Menu Motion'; trống thì trang chủ đứng yên)")]
        [SerializeField, Tooltip("Xe nhún, mắt, logo và bong bóng.")] private MenuIdleView menuIdle = null;
        [SerializeField, Tooltip("Cú phồng đổi số trên nút màn sau khi thắng.")] private PlayButtonPop playPop = null;
        [SerializeField, Tooltip("Lớp lóe trắng trên nút màn.")] private Image playPopFlash = null;
        [SerializeField, Tooltip("Hình lóe theo độ khó: Thường, Khó, Siêu khó.")] private Sprite[] playPopFlashes = Array.Empty<Sprite>();
        [SerializeField, Min(0), Tooltip("Xu chờ ngần này rồi mới bay, để cú đổi số trên nút diễn trước.")] private float coinDelayAfterPop = .6f;
        // Màn đang ghi trên nút lúc người chơi rời trang chủ; sau khi thắng nút giữ số này tới lúc lóe.
        private int faceIndex = -1, popTarget = -1;
        // 030: trang chủ đã hiện ra hẳn: cho nút đổi số và xu bay bắt đầu.
        public void RevealHome()
        {
            if (playPop != null) { playPop.Release(); }
            if (reward != null) { reward.Release(); }
        }
        private void FollowPage(int page) { if (menuIdle != null) { menuIdle.SetHomePage(page == MenuPager.Home); } }
        // Về trang chủ từ bảng Thắng: nút còn ghi màn cũ, phồng lên, lóe rồi mới đổi. Trả về false nếu không đổi gì.
        private bool PopHomeButton()
        {
            if (playPop == null || difficultyView == null || ids == null || !Application.isPlaying) { return false; }
            int from = faceIndex, to = homeIndex;
            if (from < 0 || to < 0 || from >= ids.Length || to >= ids.Length || from == to) { return false; }
            difficultyView.ShowHome(from + 1, DifficultyAt(from));
            int look = (int)DifficultyAt(to);
            if (playPopFlash != null && look >= 0 && look < playPopFlashes.Length) { playPopFlash.sprite = playPopFlashes[look]; }
            popTarget = to;
            playPop.Play(() => difficultyView.ShowHome(to + 1, DifficultyAt(to)), true);
            faceIndex = to;
            return true;
        }
        [SerializeField, Tooltip("030: khung bảng Thắng đổi màu theo độ khó. Menu '030 UI/Apply Dialog Frames' gán; trống thì giữ một màu.")] private DialogSkin wonSkin = null;
        [Header("024 · Hộp Kẹt xe và Thất bại (trống = chỉ viền đỏ như cũ). Menu '024 UI/Build Stuck Dialogs' dựng và gán.")]
        [SerializeField] private CanvasGroup stuckDialog = null, failedDialog = null;
        [SerializeField] private Button stuckUndoButton = null, stuckRestartButton = null, failedRetryButton = null, failedCloseButton = null;
        [SerializeField] private TMP_Text stuckUndoLabel = null, failedTitle = null;
        [SerializeField, Tooltip("026: dòng chữ trong hộp Thất bại; hết giờ thì đổi thành \"Hết giờ!\".")] private TMP_Text failedMessage = null;
        [Header("028 · Nút Trang chủ và hộp mất tim (trống = rời màn không hỏi). Menu '028 UI/Build Home Buttons' dựng và gán.")]
        [SerializeField, Tooltip("Nút Trang chủ trên các hộp thoại trong màn.")] private Button[] dialogHomeButtons = Array.Empty<Button>();
        [SerializeField] private CanvasGroup confirmDialog = null;
        [SerializeField, Tooltip("Nút chấp nhận mất tim; chữ đổi theo việc đang chờ.")] private Button confirmAcceptButton = null;
        [SerializeField, Tooltip("Nút ở lại: Chơi tiếp và dấu X.")] private Button[] confirmStayButtons = Array.Empty<Button>();
        [SerializeField] private TMP_Text confirmAcceptLabel = null;
        public bool HasConfirmDialog => confirmDialog != null;
        // Lớp nối đặt trước khi mở hộp: Restart, LevelSelect hoặc Home.
        public NavigationAction LeaveAction { get; set; }
        [SerializeField, Tooltip("028: ba trang menu trượt ngang; trống thì menu cũ (Chọn màn nằm dưới, Cài đặt là hộp). Menu '028 UI/Build Menu Pages'.")] private MenuPager pager = null;
        [SerializeField, Tooltip("028: tab Trang chủ.")] private Button menuHomeButton = null;
        public MenuPager Pager => pager;
        [SerializeField, Tooltip("028: màn đang tải; trống thì chỉ chớp đen. Menu '028 UI/Build Loading' dựng và gán.")] private LoadingView loading = null;
        public LoadingView Loading => loading;
        [Header("029 · Booster và độ khó (menu '029 UI/Build Boosters' dựng và gán)")]
        [SerializeField] private BoosterHud boosterHud = null;
        [SerializeField] private BoosterDialogs boosterDialogs = null;
        [SerializeField] private DifficultyView difficultyView = null;
        public BoosterHud Boosters => boosterHud;
        public BoosterDialogs Dialogs => boosterDialogs;
        public DifficultyView Difficulty => difficultyView;
        private LevelDifficulty[] difficulties;
        // 027: lớp nối đặt true trước khi mở hộp Thất bại vì kẹt mà hết lượt hoàn tác.
        public bool OutOfUndos { get; set; }
        public bool HasStuckDialog => stuckDialog != null && failedDialog != null;
        // Hoàn tác trong hộp Kẹt xe: lớp nối lùi nước và trừ giờ rồi mới đóng hộp.
        public event Action Rescue;
        private ScreenState shownScreen;
        // Lớp HUD lúc chơi: hiệu ứng chữ trên bãi vẽ ở đây, nằm dưới các hộp thoại.
        public RectTransform EffectsLayer => playing != null ? (RectTransform)playing.transform : null;
        // 021: màn trình diễn thắng chèn ngay dưới bảng Thắng để bảng hiện đè lên nền tối.
        public UiTheme Theme => theme;
        public RectTransform DialogLayer => won != null ? (RectTransform)won.transform.parent : null;
        public int DialogIndex => won != null ? won.transform.GetSiblingIndex() : 0;
        public RectTransform PauseRect => pauseButton != null ? (RectTransform)pauseButton.transform : null;
        public RectTransform UndoRect => (RectTransform)undoButton.transform;
        // 029: vùng của một ô booster để lớp hướng dẫn chiếu sáng.
        public RectTransform BoosterRect(BoosterKind kind)
        {
            if (kind == BoosterKind.Undo) { return UndoRect; }
            var slot = boosterHud != null ? boosterHud.Slot(kind) : null;
            return slot != null ? slot.Rect : null;
        }
        public RectTransform ClockRect => clockFill.rectTransform;
        public bool StuckEdgeShowing => stuckEdge != null && stuckPulsing;
        public float StuckEdgeWidth => theme != null ? theme.StuckEdgeWidth : 0;
        public event Action ReplayTutorial;
        private bool stuckPulsing;
        private float stuckAge;
        private int nextLevelIndex;
        // 029: màn người chơi tự chọn ở trang Chọn màn (-1 = theo tiến trình). Giữ đến khi thắng một màn.
        private int chosenIndex = -1;
        private int homeIndex;
        private ProgressStore shownProgress;
        private bool shownUnlockAll;
        // Màn đang hiện trên nút ở trang chủ.
        public int HomeLevelIndex => homeIndex;
        private Sprite levelNormalSprite;
        private float messageAge;
        private Button[] levelButtons;
        private TMP_Text[] levelLabels;
        private int[] ids;
        private Rect lastSafe;
        private int lastWidth, lastHeight;
        private bool initialized;
        private TMP_Text nextLabel, undoLabel;
        public event Action<NavigationAction, int> Navigate;
        public event Action Undo, ButtonClicked;
        public event Action<bool> SoundChanged, HapticsChanged;

        public void Initialize(int[] order, ProgressStore progress, bool unlockAll, LevelDifficulty[] levelDifficulties = null)
        {
            if (initialized) return;
            difficulties = levelDifficulties;
            if (safeAreaRoot == null || levelSelect == null || playing == null || paused == null || won == null || lost == null || stuckBanner == null ||
                fadeOverlay == null || levelButtonContent == null || levelButtonPrefab == null || levelTitle == null || clockText == null || movesText == null ||
                messageText == null || wonText == null || lostText == null || clockFill == null || pauseButton == null || resumeButton == null || nextButton == null || undoButton == null)
                throw new InvalidOperationException("NavigationView còn thiếu ô Inspector. Xem bảng gán trong hướng dẫn 009; chưa cần sửa scene bằng code.");
            initialized = true; ids = order;
            nextLabel = nextButton.GetComponentInChildren<TMP_Text>(true);
            if (nextLabel == null) throw new InvalidOperationException("Next Button cần TextMeshPro con");
            undoLabel = undoButton.GetComponentInChildren<TMP_Text>(true);
            if (undoLabel == null) throw new InvalidOperationException("Undo Button cần TextMeshPro con");
            pauseButton.onClick.AddListener(() => Send(NavigationAction.Pause));
            resumeButton.onClick.AddListener(() => Send(NavigationAction.Resume));
            // Bảng nhận thưởng dùng nút này làm "Tiếp tục" (về main menu) thay vì sang thẳng màn kế.
            if (reward == null) { nextButton.onClick.AddListener(() => Send(NavigationAction.NextLevel)); }
            else { reward.Initialize(); reward.Continue += () => Send(NavigationAction.LevelSelect); }
            foreach (var button in extraResumeButtons) { if (button == null) throw new InvalidOperationException("Extra Resume Buttons có ô trống"); button.onClick.AddListener(() => Send(NavigationAction.Resume)); }
            undoButton.onClick.AddListener(() => { ButtonClicked?.Invoke(); Undo?.Invoke(); });
            foreach (var button in restartButtons) { if (button == null) throw new InvalidOperationException("Restart Buttons có ô trống"); button.onClick.AddListener(() => Send(NavigationAction.Restart)); }
            foreach (var button in levelSelectButtons) { if (button == null) throw new InvalidOperationException("Level Select Buttons có ô trống"); button.onClick.AddListener(() => Send(NavigationAction.LevelSelect)); }
            if (stuckUndoButton != null) { stuckUndoButton.onClick.AddListener(() => { ButtonClicked?.Invoke(); Rescue?.Invoke(); }); }
            if (stuckRestartButton != null) { stuckRestartButton.onClick.AddListener(() => Send(NavigationAction.GiveUp)); }
            if (failedRetryButton != null) { failedRetryButton.onClick.AddListener(() => Send(NavigationAction.Restart)); }
            if (failedCloseButton != null) { failedCloseButton.onClick.AddListener(() => Send(NavigationAction.LevelSelect)); }
            foreach (var button in dialogHomeButtons) { if (button == null) throw new InvalidOperationException("Dialog Home Buttons có ô trống"); button.onClick.AddListener(() => Send(NavigationAction.Home)); }
            if (confirmAcceptButton != null) { confirmAcceptButton.onClick.AddListener(() => Send(NavigationAction.ConfirmLeave)); }
            foreach (var button in confirmStayButtons) { if (button == null) throw new InvalidOperationException("Confirm Stay Buttons có ô trống"); button.onClick.AddListener(() => Send(NavigationAction.Resume)); }
            foreach (var toggle in soundToggles) if (toggle != null) toggle.onValueChanged.AddListener(value => SoundChanged?.Invoke(value));
            foreach (var toggle in hapticsToggles) if (toggle != null) toggle.onValueChanged.AddListener(value => HapticsChanged?.Invoke(value));
            levelButtons = new Button[ids.Length]; levelLabels = new TMP_Text[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                int index = i;
                // Bạn thiết kế một prefab nút; chỉ danh sách theo dữ liệu được nhân bản lúc chạy.
                var button = Instantiate(levelButtonPrefab, levelButtonContent); button.name = "Level " + ids[i];
                levelButtons[i] = button; levelLabels[i] = button.GetComponentInChildren<TMP_Text>(true);
                if (levelLabels[i] == null) throw new InvalidOperationException("Level Button Prefab phải có TextMeshPro con.");
                button.onClick.AddListener(() => PickLevel(index));
            }
            // 016: main menu nằm trên màn Chọn màn (cùng trạng thái LevelSelect của Navigator), nên không đổi luồng điều hướng tầng Game.
            // Bấm giữa lúc nút đang đổi số thì chốt số mới ngay, để chữ trên nút khớp màn sẽ vào.
            if (menuPlayButton != null) { menuPlayButton.onClick.AddListener(() => { if (playPop != null) { playPop.Complete(); } ButtonClicked?.Invoke(); Navigate?.Invoke(NavigationAction.SelectLevel, homeIndex); }); }
            if (menuLevelsButton != null) { menuLevelsButton.onClick.AddListener(() => { ButtonClicked?.Invoke(); SetMainMenu(false); }); }
            if (menuHomeButton != null) { menuHomeButton.onClick.AddListener(() => { ButtonClicked?.Invoke(); SetMainMenu(true); }); }
            if (pager != null) { pager.PageChanged += page => { if (page == MenuPager.Settings) { ResetReplayLabel(); } FollowPage(page); }; }
            if (menuSettingsButton != null) { menuSettingsButton.onClick.AddListener(() => { ButtonClicked?.Invoke(); SetMenuSettings(true); }); }
            foreach (var button in homeButtons) { if (button != null) { button.onClick.AddListener(() => { ButtonClicked?.Invoke(); SetMainMenu(true); }); } }
            foreach (var button in menuSettingsCloseButtons) { if (button != null) { button.onClick.AddListener(() => { ButtonClicked?.Invoke(); SetMenuSettings(false); }); } }
            if (replayTutorialButton != null) { replayTutorialText = replayTutorialLabel != null ? replayTutorialLabel.text : null; replayTutorialButton.onClick.AddListener(() => { ButtonClicked?.Invoke(); ReplayTutorial?.Invoke(); }); }
            RefreshLevels(progress, unlockAll); RefreshSettings(progress); SetFade(0); ShowScreen(ScreenState.LevelSelect); ShowStuck(false); RefreshSafeArea();
            SetMainMenu(mainMenu != null);
        }
        public bool MainMenuOpen => mainMenu != null && mainMenu.alpha > .5f && (pager == null || pager.Current != MenuPager.Levels);
        // Mở/đóng main menu; luôn đóng hộp Cài đặt của menu. Menu ba trang: mở = trang chủ, đóng = trang Chọn màn.
        public void SetMainMenu(bool open)
        {
            if (pager != null)
            {
                pager.Go(open ? MenuPager.Home : MenuPager.Levels, mainMenu.alpha < .5f);
                return;
            }

            if (mainMenu != null) { Group(mainMenu, open); }
            SetMenuSettings(false);
        }
        // Báo cho người chơi biết bài tập sẽ hiện lại; mở Cài đặt lần sau chữ trở về như cũ.
        public void ShowTutorialReset(string confirmation)
        {
            if (replayTutorialLabel != null) { replayTutorialLabel.text = confirmation; }
        }
        private void SetMenuSettings(bool open)
        {
            if (pager != null)
            {
                pager.Go(open ? MenuPager.Settings : MenuPager.Home);
                return;
            }

            if (open) { ResetReplayLabel(); }
            if (menuSettings != null) { Group(menuSettings, open && MainMenuOpen); }
        }
        private void ResetReplayLabel()
        {
            if (replayTutorialLabel != null && replayTutorialText != null) { replayTutorialLabel.text = replayTutorialText; }
        }
        // Ô màn đang chơi tới đổi sang sprite nổi bật; các ô khác giữ sprite gốc của prefab.
        private void HighlightLevel(Button button, bool current)
        {
            if (levelCurrentSprite == null || button == null) { return; }
            var image = button.targetGraphic as Image;
            if (image == null) { return; }
            if (levelNormalSprite == null && image.sprite != levelCurrentSprite) { levelNormalSprite = image.sprite; }
            image.sprite = current ? levelCurrentSprite : levelNormalSprite;
        }
        private void Send(NavigationAction action) { ButtonClicked?.Invoke(); Navigate?.Invoke(action, -1); }
        // 029: có nút màn ở trang chủ thì chọn một màn là đưa màn đó lên nút rồi về trang chủ, bấm nút mới vào chơi.
        private void PickLevel(int index)
        {
            ButtonClicked?.Invoke();
            if (mainMenu == null || menuPlayButton == null || difficultyView == null)
            {
                Navigate?.Invoke(NavigationAction.SelectLevel, index);
                return;
            }

            if (shownProgress == null || !shownProgress.IsUnlocked(ids, index, shownUnlockAll)) { return; }
            chosenIndex = index;
            RefreshLevels(shownProgress, shownUnlockAll);
            SetMainMenu(true);
        }
        public void RefreshLevels(ProgressStore progress, bool unlockAll)
        {
            shownProgress = progress;
            shownUnlockAll = unlockAll;
            // Màn "chơi tiếp" = màn mở khóa đầu tiên chưa có sao; hết thì màn mở khóa cuối cùng.
            nextLevelIndex = -1;
            int lastUnlocked = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                bool unlocked = progress.IsUnlocked(ids, i, unlockAll);
                if (unlocked) { lastUnlocked = i; }
                if (unlocked && nextLevelIndex < 0 && progress.Stars(ids[i]) == 0) { nextLevelIndex = i; }
            }
            if (nextLevelIndex < 0) { nextLevelIndex = lastUnlocked; }
            bool chosen = chosenIndex >= 0 && chosenIndex < ids.Length && progress.IsUnlocked(ids, chosenIndex, unlockAll);
            homeIndex = chosen ? chosenIndex : nextLevelIndex;
            if (reward != null) { reward.SetTotal(progress.Coins); }
            // 029: số hiển thị là vị trí trong danh sách (1–25), không phải id của file màn.
            // Có DifficultyView thì chính nó ghi số màn, độ khó và đổi hình nút.
            // 030: đang diễn cú đổi số thì để nút giữ số cũ, tới lúc lóe mới đổi; chọn màn khác thì cắt ngang.
            if (playPop != null && playPop.IsPlaying && homeIndex != popTarget) { playPop.Complete(); }
            if (difficultyView != null && ids.Length > 0) { if (playPop == null || !playPop.IsPlaying) { difficultyView.ShowHome(homeIndex + 1, DifficultyAt(homeIndex)); } }
            else if (menuPlayLabel != null && ids.Length > 0) { menuPlayLabel.text = "MÀN " + (homeIndex + 1); }
            for (int i = 0; i < ids.Length; i++)
            {
                HighlightLevel(levelButtons[i], i == homeIndex);
                PaintDifficulty(levelButtons[i], i, i == homeIndex);
                levelButtons[i].interactable = progress.IsUnlocked(ids, i, unlockAll);
                levelLabels[i].text = "Màn " + (i + 1) + "\n" + (theme != null ? theme.Stars(progress.Stars(ids[i])) : progress.Stars(ids[i]) + "/3 sao");
            }
        }
        public LevelDifficulty DifficultyAt(int index) =>
            difficulties != null && index >= 0 && index < difficulties.Length ? difficulties[index] : LevelDifficulty.Normal;
        // Ô Khó/Siêu khó đổi hình; màn đang chơi tới vẫn giữ hình nổi bật.
        private void PaintDifficulty(Button button, int index, bool current)
        {
            if (difficultyView == null || current) { return; }
            var image = button.targetGraphic as Image;
            var sprite = difficultyView.Cell(DifficultyAt(index));
            if (image != null && sprite != null) { image.sprite = sprite; }
        }
        public void RefreshSettings(ProgressStore progress)
        {
            foreach (var toggle in soundToggles) if (toggle != null) toggle.SetIsOnWithoutNotify(progress.SoundEnabled);
            foreach (var toggle in hapticsToggles) if (toggle != null) toggle.SetIsOnWithoutNotify(progress.HapticsEnabled);
        }
        public void ShowScreen(ScreenState state)
        {
            // Thắng rồi thì trang chủ trở lại theo tiến trình.
            if (state == ScreenState.Won) { chosenIndex = -1; }
            Group(levelSelect, state == ScreenState.LevelSelect);
            if (pager != null)
            {
                // Ba trang cùng sống trong trạng thái Chọn màn; rời đi thì lần sau về đứng ở trang Chọn màn.
                bool menu = state == ScreenState.LevelSelect;
                if (mainMenu != null) { Group(mainMenu, menu); }
                if (menuSettings != null) { Group(menuSettings, menu); }
                if (!menu) { pager.Go(MenuPager.Levels, true); }
            }
            else if (state != ScreenState.LevelSelect) { SetMainMenu(false); }
            Group(playing, state != ScreenState.LevelSelect); // HUD vẫn thấy sau lớp tối của dialog.
            Group(paused, state == ScreenState.Paused); Group(won, state == ScreenState.Won); Group(lost, state == ScreenState.Lost && failedDialog == null);
            // 026: hết giờ dùng chung hộp Thất bại, chỉ khác dòng chữ.
            bool timeUp = state == ScreenState.Lost && failedDialog != null;
            if (failedMessage != null && (timeUp || state == ScreenState.Failed))
            {
                // Câu dài hơn thu nhỏ để vẫn nằm một dòng trong ô.
                failedMessage.text = timeUp ? "Hết giờ!" : OutOfUndos ? "<size=68%>Hết lượt hoàn tác!</size>" : "Thất bại!";
            }
            if (stuckDialog != null) { Group(stuckDialog, state == ScreenState.Stuck); }
            if (failedDialog != null) { Group(failedDialog, state == ScreenState.Failed || timeUp); }
            if (confirmDialog != null)
            {
                Group(confirmDialog, state == ScreenState.ConfirmLeave);
                if (state == ScreenState.ConfirmLeave && confirmAcceptLabel != null) { confirmAcceptLabel.text = LeaveText(LeaveAction); }
            }
            playing.interactable = playing.blocksRaycasts = state == ScreenState.Playing;
            // Đóng hộp Thất bại bằng X (hoặc nút Back): về main menu.
            if (state == ScreenState.LevelSelect && (shownScreen == ScreenState.Failed || shownScreen == ScreenState.Lost && failedDialog != null))
            {
                SetMainMenu(mainMenu != null);
            }

            if (reward != null)
            {
                if (state == ScreenState.Won && shownScreen != ScreenState.Won) { reward.PlayReveal(); }
                // Rời bảng Thắng về danh sách (Tiếp tục, X hoặc nút Back): về thẳng main menu và cho xu bay vào ô tiền.
                if (state == ScreenState.LevelSelect && shownScreen == ScreenState.Won)
                {
                    SetMainMenu(mainMenu != null);
                    reward.Fly(PopHomeButton() ? playPop.LeadSeconds + coinDelayAfterPop : 0, true);
                }
            }

            if (state != shownScreen) { Pop(DialogFor(state)); }
            if (shownScreen == ScreenState.LevelSelect && state != shownScreen) { faceIndex = homeIndex; }
            shownScreen = state;
        }
        private CanvasGroup DialogFor(ScreenState state)
        {
            switch (state)
            {
                case ScreenState.Paused: return paused;
                case ScreenState.Won: return won;
                case ScreenState.Stuck: return stuckDialog;
                case ScreenState.Failed: return failedDialog;
                case ScreenState.Lost: return failedDialog != null ? failedDialog : lost;
                case ScreenState.ConfirmLeave: return confirmDialog;
                default: return null;
            }
        }
        // 030: thẻ của hộp vừa mở phóng nảy; lớp tối đứng yên.
        private void Pop(CanvasGroup dialog)
        {
            if (dialog == null || theme == null || theme.DialogPopSeconds <= 0 || !Application.isPlaying) { return; }
            foreach (Transform child in dialog.transform)
            {
                if (!child.name.EndsWith("Card", StringComparison.Ordinal)) { continue; }
                var pop = child.GetComponent<DialogPop>();
                if (pop == null) { pop = child.gameObject.AddComponent<DialogPop>(); }
                pop.Play(theme.DialogPopSeconds, theme.DialogPopFrom, theme.DialogPopOver);
                return;
            }
        }
        // Về main menu từ một hộp thoại trong màn (lệnh ShowHome của Navigator).
        public void ShowHome() { SetMainMenu(mainMenu != null); }
        public static string LeaveText(NavigationAction action)
        {
            if (action == NavigationAction.Restart) { return "Chơi lại"; }
            return action == NavigationAction.Home ? "Về trang chủ" : "Chọn màn";
        }
        private static void Group(CanvasGroup group, bool visible)
        { group.alpha = visible ? 1 : 0; group.interactable = visible; group.blocksRaycasts = visible; }
        public bool HasStuckEdge => stuckEdge != null;
        public float StuckPeriod => theme != null ? theme.StuckPulseSeconds : .9f;
        public void ShowStuck(bool visible)
        {
            bool edge = stuckEdge != null;
            if (stuckBanner != null) { stuckBanner.alpha = visible && !edge ? 1 : 0; stuckBanner.interactable = false; stuckBanner.blocksRaycasts = false; }
            if (!edge) { return; }
            if (visible && !stuckPulsing) { stuckAge = 0; }
            stuckPulsing = visible;
            stuckEdge.interactable = false; stuckEdge.blocksRaycasts = false;
            stuckEdge.alpha = visible ? PulseAlpha() : 0;
        }
        // Nhấp nháy mềm theo hình cos, bắt đầu ở mức đậm nhất; dùng thời gian không scale.
        public void TickStuck(float deltaTime)
        {
            if (!stuckPulsing || stuckEdge == null) { return; }
            stuckAge = Mathf.Repeat(stuckAge + deltaTime, StuckPeriod);
            stuckEdge.alpha = PulseAlpha();
        }
        private float PulseAlpha()
        {
            float low = theme != null ? theme.StuckAlphaMin : .2f, high = theme != null ? theme.StuckAlphaMax : 1;
            return Mathf.Lerp(low, high, .5f + .5f * Mathf.Cos(stuckAge / StuckPeriod * 2 * Mathf.PI));
        }
        public void SetFade(float alpha)
        { if (fadeOverlay == null) return; var color = fadeOverlay.color; color.a = alpha; fadeOverlay.color = color; fadeOverlay.raycastTarget = alpha > 0; }
        // levelIndex đếm từ 0 theo level_order; rewardCoins = xu thưởng của màn này.
        public void RefreshHud(LevelTimer timer, int moves, bool canUndo, bool canPlay, int totalLevels, int levelIndex, GameConfig config,
            int undoLeft = UndoAllowance.Unlimited, int rewardCoins = 0)
        {
            int number = levelIndex + 1;
            if (wonSkin != null) { wonSkin.Apply(DifficultyAt(levelIndex)); }
            bool skinned = theme != null && theme.HasHudSkin;
            levelTitle.text = "Màn " + number;
            movesText.text = moves + " nước";
            clockText.text = timer.IsTimed ? (skinned ? FormatClock(timer.Remaining) : Mathf.CeilToInt(timer.Remaining) + " s") : skinned ? "∞" : "Không tính giờ";
            float ratio = timer.IsTimed ? timer.Remaining / timer.TimeLimit : 1;
            if (skinned)
            {
                // Không còn thanh chạy: giờ hiển thị dạng mm:ss trong một pill, sắp hết giờ thì đổi sang sprite pill đỏ.
                // clockFill giờ là Image nền của pill (giữ nguyên tham chiếu Inspector).
                bool low = timer.IsTimed && ratio < config.LowTimeRatio;
                var pill = low ? theme.ClockLow : theme.ClockNormal;
                if (pill != null) { clockFill.sprite = pill; }
                clockFill.color = Color.white;
                // Pill thường nền sáng, pill sắp hết giờ nền đỏ nên màu chữ đổi theo.
                clockText.color = low ? theme.ClockTextLow : theme.ClockTextNormal;
            }
            else
            {
                clockFill.fillAmount = ratio;
                clockFill.color = ratio < config.LowTimeRatio ? lowClock : normalClock;
            }
            // 027: huy hiệu Hoàn tác ghi số lượt còn lại. Hết lượt: huy hiệu vẫn đỏ để đọc rõ số 0, nút tối đi vì bị khóa.
            if (skinned && undoBadge != null) { undoBadge.text = undoLeft < 0 ? "∞" : undoLeft.ToString(); }
            undoButton.interactable = canUndo;
            // Giữ HUD hiện nhưng khóa các nút khi chờ hoạt hình/chúc mừng kết thúc màn.
            playing.interactable = canPlay;
            undoLabel.text = skinned ? "Hoàn tác" : (theme != null ? "<sprite name=undo> " : "") + "Hoàn tác (-" + config.UndoPenalty + "s)";
            // Có skin: tiêu đề "Thắng!" nằm ở dải ribbon của thẻ nên chữ thân chỉ gồm sao và thời gian còn lại.
            // Màn không tính giờ thì không ghi giờ còn lại.
            string left = timer.IsTimed ? " · còn " + Mathf.CeilToInt(timer.Remaining) + " s" : "";
            wonText.text = skinned ? theme.Stars(timer.StarsOnWin()) + "\nMàn " + number + left
                : "Thắng!\n" + (theme != null ? theme.Stars(timer.StarsOnWin()) : timer.StarsOnWin() + "/3 sao") + left;
            lostText.text = "Hết giờ";
            if (stuckUndoLabel != null)
            {
                stuckUndoLabel.text = StuckUndoText(timer.IsTimed, Mathf.RoundToInt(config.StuckUndoTimeFraction * 100), undoLeft);
            }

            if (failedTitle != null) { failedTitle.text = "Màn " + number; }
            bool last = levelIndex + 1 >= totalLevels;
            if (reward != null)
            {
                // Bảng nhận thưởng: dải tiêu đề ghi màn, thân chỉ còn sao, phần thưởng và một nút.
                wonText.text = theme != null ? theme.Stars(timer.StarsOnWin()) : timer.StarsOnWin() + "/3 sao";
                reward.SetWin(number, rewardCoins);
                nextLabel.text = "Tiếp tục";
                return;
            }

            nextLabel.text = last ? "Chọn màn" : "Màn kế";
            ShowWonLevelSelect(!last);
        }
        // Chữ nút Hoàn tác trong hộp Kẹt xe: số lượt còn lại và phần giờ sẽ mất, cái nào không có thì bỏ.
        public static string StuckUndoText(bool timed, int percent, int undoLeft)
        {
            string count = undoLeft < 0 ? "" : "còn " + undoLeft;
            string cost = timed && percent > 0 ? "-" + percent + "% giờ" : "";
            string detail = count.Length > 0 && cost.Length > 0 ? count + ", " + cost : count + cost;
            return detail.Length > 0 ? "Hoàn tác (" + detail + ")" : "Hoàn tác";
        }
        // Màn cuối: nút "Màn kế" đã thành "Chọn màn" nên ẩn nút Chọn màn riêng của bảng Thắng.
        private void ShowWonLevelSelect(bool visible)
        {
            if (won == null) { return; }
            foreach (var button in levelSelectButtons)
            {
                if (button != null && button.transform.IsChildOf(won.transform)) { button.gameObject.SetActive(visible); }
            }
        }
        private static string FormatClock(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
        // 029: ô xu ở menu cập nhật ngay sau khi mua booster.
        public void RefreshCoins(int coins) { if (reward != null) { reward.SetTotal(coins); } }
        public void ShowMessage(string message)
        {
            if (theme == null || !theme.HasHudSkin || messageBubble == null) { return; }
            messageText.text = message;
            messageAge = 0;
            messageBubble.alpha = string.IsNullOrEmpty(message) ? 0 : 1;
            messageBubble.interactable = false;
            messageBubble.blocksRaycasts = false;
        }
        private void Update()
        {
            TickMessage(Time.unscaledDeltaTime);
            TickStuck(Time.unscaledDeltaTime);
        }
        private void TickMessage(float deltaTime)
        {
            if (theme == null || messageBubble == null || messageBubble.alpha <= 0) { return; }
            messageAge += deltaTime;
            messageBubble.alpha = 1 - Mathf.Clamp01((messageAge - theme.MessageHoldSeconds) / theme.MessageFadeSeconds);
        }
        private void OnDisable()
        {
            if (messageBubble != null) { messageBubble.alpha = 0; }
        }
        // Khung nhìn (tỉ lệ 0–1) dành cho bãi: trong safe area, chừa đỉnh cho đồng hồ và đáy cho nút.
        public static Rect BoardViewport(float bottomInset)
        {
            const float topEdge = .86f;
            var area = Screen.safeArea;
            return new Rect(area.x / Screen.width, (area.y + area.height * bottomInset) / Screen.height,
                area.width / Screen.width, area.height * (topEdge - bottomInset) / Screen.height);
        }
        public bool RefreshSafeArea()
        {
            if (lastSafe == Screen.safeArea && lastWidth == Screen.width && lastHeight == Screen.height) return false;
            lastSafe = Screen.safeArea; lastWidth = Screen.width; lastHeight = Screen.height;
            safeAreaRoot.anchorMin = new Vector2(lastSafe.xMin / Screen.width, lastSafe.yMin / Screen.height);
            safeAreaRoot.anchorMax = new Vector2(lastSafe.xMax / Screen.width, lastSafe.yMax / Screen.height); safeAreaRoot.offsetMin = safeAreaRoot.offsetMax = Vector2.zero; return true;
        }
    }
}
