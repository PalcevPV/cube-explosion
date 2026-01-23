using System;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public float SplitterChance { get; private set; } = 100f;
    public event Action<Cube> SplitRequest;

    public void Initialize(float currentSplitterChance)
    {
        float chanceSplitDivider = 2f;

        SplitterChance = currentSplitterChance / chanceSplitDivider;
    }

    public void OnClicked()
    {
        SplitRequest?.Invoke(this);
    }

    public bool CanSplit()
    {
        float _minChance = 0f;
        float _maxChance = 100f;

        return UnityEngine.Random.Range(_minChance, _maxChance) < SplitterChance;
    }
}