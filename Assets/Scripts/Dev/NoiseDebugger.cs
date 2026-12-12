using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

// note it is recommended to use this class on noise that does not have splines
public class NoiseDebugger : MonoBehaviour
{
    [SerializeField] private Noise noise;
    [SerializeField] private int size = 2000;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        noise.Init(OnValidate, 0);
        OnValidate();
    }

    // cleans up resources
    private void OnDestroy()
    {
        noise.OnDestroy();
    }

    // updates the noise view
    private void OnValidate()
    {
        // setup job
        if (!Application.isPlaying || !noise.Settings.IsCreated) return;
        NativeArray<float2> tiles = new(size * size, Allocator.TempJob);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tiles[(size * y) + x] = new(x, y);

        // submits job to calculate biomes for each tile
        NativeArray<NoiseJob.Result> results = new(tiles.Length, Allocator.TempJob);
        JobHandle job = new NoiseJob
        {
            tiles = tiles,
            noise=noise.Settings,
            results = results
        }.Schedule(tiles.Length, 32);

        // sets the tiles
        job.Complete();
        Texture2D texture = new(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[results.Length];
        bool warningFlag = false;
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i].type == NoiseJob.Type.Biome)
                warningFlag = true;
            pixels[i] = new(results[i].value, results[i].value, results[i].value, 1f);
        }
        if (warningFlag)
            Debug.LogWarning("Warning noise debugger is returning biome indicies, which can give inaccurate noise images");

        // draw
        texture.SetPixels(pixels);
        texture.Apply();
        GetComponent<RawImage>().texture = texture;
        tiles.Dispose();
        results.Dispose();
    }
}
