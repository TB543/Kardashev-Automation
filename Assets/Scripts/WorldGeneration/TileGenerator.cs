using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileGenerator : MonoBehaviour
{
    [SerializeField] private Tilemap map;
    [SerializeField] private Noise elevation;
    [SerializeField] private Noise temperature;
    [SerializeField] private Noise humidity;
    [SerializeField] private Biome[] biomes;

    private Camera cam;
    private Plane mapPlane;
    private BiomeResolver biomeResolver;
    private bool regernerateTerrain = false;
    private Vector2Int[] currentBbox = { Vector2Int.one * 1000000, Vector2Int.one * 1000000 };
    private readonly Vector2[] corners = { Vector2.zero, Vector2.up, Vector2.right, Vector2.one };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        mapPlane = new Plane(map.transform.forward, map.transform.position);
        biomeResolver = new BiomeResolver(biomes, elevation, temperature, humidity, 0); // todo this 0 is the seed modify later

        elevation.SetRegenerateTerrainFunction(this.RegenerateTerrain);
        temperature.SetRegenerateTerrainFunction(this.RegenerateTerrain);
        humidity.SetRegenerateTerrainFunction(this.RegenerateTerrain);
        foreach (Biome biome in biomes)
            biome.SetRegenerateTerrainFunction(this.RegenerateTerrain);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2Int[] visibleBbox = regernerateTerrain ? new Vector2Int[] { Vector2Int.one * 1000000, Vector2Int.one * 1000000 } : GetVisibleBbox();
        regernerateTerrain = false;
        AddTiles(visibleBbox);
        RemoveTiles(visibleBbox);
        currentBbox = visibleBbox;
    }

    // regenerates all visible terrain only used for debugging
    private void RegenerateTerrain()
    {
        regernerateTerrain = true;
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
        foreach (Vector2Int cell in AreaDifference(visibleBbox, currentBbox))
        {
            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = biomeResolver.GetBiomeTile(cell);
            map.SetTile((Vector3Int)cell, tile);
        }
    }

    // removes tiles outside of the visible bbox that have not already been removed
    private void RemoveTiles(Vector2Int[] visibleBbox)
    {
        foreach (Vector2Int cell in AreaDifference(currentBbox, visibleBbox))
            map.SetTile((Vector3Int)cell, null);
    }
}
