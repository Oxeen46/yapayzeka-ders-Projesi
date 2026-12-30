using System.Collections.Generic;
using UnityEngine;

public class FuzzyModule
{
    class Rule
    {
        public (FuzzyVariable variable, string term)[] conditions;
        public string output;
    }

    const int Samples = 50;

    readonly FuzzyVariable output;
    readonly List<Rule> rules = new();

    public FuzzyModule(FuzzyVariable output)
    {
        this.output = output;
    }

    public int RuleCount => rules.Count;

    public void AddRule(string outputTerm, params (FuzzyVariable, string)[] conditions)
    {
        rules.Add(new Rule { conditions = conditions, output = outputTerm });
    }

    public float Evaluate(Dictionary<FuzzyVariable, float> inputs)
    {
        var strengths = new Dictionary<string, float>();
        foreach (Rule rule in rules)
        {
            float strength = 1f;
            foreach (var (variable, term) in rule.conditions)
                // ÇALIŞ: kural gücü (VE = min)
                strength = Mathf.Min(strength, variable.Membership(term, inputs[variable]));

            strengths.TryGetValue(rule.output, out float best);
            // ÇALIŞ: kuralları birleştirme (VEYA = max)
            strengths[rule.output] = Mathf.Max(best, strength);
        }

        float weighted = 0f, total = 0f;
        for (int i = 0; i <= Samples; i++)
        {
            float x = Mathf.Lerp(output.min, output.max, i / (float)Samples);
            float height = 0f;
            foreach (var pair in strengths)
                height = Mathf.Max(height, Mathf.Min(pair.Value, output.Membership(pair.Key, x)));
            weighted += x * height;
            total += height;
        }
        // ÇALIŞ: durulama (ağırlık merkezi)
        return total > 0f ? weighted / total : output.min;
    }
}
