using System;
using System.Collections.Generic;

[Flags]
public enum Fact
{
    None = 0,
    BoothGuarded = 1,
    HasKey = 2,
    HasCrowbar = 4,
    DoorOpen = 8,
    WindowBroken = 16,
    HasDiamond = 32,
    Escaped = 64,
}

public struct WorldState : IEquatable<WorldState>
{
    Fact facts;

    public WorldState(Fact facts)
    {
        this.facts = facts;
    }

    // ÇALIŞ: dünya durumu
    public bool Is(Fact fact) => (facts & fact) == fact;

    public void Set(Fact fact, bool value)
    {
        if (value) facts |= fact;
        else facts &= ~fact;
    }

    public WorldState With(Fact effects) => new WorldState(facts | effects);

    public bool Equals(WorldState other) => facts == other.facts;
    public override bool Equals(object obj) => obj is WorldState other && Equals(other);
    public override int GetHashCode() => (int)facts;
    public override string ToString() => facts.ToString();
}
