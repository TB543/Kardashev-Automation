using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Biome", menuName = "Scriptable Objects/Biome")]
public class Biome : ScriptableObject
{
    [Header("Terrain Tiles")]
    public Sprite[] tiles;

    [Header("Generation Requirements")]
    [Range(0f, 1f)]
    public float minTemperature;

    [Range(0f, 1f)]
    public float maxTemperature;

    [Range(0f, 1f)]
    public float minHumidity;

    [Range(0f, 1f)]
    public float maxHumidity;

    [Range(0f, 1f)]
    public float minElevation;

    [Range(0f, 1f)]
    public float maxElevation;

    private Action regenerateTerrain;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void SetRegenerateTerrainFunction(Action function)
    {
        regenerateTerrain = function;
    }

    // called when values are updated in editor
    public void OnValidate()
    {
        regenerateTerrain?.Invoke();
    }

    // randomly selects a tile for the given biome to draw
    public Sprite GetTile() // todo add code to generate special tiles every once in a while
    {
        return tiles[UnityEngine.Random.Range(0, tiles.Length)];
    }
}
