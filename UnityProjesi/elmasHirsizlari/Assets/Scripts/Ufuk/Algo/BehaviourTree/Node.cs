// Kaynak: ders, 9. hafta
using System;

public enum Status { Success, Failure, Running }

public abstract class Node
{
    public abstract Status Tick();
}

public class ConditionNode : Node
{
    readonly Func<bool> question;

    public ConditionNode(Func<bool> question)
    {
        this.question = question;
    }

    public override Status Tick()
    {
        return question() ? Status.Success : Status.Failure;
    }
}

public class ActionNode : Node
{
    readonly string name;
    readonly Func<Status> action;
    readonly Action<string> onRun;

    public ActionNode(string name, Func<Status> action, Action<string> onRun)
    {
        this.name = name;
        this.action = action;
        this.onRun = onRun;
    }

    public override Status Tick()
    {
        Status result = action();
        if (result == Status.Running) onRun?.Invoke(name);
        return result;
    }
}
