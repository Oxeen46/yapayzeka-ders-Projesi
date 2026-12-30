using UnityEngine;

public class LoadingRampQuest : Quest
{
    [Header("Yükleme rampası")]
    public GoapThief thief;
    [Tooltip("Ortağın kulübeyi korurken durduğu yer")]
    public Transform guardPost;
    [Tooltip("Şoförün gelme süresi (sn)")]
    public float driverTime = 80f;

    float remaining;

    public override string Goal => thief.HasDiamond ? "Elması aldı! Çıkıştan önce yakala!" : "Şoför gelene kadar minibüsteki elması koru.";
    public override string ProgressText => $"Şoför {Mathf.CeilToInt(remaining)} sn sonra burada";
    public override float ProgressBar => 1f - remaining / driverTime;

    void Awake() => Role = new LoadingRampRole(this);

    public override void Restart()
    {
        remaining = driverTime;
        thief.gameObject.SetActive(true);
        thief.ResetToStart();
    }

    public override void Tick()
    {
        remaining -= Time.deltaTime;
        if (thief.HasEscaped) Fail("Hırsız elmasla kaçtı!");
        else if (remaining <= 0f && !thief.HasDiamond) Complete();
    }

    public override void Finish() => thief.gameObject.SetActive(false);
}
