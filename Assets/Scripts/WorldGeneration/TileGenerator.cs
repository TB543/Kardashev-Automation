using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileGenerator : MonoBehaviour
{
    [SerializeField] private Noise[] noises;

    private Camera cam;
    private Tilemap map;
    private Plane mapPlane;
    private bool regernerateTerrain = false;
    private Vector2Int[] currentBbox = { Vector2Int.one * 10000, Vector2Int.one * 10000 };
    private readonly Vector2[] corners = { Vector2.zero, Vector2.up, Vector2.right, Vector2.one };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        map = GetComponent<Tilemap>();
        mapPlane = new(map.transform.forward, map.transform.position);
        OnValidate();
        System.Random seed = new(0); // todo this number value is the seed 
        foreach (Noise noise in noises)
            noise.Init(this.OnValidate, seed.Next()); 
    }

    // Update is called once per frame
    void Update()
    {
        Vector2Int[] visibleBbox = regernerateTerrain ? new Vector2Int[] { Vector2Int.one * 10000, Vector2Int.one * 10000 } : GetVisibleBbox();
        regernerateTerrain = false;
        AddTiles(visibleBbox);
        RemoveTiles(visibleBbox);
        currentBbox = visibleBbox;
    }

    // frees resources on exit
    private void OnDestroy()
    {
        foreach (Noise noise in noises)
            noise.OnDestroy();
    }

    // regenerates all visible terrain when editor settings are changed
    private void OnValidate()
    {
        if (!Application.isPlaying) return;
        regernerateTerrain = true;
    }

    // gets the bbox off visible tiles
    private Vector2Int[] GetVisibleBbox()
    {
        // calcualtes position of each corner
        Vector2Int[] bbox = { new(int.MaxValue, int.MaxValue), new(int.MinValue, int.MinValue) };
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
        List<Vector2Int> result = new();
        for (int x = bbox1[0].x; x <= bbox1[1].x; x++)
        {
            for (int y = bbox1[0].y; y <= bbox1[1].y; y++)
            {
                Vector2Int cell = new(x, y);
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
        NativeArray<float2> tiles = new(area.Count, Allocator.TempJob);
        for (int i = 0; i < area.Count; i++)
            tiles[i] = new(area[i].x, area[i].y);

        // gets noise native array
        NativeArray<BlobAssetReference<NoiseGenerator.Settings>> noiseParams = new(noises.Length, Allocator.TempJob);
        for (int i = 0; i < noises.Length; i++)
            noiseParams[i] = noises[i].Settings;


        // submits job to calculate biomes for each tile
        NativeArray<NoiseJob.Result> results = new(tiles.Length, Allocator.TempJob);
        JobHandle job = new NoiseJob
        {
            tiles=tiles,
            noises=noiseParams,
            results=results
        }.Schedule(tiles.Length, 32);

        // sets the tiles
        job.Complete();
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i].type != NoiseJob.Type.Biome)
                throw new System.Exception("Invalid NoiseJob return type. Expected Type.Biome");
            if (results[i].value == -1)
                throw new System.Exception("Found a tile with no possible biomes for given noise settings");
            map.SetTile((Vector3Int)area[i], Biome.GetById((int)results[i].value).GetTile());
        }

        tiles.Dispose();
        noiseParams.Dispose();
        results.Dispose();
    }

    // removes tiles outside of the visible bbox that have not already been removed
    private void RemoveTiles(Vector2Int[] visibleBbox)
    {
        foreach (Vector2Int cell in AreaDifference(currentBbox, visibleBbox))
            map.SetTile((Vector3Int)cell, null);
    }
}
