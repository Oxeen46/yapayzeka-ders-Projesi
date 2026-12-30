using UnityEngine;

[CreateAssetMenu(menuName = "Elmas Hırsızları/Sürü Ayarları")]
public class FlockSettings : ScriptableObject
{
    [Header("Komşuluk (m)")]
    public float neighbourRadius = 3.5f;
    public float separationRadius = 1.1f;

    [Header("Sürü ağırlıkları")]
    public float separationWeight = 3f;
    public float alignmentWeight = 1.2f;
    public float cohesionWeight = 1.6f;

    [Header("Kaçma")]
    public float fleeDistance = 4.2f;
    public float fleeWeight = 3f;

    [Header("Dolaşma")]
    public float wanderWeight = 0.5f;
    public float wanderRadius = 1.2f;
    public float wanderDistance = 1.5f;
    public float wanderJitter = 30f;

    [Header("Duvardan kaçınma")]
    public float wallDistance = 1.6f;
    public float wallWeight = 7f;

    [Header("Kafes")]
    [Tooltip("Kafesin içinde bu kadar kalan kelebek yerleşir ve dışarı çıkmaz (sn)")]
    public float settleTime = 0.6f;
    [Tooltip("Birinden kaçtıktan sonra bu kadar süre sürülüyor sayılır (sn)")]
    public float herdMemory = 2.5f;
    [Tooltip("Sakin kelebek kafesin ortasına bundan fazla yaklaşmaz (m)")]
    public float cageAvoidDistance = 5f;

    [Header("Hız (m/sn)")]
    public float calmSpeed = 1.2f;
    public float fleeSpeed = 3.6f;
}
