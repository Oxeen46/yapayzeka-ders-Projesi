using UnityEngine;

public class WarehouseRole : CompanionRole
{
    readonly WarehouseQuest quest;
    float lostTime, announceAt;
    string lastRoute;

    public WarehouseRole(WarehouseQuest quest) => this.quest = quest;

    public override void Begin(Companion companion)
    {
        base.Begin(companion);
        lostTime = 0f;
        lastRoute = null;
        announceAt = Time.time + 0.5f;
    }

    public override Status DoDuty()
    {
        float gap = Me.DistanceTo(Player.transform.position);
        lostTime = gap > quest.lostDistance ? lostTime + Time.fixedDeltaTime : Mathf.Max(0f, lostTime - 3f * Time.fixedDeltaTime);

        Me.Path.Recalculate(quest.exitPoint.position);
        AnnounceRoute();

        bool playerIsAhead = Vector3.Distance(Player.transform.position, quest.exitPoint.position)
                           < Vector3.Distance(Me.transform.position, quest.exitPoint.position);
        if (gap > quest.leadDistance && !playerIsAhead)
        {
            Me.Vehicle.Force = SteeringBehaviors.Stop(Me.Vehicle);
            Me.FacePlayer();
        }
        else
        {
            Me.WalkTo(quest.exitPoint.position);
        }
        return Status.Running;
    }

    void AnnounceRoute()
    {
        string route = quest.RouteName(Me.Path.Corners);
        if (route == null || route == lastRoute || Time.time < announceAt) return;
        Me.Say(lastRoute == null ? $"{route} yolundan gidelim, en kolayı o." : $"Yol değişti, {route} yolundan gidiyoruz.");
        lastRoute = route;
    }

    public override Status Intervene()
    {
        Me.SayOnce("Yanlış yöne gidiyorsun, beni izle!");
        Me.WalkTo(Player.transform.position);
        if (Me.DistanceTo(Player.transform.position) < 2.5f) lostTime = 0f;
        return Status.Running;
    }

    public override float Struggle => lostTime / quest.lostTime;
    public override string Hint => "Buradan, arkamdan gel.";
    public override string DebugLine => quest.RouteCosts;
}
