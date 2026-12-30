using UnityEngine;

public class LaserVisual : MonoBehaviour
{
    public ButterflyQuest quest;
    public Renderer[] beams;
    [ColorUsage(false, true)] public Color color = new Color(4f, 0.25f, 0.3f);

    MaterialPropertyBlock block;
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    void Awake() => block = new MaterialPropertyBlock();

    void Update()
    {
        float pulse = quest.SirenOn ? (Mathf.Repeat(Time.time * 4f, 1f) < 0.5f ? 2.5f : 0.2f)
                                    : 0.8f + 0.2f * Mathf.Sin(Time.time * 6f);
        block.SetColor(EmissionId, color * pulse);
        foreach (Renderer beam in beams) beam.SetPropertyBlock(block);
    }
}
