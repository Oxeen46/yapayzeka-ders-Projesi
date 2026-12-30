using System.Collections.Generic;
using UnityEngine;

public class CompanionNeed : MonoBehaviour
{
    [Header("Girdi kümeleri (a, b, c, d köşeleri)")]
    public FuzzyVariable health = new("Can", 0f, 100f,
        new FuzzySet("Düşük", 0f, 0f, 25f, 50f),
        new FuzzySet("Orta", 25f, 50f, 65f, 90f),
        new FuzzySet("Yüksek", 65f, 90f, 100f, 100f));

    public FuzzyVariable threat = new("Tehdide uzaklık", 0f, 30f,
        new FuzzySet("Yakın", 0f, 0f, 3f, 6f),
        new FuzzySet("Orta", 3f, 6f, 8f, 13f),
        new FuzzySet("Uzak", 8f, 13f, 30f, 30f));

    public FuzzyVariable struggle = new("Zorlanma", 0f, 1f,
        new FuzzySet("Az", 0f, 0f, 0.25f, 0.5f),
        new FuzzySet("Orta", 0.25f, 0.5f, 0.6f, 0.85f),
        new FuzzySet("Çok", 0.6f, 0.85f, 1f, 1f));

    [Header("Çıktı kümeleri")]
    public FuzzyVariable need = new("Yardım ihtiyacı", 0f, 100f,
        new FuzzySet("Az", 0f, 0f, 15f, 40f),
        new FuzzySet("Orta", 25f, 50f, 50f, 75f),
        new FuzzySet("Çok", 60f, 85f, 100f, 100f));

    [Header("Eşikler")]
    [Tooltip("Bu değerin üstü 'Çok': ortak müdahale eder")]
    public float interveneAbove = 65f;
    [Tooltip("Bu değerin üstü 'Orta': ortak uyarır")]
    public float warnAbove = 40f;

    public float Value { get; private set; }

    FuzzyModule dangerModule, struggleModule;
    readonly Dictionary<FuzzyVariable, float> dangerInputs = new();
    readonly Dictionary<FuzzyVariable, float> struggleInputs = new();

    void Awake() => BuildRules();

    void BuildRules()
    {
        dangerModule = new FuzzyModule(need);
        // ÇALIŞ: kural tablosu
        dangerModule.AddRule("Çok", (health, "Düşük"), (threat, "Yakın"));
        dangerModule.AddRule("Çok", (health, "Düşük"), (threat, "Orta"));
        dangerModule.AddRule("Orta", (health, "Düşük"), (threat, "Uzak"));
        dangerModule.AddRule("Çok", (health, "Orta"), (threat, "Yakın"));
        dangerModule.AddRule("Orta", (health, "Orta"), (threat, "Orta"));
        dangerModule.AddRule("Az", (health, "Orta"), (threat, "Uzak"));
        dangerModule.AddRule("Orta", (health, "Yüksek"), (threat, "Yakın"));
        dangerModule.AddRule("Az", (health, "Yüksek"), (threat, "Orta"));
        dangerModule.AddRule("Az", (health, "Yüksek"), (threat, "Uzak"));

        struggleModule = new FuzzyModule(need);
        struggleModule.AddRule("Az", (struggle, "Az"));
        struggleModule.AddRule("Orta", (struggle, "Orta"));
        struggleModule.AddRule("Çok", (struggle, "Çok"));
    }

    public float Evaluate(float healthValue, float threatDistance, float struggleValue)
    {
        if (dangerModule == null) BuildRules();
        dangerInputs[health] = Mathf.Clamp(healthValue, health.min, health.max);
        dangerInputs[threat] = Mathf.Clamp(threatDistance, threat.min, threat.max);
        struggleInputs[struggle] = Mathf.Clamp01(struggleValue);

        // ÇALIŞ: iki modülün sonucunu birleştirme
        Value = Mathf.Max(dangerModule.Evaluate(dangerInputs), struggleModule.Evaluate(struggleInputs));
        return Value;
    }
}
