using System.Collections.Generic;
using UnityEngine;

public partial class GoapThief
{
    readonly List<GoapAction> actions = new();
    List<GoapAction> plan;
    int step;
    WorldState state;

    public IReadOnlyList<GoapAction> Actions
    {
        get
        {
            if (actions.Count == 0) BuildActions();
            return actions;
        }
    }

    void BuildActions()
    {
        actions.Clear();
        // ÇALIŞ: 6 eylem
        Add("Anahtarı al", takeKeyCost, s => !s.Is(Fact.BoothGuarded), Fact.HasKey, booth, workTime);
        Add("Minibüsü aç", openVanCost, s => s.Is(Fact.HasKey), Fact.DoorOpen, vanDoor, workTime);
        Add("Levyeyi al", takeCrowbarCost, s => true, Fact.HasCrowbar, toolBox, workTime);
        Add("Camı kır", breakWindowCost, s => s.Is(Fact.HasCrowbar), Fact.WindowBroken, vanWindow, workTime);
        Add("Elması al", takeDiamondCost, s => s.Is(Fact.DoorOpen) || s.Is(Fact.WindowBroken), Fact.HasDiamond, null, workTime);
        Add("Rampadan kaç", escapeCost, s => s.Is(Fact.HasDiamond), Fact.Escaped, rampExit, 0f);
    }

    void Add(string name, float cost, System.Func<WorldState, bool> precondition, Fact effects, Transform target, float duration)
    {
        actions.Add(new GoapAction(name, cost, precondition, effects) { target = target, duration = duration });
    }

    void Replan()
    {
        foreach (GoapAction a in actions)
        {
            bool danger = a.target != null && SteeringBehaviors.Flat(a.target.position - player.transform.position).magnitude < dangerRadius;
            // ÇALIŞ: duruma göre maliyet
            a.extraCost = danger ? dangerCost : 0f;
        }
        plan = GoapPlanner.Plan(state, Fact.Escaped, actions);
        step = 0;
        workTimer = 0f;
        mode = Mode.FollowingPlan;
    }

    void FollowPlan()
    {
        if (plan == null || step >= plan.Count)
        {
            Replan();
            return;
        }

        GoapAction action = plan[step];
        // ÇALIŞ: yeniden planlama
        if (!action.CanRun(state))
        {
            Replan();
            return;
        }

        Vehicle.maxSpeed = HasDiamond ? carrySpeed : walkSpeed;
        Vector3 target = TargetOf(action);
        if (workTimer <= 0f && SteeringBehaviors.Flat(target - transform.position).magnitude > path.arriveDistance)
        {
            Vehicle.Force = path.MoveTo(target) + AvoidCompanion();
            return;
        }

        Vehicle.Force = SteeringBehaviors.Stop(Vehicle);
        workTimer += Time.fixedDeltaTime;
        if (workTimer < action.duration) return;

        state = action.Apply(state);
        ShowEffect(action);
        workTimer = 0f;
        step++;
    }

    Vector3 TargetOf(GoapAction action)
    {
        if (action.target != null) return action.target.position;
        return state.Is(Fact.DoorOpen) ? vanDoor.position : vanWindow.position;
    }
}
