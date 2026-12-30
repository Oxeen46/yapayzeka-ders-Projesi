public class Sequence : Node
{
    readonly Node[] children;

    public Sequence(params Node[] children)
    {
        this.children = children;
    }

    public override Status Tick()
    {
        foreach (Node child in children)
        {
            Status result = child.Tick();
            // ÇALIŞ: Sequence (VE)
            if (result != Status.Success) return result;
        }
        return Status.Success;
    }
}
