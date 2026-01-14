using UnityEngine;

public class SplitterChance : MonoBehaviour
{
    private float _minChance = 0f;
    private float _maxChance = 100f;

    public bool CanSplit(float splitterChance)
    {
        bool result = Random.Range(_minChance, _maxChance) < splitterChance;

        return result;
    }
}