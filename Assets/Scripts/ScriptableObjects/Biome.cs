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
}
