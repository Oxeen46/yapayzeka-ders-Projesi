public class Inverter : Node
{
    readonly Node child;

    public Inverter(Node child)
    {
        this.child = child;
    }

    public override Status Tick()
    {
        Status result = child.Tick();
        // ÇALIŞ: Inverter (DEĞİL)
        if (result == Status.Success) return Status.Failure;
        if (result == Status.Failure) return Status.Success;
        return Status.Running;
    }
}
