public class Selector : Node
{
    readonly Node[] children;

    public Selector(params Node[] children)
    {
        this.children = children;
    }

    public override Status Tick()
    {
        foreach (Node child in children)
        {
            Status result = child.Tick();
            // ÇALIŞ: Selector (VEYA)
            if (result != Status.Failure) return result;
        }
        return Status.Failure;
    }
}
