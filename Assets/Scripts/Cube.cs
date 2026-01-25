using UnityEngine;

public class Cube : MonoBehaviour
{
    public float SplitterChance { get; private set; } = 100f;
    public float ExplosionRadius { get; private set; } = 100f;
    public float ExplosionForce { get; private set; } = 100f;

    public void Initialize(float currentSplitterChance, float currentExplosionRadius, float currentExplosionForce)
    {
        float divider = 2f;
        float multiplier = 1.5f;

        SplitterChance = currentSplitterChance / divider;
        ExplosionRadius = currentExplosionRadius * multiplier;
        ExplosionForce = currentExplosionForce * multiplier;
    }

    public bool CanSplit()
    {
        float minChance = 0f;
        float maxChance = 100f;

        return UnityEngine.Random.Range(minChance, maxChance) < SplitterChance;
    }
}