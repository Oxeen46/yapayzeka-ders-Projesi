using UnityEngine;

public class ButterflyQuest : Quest
{
    [Header("Kelebek salonu")]
    public Flock flock;
    [Range(0f, 1f)] public float neededRatio = 0.8f;

    [Header("Alarm")]
    [Tooltip("Lazer alanlarının duvardan genişliği (m)")]
    public float laserWidth = 1f;
    [Tooltip("Lazerdeki her kelebek için saniyede dolan miktar")]
    public float fillPerButterfly = 0.07f;
    public float drainPerSecond = 0.12f;
    [Tooltip("Siren süresi (sn)")]
    public float sirenTime = 2.5f;

    [Header("Ortak (ikinci çoban)")]
    [Tooltip("Oyuncu bu kadar süre durursa ortak da bekler (sn)")]
    public float waitForPlayer = 2f;
    public float herdDistance = 3.2f;
    public float herdAngle = 40f;

    public float Alarm { get; private set; }
    public bool SirenOn => Time.time < sirenUntil;
    public Vector3 CageCenter => flock.CageBounds.center;

    float sirenUntil;

    int Needed => Mathf.CeilToInt(flock.count * neededRatio);
    public override string Goal => "Kelebekleri kafese sür. Duvarlardaki lazere değmesinler.";
    public override string ProgressText => $"Kafeste {flock.CagedCount} / {Needed}   Alarm";
    public override float ProgressBar => Alarm;

    void Awake() => Role = new HerdRole(this);

    public override void Restart()
    {
        flock.gameObject.SetActive(true);
        flock.ResetToStart();
        Alarm = 0f;
        sirenUntil = 0f;
    }

    public override void BeginFromPrevious()
    {
        Restart();
        QuestManager.Instance.ShowMessage("Rakip kaçarken kelebek kafesini kırdı!");
        SoundManager.Play(Sound.Glass, CageCenter);
    }

    public override void Tick()
    {
        int inLaser = CountInLaser();
        Alarm += (inLaser > 0 ? inLaser * fillPerButterfly : -drainPerSecond) * Time.deltaTime;
        Alarm = Mathf.Clamp01(Alarm);

        if (Alarm >= 1f) SoundSiren();
        if (flock.CagedCount >= Needed) Complete();
    }

    public Vector3 ClampToHall(Vector3 point) => Areas.Clamp(flock.HallBounds, point, 1f);

    int CountInLaser()
    {
        Bounds hall = flock.HallBounds;
        int n = 0;
        foreach (Butterfly b in flock.Butterflies)
        {
            Vector3 p = b.transform.position;
            float toWall = Mathf.Min(p.x - hall.min.x, hall.max.x - p.x, p.z - hall.min.z, hall.max.z - p.z);
            if (toWall < laserWidth) n++;
        }
        return n;
    }

    void SoundSiren()
    {
        Alarm = 0f;
        sirenUntil = Time.time + sirenTime;
        flock.ScatterAll(sirenTime);
        SoundManager.Play(Sound.Siren, CageCenter);
        QuestManager.Instance.ShowMessage("Alarm çaldı, kelebekler dağıldı!", 2.5f);
    }
}
