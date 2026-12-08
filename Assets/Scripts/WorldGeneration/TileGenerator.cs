using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class TileGenerator : MonoBehaviour
{
    [SerializeField] private Tilemap map;
    [SerializeField] private Noise elevation;
    [SerializeField] private Noise temperature;
    [SerializeField] private Noise humidity;
    [SerializeField] private Biome[] biomes;
    [SerializeField] private BiomeResolver.DebugReturnType debugMode = BiomeResolver.DebugReturnType.NoDebug;

    private Camera cam;
    private Plane mapPlane;
    private Texture2D debugNoiseTexture;
    private NativeArray<Biome.Settings> biomeSettings;
    private bool regernerateTerrain = false;
    private Vector2Int[] currentBbox = { Vector2Int.one * 1000, Vector2Int.one * 1000 };
    private readonly Vector2[] corners = { Vector2.zero, Vector2.up, Vector2.right, Vector2.one };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        mapPlane = new Plane(map.transform.forward, map.transform.position);
        biomeSettings = new NativeArray<Biome.Settings>(biomes.Length, Allocator.Persistent);
        OnValidate();

        // todo these number values are the seed 
        elevation.Init(this.OnValidate, 0);
        temperature.Init(this.OnValidate, 1);
        humidity.Init(this.OnValidate, 2);
        foreach (Biome biome in biomes)
            biome.Init(this.OnValidate);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2Int[] visibleBbox = regernerateTerrain ? new Vector2Int[] { Vector2Int.one * 1000, Vector2Int.one * 1000 } : GetVisibleBbox();
        regernerateTerrain = false;
        AddTiles(visibleBbox);
        RemoveTiles(visibleBbox);
        currentBbox = visibleBbox;
    }

    // frees resources on exit
    private void OnDestroy()
    {
        if (biomeSettings.IsCreated)
            biomeSettings.Dispose();
    }

    // regenerates all visible terrain when editor settings are changed
    private void OnValidate()
    {
        regernerateTerrain = true;
        biomeSettings = new NativeArray<Biome.Settings>(biomes.Length, Allocator.Persistent);
        GetComponent<Canvas>().enabled = debugMode != BiomeResolver.DebugReturnType.NoDebug;
        GetComponent<RawImage>().enabled = debugMode != BiomeResolver.DebugReturnType.NoDebug;
        for (int i = 0; i < biomes.Length; i++)
            biomeSettings[i] = biomes[i].settings;
    }

    // gets the bbox off visible tiles
    private Vector2Int[] GetVisibleBbox()
    {
        // calcualtes position of each corner
        Vector2Int[] bbox = { new Vector2Int(int.MaxValue, int.MaxValue), new Vector2Int(int.MinValue, int.MinValue) };
        foreach (Vector2 corner in corners)
        {
            Ray ray = cam.ViewportPointToRay(corner);
            if (mapPlane.Raycast(ray, out float distance))
            {
                Vector3 worldPosition = ray.GetPoint(distance);
                Vector3Int cell = map.WorldToCell(worldPosition);

                // gets min and max values
                bbox[0].x = Mathf.Min(bbox[0].x, cell.x);
                bbox[0].y = Mathf.Min(bbox[0].y, cell.y);
                bbox[1].x = Mathf.Max(bbox[1].x, cell.x);
                bbox[1].y = Mathf.Max(bbox[1].y, cell.y);
            }
        }

        // adds padding
        int padding = 3;
        bbox[0].x -= padding;
        bbox[0].y -= padding;
        bbox[1].x += padding;
        bbox[1].y += padding;
        return bbox;
    }

    // gets the area contained exclusively in the first bbox
    private List<Vector2Int> AreaDifference(Vector2Int[] bbox1, Vector2Int[] bbox2)
    {
        List<Vector2Int> result = new List<Vector2Int>();
        for (int x = bbox1[0].x; x <= bbox1[1].x; x++)
        {
            for (int y = bbox1[0].y; y <= bbox1[1].y; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (cell.x < bbox2[0].x || cell.x > bbox2[1].x || cell.y < bbox2[0].y || cell.y > bbox2[1].y)
                    result.Add(cell);
            }
        }
        return result;
    }

    // creates new tiles within the visible bbox that are not already drawn
    private void AddTiles(Vector2Int[] visibleBbox)
    {
        // gets tiles as native array
        List<Vector2Int> area = AreaDifference(visibleBbox, currentBbox);
        NativeArray<int2> tiles = new NativeArray<int2>(area.Count, Allocator.TempJob);
        for (int i = 0; i < area.Count; i++)
            tiles[i] = new int2(area[i].x, area[i].y);

        // submits job to calculate biomes for each tile
        NativeArray<float> results = new NativeArray<float>(tiles.Length, Allocator.TempJob);
        JobHandle job = new BiomeResolver
        {
            tiles=tiles,
            elevation=elevation.settings,
            temperature=temperature.settings,
            humidity=humidity.settings,
            biomes=biomeSettings,
            returnType=debugMode,
            results=results
        }.Schedule(tiles.Length, 32);

        // sets the tiles
        job.Complete();
        if (debugMode == BiomeResolver.DebugReturnType.NoDebug)
        {
            for (int i = 0; i < results.Length; i++)
                map.SetTile((Vector3Int)area[i], biomes[(int)results[i]].GetTile());
        }

        // note this debugging block will only work for 1 tile update, but its solely for debugging so does not matter
        else if (results.Length > 1)
        {
            debugNoiseTexture = new Texture2D(visibleBbox[1].x - visibleBbox[0].x + 1, visibleBbox[1].y - visibleBbox[0].y + 1, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                float value = Mathf.Clamp01(results[i]);
                pixels[i] = new Color(value, value, value, 1f);
            }
            debugNoiseTexture.SetPixels(pixels);
            debugNoiseTexture.Apply();
            GetComponent<RawImage>().texture = debugNoiseTexture;
            //GetComponent<RawImage>().color = Color.white;
        }

        tiles.Dispose();
        results.Dispose();
    }

    // removes tiles outside of the visible bbox that have not already been removed
    private void RemoveTiles(Vector2Int[] visibleBbox)
    {
        foreach (Vector2Int cell in AreaDifference(currentBbox, visibleBbox))
            map.SetTile((Vector3Int)cell, null);
    }
}
