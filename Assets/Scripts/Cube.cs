using System;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public float SplitterChance { get; private set; } = 100f;

    public void Initialize(float currentSplitterChance)
    {
        float chanceSplitDivider = 2f;

        SplitterChance = currentSplitterChance / chanceSplitDivider;
    }

    public bool CanSplit()
    {
        float _minChance = 0f;
        float _maxChance = 100f;

        return UnityEngine.Random.Range(_minChance, _maxChance) < SplitterChance;
    }
}