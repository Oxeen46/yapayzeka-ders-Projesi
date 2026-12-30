using UnityEngine;

public abstract class CompanionRole
{
    protected Companion Me { get; private set; }
    protected PlayerController Player => Me.player;

    public virtual void Begin(Companion companion) => Me = companion;

    public virtual bool HasDuty => true;
    public abstract Status DoDuty();

    public abstract Status Intervene();

    public abstract string Hint { get; }

    public virtual float ThreatDistance => 30f;

    public abstract float Struggle { get; }

    public virtual string TalkPrompt => "Konuş";
    public virtual void OnTalk() => Me.Say(Hint);
    public virtual string DebugLine => "";
}
