using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameUI : MonoBehaviour
{
    public InputActionAsset controls;
    public Guard[] guards;

    VisualElement root, menu, hud, pause, end, failed, healthFill, progress, progressBar, progressFill;
    Label questTitle, goal, progressText, prompt, message, failText, stats, bubble, markerLabel;
    Label[] guardIcons;
    InputAction pauseAction;
    QuestManager.GameState? shownState;

    QuestManager Game => QuestManager.Instance;

    void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        menu = root.Q("menu");
        hud = root.Q("hud");
        pause = root.Q("pause");
        end = root.Q("end");
        failed = root.Q("failed");
        healthFill = root.Q("health-fill");
        progress = root.Q("progress");
        progressBar = root.Q("progress-bar");
        progressFill = root.Q("progress-fill");
        questTitle = root.Q<Label>("quest-title");
        goal = root.Q<Label>("goal");
        progressText = root.Q<Label>("progress-text");
        prompt = root.Q<Label>("prompt");
        message = root.Q<Label>("message");
        failText = root.Q<Label>("fail-text");
        stats = root.Q<Label>("stats");
        bubble = root.Q<Label>("bubble");
        markerLabel = root.Q<Label>("marker-label");

        OnClick("play", () => Game.StartGame(0));
        for (int i = 0; i < 5; i++)
        {
            int index = i;
            OnClick("quest-" + (i + 1), () => Game.StartGame(index));
        }
        OnClick("quit", Application.Quit);
        OnClick("resume", () => Game.TogglePause());
        OnClick("pause-menu", () => Game.ReturnToMenu());
        OnClick("end-menu", () => Game.ReturnToMenu());

        guardIcons = new Label[guards.Length];
        for (int i = 0; i < guards.Length; i++)
        {
            guardIcons[i] = new Label();
            guardIcons[i].AddToClassList("guard-icon");
            root.Q("world").Add(guardIcons[i]);
        }

        pauseAction = controls.FindAction("Player/Pause", true);
    }

    void OnClick(string button, System.Action action)
    {
        root.Q<Button>(button).clicked += () =>
        {
            SoundManager.PlayUI(Sound.Click);
            action();
        };
    }

    void LateUpdate()
    {
        if (pauseAction.WasPressedThisFrame()) Game.TogglePause();
        if (shownState != Game.State) ShowScreen(Game.State);
        if (Game.State == QuestManager.GameState.Menu) return;

        UpdateHud();
        UpdateWorldLabels();
    }

    void ShowScreen(QuestManager.GameState state)
    {
        shownState = state;
        bool playing = state == QuestManager.GameState.Playing || state == QuestManager.GameState.Failed;
        Show(menu, state == QuestManager.GameState.Menu);
        Show(hud, playing || state == QuestManager.GameState.Paused);
        Show(pause, state == QuestManager.GameState.Paused);
        Show(failed, state == QuestManager.GameState.Failed);
        Show(end, state == QuestManager.GameState.Finished);
        root.Q("world").visible = playing;
        if (state == QuestManager.GameState.Failed) failText.text = Game.FailReason;
        if (state == QuestManager.GameState.Finished) stats.text = StatsText();
        if (state == QuestManager.GameState.Menu) root.Q<Button>("play").Focus();
        if (state == QuestManager.GameState.Paused) root.Q<Button>("resume").Focus();
        if (state == QuestManager.GameState.Finished) root.Q<Button>("end-menu").Focus();
    }

    void UpdateHud()
    {
        questTitle.text = Game.Current.title;
        goal.text = Game.Current.Goal;

        float health = Game.playerHealth.Ratio;
        healthFill.style.width = Length.Percent(health * 100f);
        healthFill.EnableInClassList("health-low", health < 0.35f);

        string text = Game.Current.ProgressText;
        Show(progress, !string.IsNullOrEmpty(text));
        progressText.text = text;
        float bar = Game.Current.ProgressBar;
        Show(progressBar, bar >= 0f);
        progressFill.style.width = Length.Percent(Mathf.Clamp01(bar) * 100f);

        IInteractable nearby = Game.player.Nearby;
        Show(prompt, nearby != null);
        if (nearby != null) prompt.text = "E   " + nearby.Prompt;

        message.EnableInClassList("message-visible", Time.time < Game.MessageUntil);
        if (Time.time < Game.MessageUntil) message.text = Game.Message;
    }

    void UpdateWorldLabels()
    {
        Companion companion = Game.companion;
        bool talking = companion.isActiveAndEnabled && !string.IsNullOrEmpty(companion.Speech) && Time.time < companion.SpeechUntil;
        Show(bubble, talking);
        if (talking)
        {
            bubble.text = companion.Speech;
            PlaceAt(bubble, companion.transform.position + Vector3.up * 2.3f);
        }

        Show(markerLabel, companion.marker.Visible);
        if (companion.marker.Visible)
        {
            markerLabel.text = companion.marker.Label;
            PlaceAt(markerLabel, companion.marker.transform.position + Vector3.up * 3.9f);
        }

        for (int i = 0; i < guards.Length; i++)
        {
            Guard g = guards[i];
            bool chasing = g.FSM.IsIn(g.Chase);
            bool curious = g.FSM.IsIn(g.Suspicious) || g.FSM.IsIn(g.Search);
            Show(guardIcons[i], g.isActiveAndEnabled && !g.OffDuty && (chasing || curious));
            guardIcons[i].text = chasing ? "!" : "?";
            guardIcons[i].EnableInClassList("guard-alert", chasing);
            PlaceAt(guardIcons[i], g.transform.position + Vector3.up * 2.4f);
        }
    }

    void PlaceAt(VisualElement element, Vector3 world)
    {
        Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, world, Camera.main);
        element.style.left = p.x;
        element.style.top = p.y;
    }

    string StatsText()
    {
        string text = $"Toplam süre: {Clock(Game.TotalTime)}\n";
        for (int i = 0; i < Game.quests.Length; i++) text += $"{Game.quests[i].title}: {Clock(Game.QuestTimes[i])}\n";
        return text + $"Yakalanma: {Game.CaughtCount}    Yeniden deneme: {Game.FailCount}";
    }

    static string Clock(float seconds) => $"{(int)seconds / 60:00}:{(int)seconds % 60:00}";

    static void Show(VisualElement element, bool visible)
    {
        element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
