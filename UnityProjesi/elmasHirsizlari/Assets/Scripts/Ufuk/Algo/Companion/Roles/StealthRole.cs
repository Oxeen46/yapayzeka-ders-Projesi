using UnityEngine;

public class StealthRole : CompanionRole
{
    readonly StealthQuest quest;

    public StealthRole(StealthQuest quest) => this.quest = quest;

    public override Status DoDuty() => Me.Follow();

    public override Status Intervene()
    {
        Guard guard = quest.NearestGuard(Player.transform.position);
        Me.marker.Show(HidingSpot(guard.transform.position), "Saklan!");
        Me.SayOnce("Bekçi yaklaşıyor, oraya saklan!");
        return Me.Follow();
    }

    Vector3 HidingSpot(Vector3 hunter)
    {
        Vector3 best = Player.transform.position;
        float bestDistance = float.PositiveInfinity;
        foreach (Collider obstacle in quest.hidingObstacles)
        {
            Vector3 point = SteeringBehaviors.HidingPoint(obstacle, hunter, 0.8f);
            float distance = SteeringBehaviors.Flat(point - Player.transform.position).magnitude;
            if (distance >= bestDistance) continue;
            bestDistance = distance;
            best = point;
        }
        return best;
    }

    public override float ThreatDistance =>
        SteeringBehaviors.Flat(quest.NearestGuard(Player.transform.position).transform.position - Player.transform.position).magnitude;

    public override float Struggle
    {
        get
        {
            float worst = 0f;
            foreach (Guard g in quest.guards)
            {
                if (g.FSM.IsIn(g.Chase)) worst = 1f;
                else if (!g.FSM.IsIn(g.Patrol)) worst = Mathf.Max(worst, 0.55f);
            }
            return worst;
        }
    }

    public override string Hint => "Koşma, sesini duyarlar. Heykellerin arkasında kal.";
}
