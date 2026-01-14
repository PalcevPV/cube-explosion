using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    private SplitterChance _chance;
    private CubeSplitter _splitter;
    private CubeExplosion _explosion;
    private CubeColorizer _colorizer;

    public float SplitterChance { get; private set; } = 100f;

    private void Awake()
    {
        _chance = GetComponent<SplitterChance>();
        _splitter = GetComponent<CubeSplitter>();
        _explosion = GetComponent<CubeExplosion>();
        _colorizer = GetComponent<CubeColorizer>();
    }

    public void OnClicked()
    {
        if (_chance.CanSplit(SplitterChance))
        {
            Debug.Log("split");

            List<GameObject> newCubes = _splitter.Split(SplitterChance);
            _colorizer.SetColor(newCubes);
            _explosion.Explode(newCubes);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(float currentSplitterChance)
    {
        float chanceSplitDivider = 2f;

        SplitterChance = currentSplitterChance / chanceSplitDivider;
        Debug.Log("SplitterChance: " + SplitterChance);
    }
}