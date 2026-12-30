using UnityEngine;

public abstract class Quest : MonoBehaviour
{
    [Header("Bölüm")]
    public string title;
    [Tooltip("Bölüm bitince açılan kırmızı kapı")]
    public Door exitDoor;
    [Tooltip("Bölümün başındaki kayıt noktası")]
    public Transform playerCheckpoint;
    public Transform companionCheckpoint;

    protected PlayerController Player => QuestManager.Instance.player;
    protected Companion Companion => QuestManager.Instance.companion;

    public abstract string Goal { get; }

    public virtual string ProgressText => "";
    public virtual float ProgressBar => -1f;

    public CompanionRole Role { get; protected set; }

    public abstract void Restart();

    public virtual void BeginFromPrevious() => Restart();

    public abstract void Tick();

    public virtual void Finish() { }

    protected void Complete() => QuestManager.Instance.CompleteQuest();
    protected void Fail(string reason) => QuestManager.Instance.FailQuest(reason);

    protected float PlayerDistance(Vector3 point)
    {
        return SteeringBehaviors.Flat(point - Player.transform.position).magnitude;
    }
}
