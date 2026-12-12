using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Biome", menuName = "Scriptable Objects/Biome")]
public class Biome : ScriptableObject
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Color debugColor;

    private Tile[] tiles;
    private int id = -1;

    public Color DebugColor => debugColor;
    public int Id => id;

    private static Dictionary<int, Biome> biomeMap = new();

    // allows recalling biome by id
    public static Biome GetById(int id)
    {
        return biomeMap[id];
    }

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init()
    {
        if (id != -1) return;
        tiles = new Tile[sprites.Length];
        id = biomeMap.Count;
        biomeMap[id] = this;
        for (int i = 0; i < sprites.Length; i++)
        {
            Tile tile = CreateInstance<Tile>();
            tile.sprite = sprites[i];
            tiles[i] = tile;
        }
    }

    // randomly selects a tile for the given biome to draw
    public Tile GetTile() // todo add code to generate special tiles every once in a while
    {
        return tiles[UnityEngine.Random.Range(0, tiles.Length)];
    }
}
