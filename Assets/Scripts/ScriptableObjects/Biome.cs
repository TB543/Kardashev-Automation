using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Biome", menuName = "Scriptable Objects/Biome")]
public class Biome : ScriptableObject
{
    [SerializeField] private Sprite[] sprites;

    private Action regenerateTerrain;
    private Tile[] tiles;
    private int id = -1;

    public int Id => id;

    private static Dictionary<int, Biome> biomeMap = new();

    // allows recalling biome by id
    public static Biome GetById(int id)
    {
        return biomeMap[id];
    }

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init(Action function)
    {
        regenerateTerrain = function;
        tiles = new Tile[sprites.Length];
        id = id == -1 ? biomeMap.Count : id;
        biomeMap[id] = this;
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

    // frees this object

    // randomly selects a tile for the given biome to draw
    public Tile GetTile() // todo add code to generate special tiles every once in a while
    {
        return tiles[UnityEngine.Random.Range(0, tiles.Length)];
    }
}
