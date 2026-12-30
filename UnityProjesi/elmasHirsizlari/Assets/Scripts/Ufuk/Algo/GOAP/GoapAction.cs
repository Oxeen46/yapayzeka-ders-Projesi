using System;
using UnityEngine;

public class GoapAction
{
    public readonly string name;
    public readonly float cost;
    public readonly Func<WorldState, bool> precondition;
    public readonly Fact effects;

    public Transform target;
    public float duration;

    public float extraCost;
    public float TotalCost => cost + extraCost;

    public GoapAction(string name, float cost, Func<WorldState, bool> precondition, Fact effects)
    {
        this.name = name;
        this.cost = cost;
        this.precondition = precondition;
        this.effects = effects;
    }

    // ÇALIŞ: önkoşul ve etki
    public bool CanRun(WorldState state) => precondition(state);
    public WorldState Apply(WorldState state) => state.With(effects);
}
