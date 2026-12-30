using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    [Tooltip("Bekçiye yakalanınca kaybedilen can")]
    public float caughtDamage = 35f;
    [Tooltip("Saniyede dolan can")]
    public float regeneration = 1.5f;

    public float Current { get; private set; }
    public float Ratio => Current / maxHealth;

    void Awake() => Current = maxHealth;

    void Update()
    {
        if (Current > 0f) Current = Mathf.Min(maxHealth, Current + regeneration * Time.deltaTime);
    }

    public void TakeDamage(float amount) => Current = Mathf.Max(0f, Current - amount);
    public void Refill() => Current = maxHealth;
}
