using UnityEngine;

public class StealthQuest : Quest
{
    [Header("Sergi salonları")]
    public Guard[] guards;
    public Transform diamondPoint;
    public GameObject pedestalDiamond;
    public float reachDistance = 3f;
    [Tooltip("Ortağın gösterebileceği saklanma yerleri")]
    public Collider[] hidingObstacles;

    public override string Goal => "Bekçilere yakalanmadan elmasa ulaş. Koşarsan duyarlar.";

    void Awake() => Role = new StealthRole(this);

    public override void Restart()
    {
        pedestalDiamond.SetActive(true);
        foreach (Guard g in guards)
        {
            g.gameObject.SetActive(true);
            g.ResetToStart();
        }
    }

    public override void Tick()
    {
        if (PlayerDistance(diamondPoint.position) < reachDistance) Complete();
    }

    public override void Finish()
    {
        foreach (Guard g in guards) g.OffDuty = true;
    }

    public Guard NearestGuard(Vector3 point)
    {
        Guard best = guards[0];
        foreach (Guard g in guards)
            if ((g.transform.position - point).sqrMagnitude < (best.transform.position - point).sqrMagnitude) best = g;
        return best;
    }
}
