using UnityEngine;

public class HerdRole : CompanionRole
{
    readonly ButterflyQuest quest;

    float lastPlayerMove;

    public HerdRole(ButterflyQuest quest) => this.quest = quest;

    public override void Begin(Companion companion)
    {
        base.Begin(companion);
        lastPlayerMove = float.NegativeInfinity;
    }

    bool PlayerIsHerding()
    {
        if (Player.Velocity.magnitude > 0.5f) lastPlayerMove = Time.time;
        return Time.time - lastPlayerMove < quest.waitForPlayer;
    }

    public override Status DoDuty()
    {
        if (!PlayerIsHerding() || !Center(out Vector3 center)) return Me.Follow();
        Vector3 fromCage = SteeringBehaviors.Flat(center - quest.CageCenter).normalized;
        float side = Vector3.Cross(fromCage, SteeringBehaviors.Flat(Player.transform.position - center)).y > 0f ? -1f : 1f;
        Vector3 direction = Quaternion.Euler(0f, side * quest.herdAngle, 0f) * fromCage;
        Me.WalkTo(quest.ClampToHall(center + direction * quest.herdDistance));
        return Status.Running;
    }

    public override Status Intervene()
    {
        if (!PlayerIsHerding() || !Center(out Vector3 center)) return Status.Failure;
        Butterfly stray = null;
        float farthest = 0f;
        foreach (Butterfly b in quest.flock.Butterflies)
        {
            if (b.Caged) continue;
            float distance = SteeringBehaviors.Flat(b.transform.position - center).magnitude;
            if (distance <= farthest) continue;
            farthest = distance;
            stray = b;
        }
        if (stray == null) return Status.Failure;

        Vector3 outward = SteeringBehaviors.Flat(stray.transform.position - center).normalized;
        Me.SayOnce("Kopanları ben topluyorum!");
        Me.WalkTo(quest.ClampToHall(stray.transform.position + outward * quest.herdDistance * 0.6f));
        return Status.Running;
    }

    bool Center(out Vector3 center)
    {
        center = Vector3.zero;
        int n = 0;
        foreach (Butterfly b in quest.flock.Butterflies)
        {
            if (b.Caged) continue;
            center += b.transform.position;
            n++;
        }
        if (n == 0) return false;
        center /= n;
        return true;
    }

    public override float Struggle => quest.Alarm;
    public override string Hint => "Yavaş yaklaş, kelebekleri kafese doğru sür. Lazere değmesinler.";
}
