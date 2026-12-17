using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Biome", menuName = "Scriptable Objects/Biome")]
public class Biome : ScriptableObject
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Color debugColor;

    private Tile[] tiles;

    public Color DebugColor => debugColor;

    private static Dictionary<ulong, Biome> biomeMap = new();

    // allows recalling biome by id
    public static Biome GetById(ulong id)
    {
        return biomeMap[1UL << math.tzcnt(id)];
    }

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging) and returns biome id
    public ulong Init()
    {
        // handles if biome has already been initalized
        if (biomeMap.ContainsValue(this))
            return biomeMap.First(x => x.Value == this).Key;

        // set biome id
        ulong id = 0;
        if (biomeMap.Count > 64)
            throw new System.Exception("Only 64 biomes are allowed per terrain");
        id |= 1UL << biomeMap.Count;
        biomeMap[id] = this;

        // init sprites
        tiles = new Tile[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            Tile tile = CreateInstance<Tile>();
            tile.sprite = sprites[i];
            tiles[i] = tile;
        }
        return id;
    }

    // removes all biomes from biome map
    public static void Dispose()
    {
        biomeMap = new();
    }

    // randomly selects a tile for the given biome to draw
    public Tile GetTile() // todo add code to generate special tiles every once in a while
    {
        return tiles[UnityEngine.Random.Range(0, tiles.Length)];
    }
}
