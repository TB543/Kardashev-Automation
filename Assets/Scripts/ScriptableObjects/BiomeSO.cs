using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Biome", menuName = "Scriptable Objects/Biome")]
public class BiomeSO : ScriptableObject
{
    [Serializable]
    public struct Settings
    {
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

    public Sprite[] sprites;
    public Settings settings;

    private Action regenerateTerrain;
    private Tile[] tiles;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init(Action function)
    {
        regenerateTerrain = function;
        tiles = new Tile[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprites[i];
            tiles[i] = tile;
        }
    }

    // called when values are updated in editor
    public void OnValidate()
    {
        regenerateTerrain?.Invoke();
    }

    // randomly selects a tile for the given biome to draw
    public Tile GetTile() // todo add code to generate special tiles every once in a while
    {
        return tiles[UnityEngine.Random.Range(0, tiles.Length)];
    }
}
