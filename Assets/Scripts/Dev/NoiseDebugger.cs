using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class NoiseDebugger : MonoBehaviour
{
    [SerializeField] private Noise[] noises;
    [SerializeField] private int size = 2000;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        System.Random seed = new(UnityEngine.Random.Range(0, 10000)); // note this number value is the seed 
        foreach (Noise noise in noises)
            noise.Init(OnValidate, seed.Next());
        OnValidate();
    }

    // cleans up resources
    private void OnDestroy()
    {
        foreach (Noise noise in noises)
            noise.OnDestroy();
    }

    // updates the noise view
    private void OnValidate()
    {
        // does nothing if game has not finished setting up
        if (!Application.isPlaying) return;
        foreach (Noise noise in noises)
            if (!noise.Settings.IsCreated) return;

        // setup job
        NativeArray<float2> tiles = new(size * size, Allocator.TempJob);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tiles[(size * y) + x] = new(x, y);

        // gets noise native array
        NativeArray<BlobAssetReference<NoiseGenerator.Settings>> noiseParams = new(noises.Length, Allocator.TempJob);
        for (int i = 0; i < noises.Length; i++)
            noiseParams[i] = noises[i].Settings;

        // submits job to calculate biomes for each tile
        NativeArray<NoiseJob.Result> results = new(tiles.Length, Allocator.TempJob);
        JobHandle job = new NoiseJob
        {
            tiles = tiles,
            noises=noiseParams,
            results = results
        }.Schedule(tiles.Length, 32);

        // sets the tiles
        job.Complete();
        Texture2D texture = new(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[results.Length];
        bool warning = false;
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i].type == NoiseJob.Type.Biome && (int)results[i].value != -1)
                pixels[i] = Biome.GetById(results[i].biomes).DebugColor;
            else
            {
                if (results[i].type == NoiseJob.Type.Multiple)
                    warning = true;
                pixels[i] = new(results[i].value, results[i].value, results[i].value, 1f);
            }
        }

        // draw
        if (warning)
            Debug.LogWarning("Found a tile with no possible biomes for given noise settings");
        texture.SetPixels(pixels);
        texture.Apply();
        GetComponent<RawImage>().texture = texture;
        tiles.Dispose();
        noiseParams.Dispose();
        results.Dispose();
    }
}
