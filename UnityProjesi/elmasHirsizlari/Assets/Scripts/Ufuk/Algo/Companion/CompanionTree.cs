using UnityEngine;

public partial class Companion
{
    Node tree;
    string activeNode = "-";

    void BuildTree()
    {
        // ÇALIŞ: ağacın dalları
        var intervene = new Sequence(
            new ConditionNode(() => Need.Value >= Need.interveneAbove),
            new ActionNode("Müdahale", () => Role != null ? Role.Intervene() : Status.Failure, SetActiveNode));

        var role = new Sequence(
            new ConditionNode(() => Role != null && Role.HasDuty),
            new ActionNode("Görev rolü", () => Role.DoDuty(), SetActiveNode));

        var follow = new ActionNode("İzle", Follow, SetActiveNode);

        var warn = new Sequence(
            new ConditionNode(() => Need.Value >= Need.warnAbove),
            new ActionNode("Uyarı", Warn, SetActiveNode),
            new Selector(role, follow));

        // ÇALIŞ: dalların önceliği
        tree = new Selector(intervene, warn, role, follow);
    }

    void SetActiveNode(string node) => activeNode = node;

    Status Warn()
    {
        if (Role != null && Time.time >= nextHint && !string.IsNullOrEmpty(Role.Hint))
        {
            Say(Role.Hint);
            nextHint = Time.time + hintCooldown;
        }
        return Status.Success;
    }
}
