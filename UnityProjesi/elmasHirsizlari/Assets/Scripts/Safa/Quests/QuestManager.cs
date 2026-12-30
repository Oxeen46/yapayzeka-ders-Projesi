using UnityEngine;

[DefaultExecutionOrder(-100)]
public class QuestManager : MonoBehaviour
{
    public enum GameState { Menu, Playing, Failed, Paused, Finished }

    public static QuestManager Instance { get; private set; }

    [Header("Sahne")]
    public PlayerController player;
    public PlayerHealth playerHealth;
    public Companion companion;
    public FollowCamera followCamera;
    public Quest[] quests;
    public Transform menuCameraPoint;

    [Header("Ayarlar")]
    [Tooltip("Kapatılırsa ortak sahneye çıkmaz (rapordaki yardımcılı/yardımcısız karşılaştırma)")]
    public bool companionEnabled = true;
    [Tooltip("Başarısız olunca yeniden başlamadan önceki bekleme (sn)")]
    public float retryDelay = 2.2f;

    public GameState State { get; private set; } = GameState.Menu;
    public int QuestIndex { get; private set; }
    public Quest Current => quests[QuestIndex];
    public string FailReason { get; private set; }

    public float[] QuestTimes { get; private set; }
    public int CaughtCount { get; private set; }
    public int FailCount { get; private set; }
    public float TotalTime
    {
        get
        {
            float sum = 0f;
            foreach (float t in QuestTimes) sum += t;
            return sum;
        }
    }

    public string Message { get; private set; }
    public float MessageUntil { get; private set; }

    float retryAt;

    void Awake()
    {
        Instance = this;
        QuestTimes = new float[quests.Length];
        Time.timeScale = 1f;
    }

    void Start()
    {
        companion.gameObject.SetActive(companionEnabled);
        foreach (Quest quest in quests) quest.Finish();
        player.CanMove = false;
        followCamera.enabled = false;
        followCamera.transform.SetPositionAndRotation(menuCameraPoint.position, menuCameraPoint.rotation);
    }

    void Update()
    {
        if (State == GameState.Playing)
        {
            QuestTimes[QuestIndex] += Time.deltaTime;
            Current.Tick();
        }
        else if (State == GameState.Failed && Time.time >= retryAt)
        {
            RestartQuest();
        }
    }

    public void StartGame(int index)
    {
        System.Array.Clear(QuestTimes, 0, QuestTimes.Length);
        CaughtCount = 0;
        FailCount = 0;
        playerHealth.Refill();
        QuestIndex = index;
        for (int i = 0; i < quests.Length; i++)
        {
            quests[i].Finish();
            if (quests[i].exitDoor != null) quests[i].exitDoor.SetOpen(i < index, true);
        }
        followCamera.enabled = true;
        RestartQuest();
        ShowMessage(Current.title);
    }

    void RestartQuest()
    {
        State = GameState.Playing;
        if (playerHealth.Current <= 0f) playerHealth.Refill();
        player.CanMove = true;
        player.Teleport(Current.playerCheckpoint.position, Current.playerCheckpoint.rotation);
        followCamera.Snap();
        Current.Restart();
        companion.gameObject.SetActive(companionEnabled);
        if (companionEnabled)
            companion.StartRole(Current.Role, Current.companionCheckpoint.position, Current.companionCheckpoint.rotation);
    }

    public void CompleteQuest()
    {
        if (State != GameState.Playing) return;
        Current.Finish();
        if (Current.exitDoor != null) Current.exitDoor.SetOpen(true);

        if (QuestIndex == quests.Length - 1)
        {
            State = GameState.Finished;
            player.CanMove = false;
            SoundManager.Play(Sound.Win, player.transform.position);
            return;
        }

        QuestIndex++;
        SoundManager.Play(Sound.QuestDone, player.transform.position);
        ShowMessage(Current.title);
        Current.BeginFromPrevious();
        if (companionEnabled) companion.ContinueWithRole(Current.Role);
    }

    public void PlayerCaught()
    {
        if (State != GameState.Playing) return;
        CaughtCount++;
        playerHealth.TakeDamage(playerHealth.caughtDamage);
        FailQuest("Yakalandın!");
    }

    public void FailQuest(string reason)
    {
        if (State != GameState.Playing) return;
        FailCount++;
        FailReason = reason;
        State = GameState.Failed;
        player.CanMove = false;
        retryAt = Time.time + retryDelay;
        SoundManager.Play(Sound.Catch, player.transform.position);
    }

    public void ShowMessage(string text, float seconds = 4f)
    {
        Message = text;
        MessageUntil = Time.time + seconds;
    }

    public void TogglePause()
    {
        if (State == GameState.Playing)
        {
            State = GameState.Paused;
            Time.timeScale = 0f;
            player.CanMove = false;
        }
        else if (State == GameState.Paused)
        {
            State = GameState.Playing;
            Time.timeScale = 1f;
            player.CanMove = true;
        }
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
