using System;
using UnityEngine;

[Serializable]
public class FuzzySet
{
    public string name;
    public float a, b, c, d;

    public FuzzySet(string name, float a, float b, float c, float d)
    {
        this.name = name;
        this.a = a;
        this.b = b;
        this.c = c;
        this.d = d;
    }

    public float Membership(float x)
    {
        // ÇALIŞ: üyelik derecesi (yamuk küme)
        if (x >= b && x <= c) return 1f;
        if (x <= a || x >= d) return 0f;
        return x < b ? Mathf.InverseLerp(a, b, x) : Mathf.InverseLerp(d, c, x);
    }
}
