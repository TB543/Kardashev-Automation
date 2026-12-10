using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Biome", menuName = "Scriptable Objects/Biome")]
public class Biome : ScriptableObject
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private BiomeGenerator.Settings settings;

    private Action regenerateTerrain;
    private Tile[] tiles;

    public BiomeGenerator.Settings Settings => settings;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init(Action function)
    {
        regenerateTerrain = function;
        tiles = new Tile[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            Tile tile = CreateInstance<Tile>();
            tile.sprite = sprites[i];
            tiles[i] = tile;
        }
    }

    // called when values are updated in editor
    public void OnValidate()
    {
        if (!Application.isPlaying) return;
        regenerateTerrain?.Invoke();
    }

    // randomly selects a tile for the given biome to draw
    public Tile GetTile() // todo add code to generate special tiles every once in a while
    {
        return tiles[UnityEngine.Random.Range(0, tiles.Length)];
    }
}
