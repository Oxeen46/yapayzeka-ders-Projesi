using UnityEngine;

public class GuardGlobal : State<Guard>
{
    public override void Execute(Guard g)
    {
        // ÇALIŞ: global durum
        if (g.SeesPlayer) g.Memory.Remember(g.player.transform.position);
    }
}

public class GuardPatrol : State<Guard>
{
    float waitUntil;

    public override string Name => "Devriye";

    public override void Enter(Guard g)
    {
        g.Vehicle.maxSpeed = g.patrolSpeed;
        waitUntil = 0f;
    }

    public override void Execute(Guard g)
    {
        // ÇALIŞ: geçiş Devriye - Şüphelen
        if (g.SeesPlayer)
        {
            g.FSM.ChangeState(g.Suspicious);
            return;
        }

        if (Time.time < waitUntil)
        {
            g.Stand();
            return;
        }

        g.WalkTo(g.patrolPoints[g.PatrolIndex].position);
        if (g.Path.Arrived()) NextPoint(g);
    }

    void NextPoint(Guard g)
    {
        int last = g.patrolPoints.Length - 1;
        if (g.PatrolIndex >= last) g.PatrolDirection = -1;
        if (g.PatrolIndex <= 0) g.PatrolDirection = 1;
        bool atEnd = g.PatrolIndex == 0 || g.PatrolIndex == last;
        g.PatrolIndex = Mathf.Clamp(g.PatrolIndex + g.PatrolDirection, 0, last);
        if (atEnd) waitUntil = Time.time + g.patrolPause;
    }
}

public class GuardSuspicious : State<Guard>
{
    float lookTimer;

    public override string Name => "Şüphelen";

    public override void Enter(Guard g)
    {
        g.Vehicle.maxSpeed = g.suspiciousSpeed;
        lookTimer = 0f;
        SoundManager.Play(Sound.Suspicious, g.transform.position);
    }

    public override void Execute(Guard g)
    {
        // ÇALIŞ: geçiş Şüphelen - Kovala
        bool clearlySeen = g.Vision.SeenDuration >= g.clearSightTime || g.DistanceToPlayer < g.instantChaseDistance;
        if (g.SeesPlayer && clearlySeen)
        {
            g.FSM.ChangeState(g.Chase);
            return;
        }

        g.WalkTo(g.Memory.LastPosition);
        if (!g.Path.Arrived()) return;

        lookTimer += Time.fixedDeltaTime;
        g.LookAround(lookTimer);
        // ÇALIŞ: geçiş Şüphelen - Devriye
        if (lookTimer >= g.suspiciousLookTime)
        {
            g.Memory.Forget();
            g.FSM.ChangeState(g.Patrol);
        }
    }
}

public class GuardChase : State<Guard>
{
    public override string Name => "Kovala";

    public override void Enter(Guard g)
    {
        g.Vehicle.maxSpeed = g.chaseSpeed;
        SoundManager.Play(Sound.Alert, g.transform.position);
    }

    public override void Execute(Guard g)
    {
        if (g.OffDuty)
        {
            g.FSM.ChangeState(g.Patrol);
            return;
        }

        if (g.DistanceToPlayer < g.catchDistance)
        {
            g.Stand();
            QuestManager.Instance.PlayerCaught();
            return;
        }

        // ÇALIŞ: geçiş Kovala - Ara
        if (g.Memory.Age > g.loseTime)
        {
            g.FSM.ChangeState(g.Search);
            return;
        }

        if (g.SeesPlayer)
        {
            // ÇALIŞ: kovalama (Pursuit)
            g.Vehicle.Force = SteeringBehaviors.Pursuit(g.Vehicle, g.player.transform.position, g.player.Velocity)
                            + SteeringBehaviors.AvoidObstacles(g.Vehicle, g.avoidLookDistance, 0.3f, g.Vision.obstacles);
            g.Path.Clear();
        }
        else
        {
            g.WalkTo(g.Memory.LastPosition);
        }
    }
}

public class GuardSearch : State<Guard>
{
    Vector3 point;
    float lookTimer;

    public override string Name => "Ara";

    public override void Enter(Guard g)
    {
        g.Vehicle.maxSpeed = g.suspiciousSpeed;
        point = g.Memory.LastPosition;
        lookTimer = 0f;
    }

    public override void Execute(Guard g)
    {
        // ÇALIŞ: geçiş Ara - Kovala
        if (g.SeesPlayer)
        {
            g.FSM.ChangeState(g.Chase);
            return;
        }

        // ÇALIŞ: geçiş Ara - Devriye
        if (!g.Memory.Remembers)
        {
            g.FSM.ChangeState(g.Patrol);
            return;
        }

        g.WalkTo(point);
        if (!g.Path.Arrived()) return;

        lookTimer += Time.fixedDeltaTime;
        g.LookAround(lookTimer);
        if (lookTimer < g.suspiciousLookTime * 0.6f) return;

        Vector2 random = Random.insideUnitCircle * g.searchRadius;
        point = g.Memory.LastPosition + new Vector3(random.x, 0f, random.y);
        lookTimer = 0f;
    }
}
