using System;

[Serializable]
public class FuzzyVariable
{
    public string name;
    public float min, max;
    public FuzzySet[] sets;

    public FuzzyVariable(string name, float min, float max, params FuzzySet[] sets)
    {
        this.name = name;
        this.min = min;
        this.max = max;
        this.sets = sets;
    }

    public float Membership(string term, float x)
    {
        return Find(term).Membership(x);
    }

    public FuzzySet Find(string term)
    {
        foreach (FuzzySet set in sets)
            if (set.name == term) return set;
        throw new ArgumentException($"{name} değişkeninde {term} terimi yok.");
    }
}
