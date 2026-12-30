using UnityEngine;

public class RunawayDash : State<RunawayThief>
{
    public override string Name => "Elmasla kaç";

    public override void Enter(RunawayThief t) => t.Vehicle.maxSpeed = t.dashSpeed;

    public override void Execute(RunawayThief t)
    {
        t.Vehicle.Force = t.Path.MoveTo(t.hallCenter.position);
        if (t.Path.Arrived()) t.FSM.ChangeState(t.Wander);
    }

    public override void Exit(RunawayThief t) => t.Path.Clear();
}

public class RunawayWander : State<RunawayThief>
{
    Vector3 wanderTarget = Vector3.forward;

    public override string Name => "Dolaş (Wander)";

    public override void Enter(RunawayThief t) => t.Vehicle.maxSpeed = t.wanderSpeed;

    public override void Execute(RunawayThief t)
    {
        // ÇALIŞ: geçiş Dolaş - Kaç
        if (t.DistanceToPlayer < t.panicDistance)
        {
            t.FSM.ChangeState(t.Evade);
            return;
        }
        t.Vehicle.Force = SteeringBehaviors.Wander(t.Vehicle, ref wanderTarget, t.wanderRadius, t.wanderDistance, t.wanderJitter)
                        + t.AvoidForce();
    }
}

public class RunawayEvade : State<RunawayThief>
{
    float started, lastDanger, nextChoice;
    Vector3 escape;

    public override string Name => "Kaç (Evade)";

    public override void Enter(RunawayThief t)
    {
        t.Vehicle.maxSpeed = t.runSpeed;
        started = Time.time;
        lastDanger = Time.time;
        nextChoice = 0f;
    }

    public override void Execute(RunawayThief t)
    {
        if (t.DistanceToPlayer < t.panicDistance) lastDanger = Time.time;
        if (Time.time - lastDanger > t.calmTime)
        {
            t.FSM.ChangeState(t.Wander);
            return;
        }

        // ÇALIŞ: geçiş Kaç - Saklan
        bool ranEnough = Time.time - started > t.minEvadeTime;
        if (ranEnough && t.DistanceToPlayer > t.hideDistance && t.FindHidingPoint(out _))
        {
            t.FSM.ChangeState(t.Hide);
            return;
        }

        bool reached = SteeringBehaviors.Flat(escape - t.transform.position).magnitude < t.escapeReach;
        if (reached || Time.time >= nextChoice)
        {
            escape = t.PickEscapePoint(reached ? null : escape);
            nextChoice = Time.time + t.escapeInterval;
        }
        t.Vehicle.Force = t.Path.MoveTo(escape);
    }

    public override void Exit(RunawayThief t) => t.Path.Clear();
}

public class RunawayHide : State<RunawayThief>
{
    float lastDanger;

    public override string Name => "Saklan (Hide)";

    public override void Enter(RunawayThief t)
    {
        t.Vehicle.maxSpeed = t.runSpeed;
        t.HiddenTime = 0f;
        lastDanger = Time.time;
    }

    public override void Execute(RunawayThief t)
    {
        if (t.DistanceToPlayer < t.panicDistance) lastDanger = Time.time;

        // ÇALIŞ: geçiş Saklan - Kaç
        if (t.DistanceToPlayer < t.exposedDistance || !t.FindHidingPoint(out Vector3 point))
        {
            t.FSM.ChangeState(t.Evade);
            return;
        }

        if (Time.time - lastDanger > t.calmTime * 2f)
        {
            t.FSM.ChangeState(t.Wander);
            return;
        }

        t.Vehicle.Force = t.Path.MoveTo(point);
        t.HiddenTime = t.Path.Arrived() ? t.HiddenTime + Time.fixedDeltaTime : 0f;
    }

    public override void Exit(RunawayThief t)
    {
        t.HiddenTime = 0f;
        t.Path.Clear();
    }
}
