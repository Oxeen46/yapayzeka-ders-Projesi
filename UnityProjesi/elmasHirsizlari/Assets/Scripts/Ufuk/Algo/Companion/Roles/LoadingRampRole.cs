using UnityEngine;

public class LoadingRampRole : CompanionRole
{
    readonly LoadingRampQuest quest;
    bool guarding;

    public LoadingRampRole(LoadingRampQuest quest) => this.quest = quest;

    public override void Begin(Companion companion)
    {
        base.Begin(companion);
        guarding = false;
    }

    public override bool HasDuty => guarding;
    public bool AtPost => guarding && Me.DistanceTo(quest.guardPost.position) < 1.5f;

    public override Status DoDuty()
    {
        Me.WalkTo(quest.guardPost.position);
        return Status.Running;
    }

    public override Status Intervene()
    {
        if (!quest.thief.HasDiamond) return Status.Failure;
        Me.SayOnce("Elması aldı! Çıkışı kapatıyorum!");
        Vector3 exit = quest.thief.rampExit.position;
        Me.WalkTo(Vector3.Lerp(quest.thief.transform.position, exit, 0.5f));
        return Status.Running;
    }

    public override float ThreatDistance =>
        SteeringBehaviors.Flat(quest.thief.transform.position - Player.transform.position).magnitude;

    public override float Struggle => quest.thief.HasDiamond ? 1f : 0f;
    public override string Hint => guarding ? "Kulübe bende. Sen minibüse bak." : "İstersen kulübedeki anahtarı ben koruyayım.";
    public override string TalkPrompt => guarding ? "Ortağa söyle: Beni izle" : "Ortağa söyle: Kulübeyi koru";

    public override void OnTalk()
    {
        guarding = !guarding;
        Me.Say(guarding ? "Tamam, kulübeyi ben korurum." : "Tamam, yanındayım.");
    }
}
