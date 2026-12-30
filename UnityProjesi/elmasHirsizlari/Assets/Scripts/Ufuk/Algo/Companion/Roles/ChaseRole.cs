using UnityEngine;

public class ChaseRole : CompanionRole
{
    readonly ChaseQuest quest;

    public ChaseRole(ChaseQuest quest) => this.quest = quest;

    public override bool HasDuty => !quest.thief.Caught;

    public override Status DoDuty()
    {
        Vector3 thief = quest.thief.transform.position;
        Vector3 away = SteeringBehaviors.Flat(thief - Player.transform.position).normalized;
        Me.WalkTo(quest.ClampToHall(thief + away * quest.blockDistance));
        return Status.Running;
    }

    public override Status Intervene()
    {
        if (quest.thief.Caught) return Status.Failure;
        if (quest.thief.HiddenTime > 0f)
        {
            Me.marker.Show(quest.thief.transform.position, "Burada!");
            Me.SayOnce("Panonun arkasına saklandı!");
        }
        return DoDuty();
    }

    public override float Struggle => quest.thief.HiddenTime / quest.revealAfter;
    public override string Hint => quest.thief.Caught ? "Elması al, gidelim." : "Koş! Ben öbür taraftan sıkıştırıyorum.";
}
