using UnityEngine;

public class ChaseQuest : Quest
{
    [Header("Ana hol")]
    public RunawayThief thief;
    [Tooltip("Yakalanınca yere düşen elmas")]
    public DiamondPickup droppedDiamond;
    public GameObject pedestalDiamond;
    [Tooltip("Rakibin elması kaptığı yer")]
    public Transform grabPoint;
    public BoxCollider hallArea;

    [Header("Ortak")]
    [Tooltip("Ortak, kaçağın bu kadar ötesine geçer (m)")]
    public float blockDistance = 4f;
    [Tooltip("Kaçak bu kadar saklanırsa ortak yerini gösterir (sn)")]
    public float revealAfter = 2.5f;

    bool dropped;

    public override string Goal => dropped ? "Elması yerden al." : "Rakip hırsızı yakala!";

    void Awake() => Role = new ChaseRole(this);

    public override void Restart()
    {
        Prepare();
        thief.gameObject.SetActive(true);
        thief.ResetToStart();
    }

    public override void BeginFromPrevious()
    {
        Prepare();
        thief.StartDash(grabPoint.position);
        SoundManager.Play(Sound.Pickup, grabPoint.position);
        QuestManager.Instance.ShowMessage("Rakip hırsız elması kaptı! Peşinden!");
    }

    void Prepare()
    {
        dropped = false;
        pedestalDiamond.SetActive(false);
        droppedDiamond.gameObject.SetActive(false);
    }

    public override void Tick()
    {
        if (!dropped && thief.Caught)
        {
            dropped = true;
            droppedDiamond.Drop(thief.transform.position);
            thief.gameObject.SetActive(false);
            Effects.Smoke(thief.transform.position);
            SoundManager.Play(Sound.Catch, thief.transform.position);
        }
        if (dropped && droppedDiamond.Taken) Complete();
    }

    public override void Finish()
    {
        thief.gameObject.SetActive(false);
        droppedDiamond.gameObject.SetActive(false);
    }

    public Vector3 ClampToHall(Vector3 point) => Areas.Clamp(hallArea.bounds, point, 1f);
}
