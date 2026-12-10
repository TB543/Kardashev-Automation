using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class NoiseDebugger : MonoBehaviour
{
    [SerializeField] private Noise noise;
    [SerializeField] private int size = 2000;


    // perlin job
    [BurstCompile]
    public struct NoiseJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<float2> tiles;
        [ReadOnly]
        public BlobAssetReference<NoiseGenerator.Settings> settings;

        [WriteOnly]
        public NativeArray<float> results;

        // runs perlin in parallel
        public void Execute(int index)
        {
            results[index] = NoiseGenerator.Perlin(tiles[index], ref settings.Value);
        }
    }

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
        NativeArray<float2> tiles = new NativeArray<float2>(size * size, Allocator.TempJob);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tiles[(size * y) + x] = new float2(x, y);

        // submits job to calculate biomes for each tile
        NativeArray<float> results = new NativeArray<float>(tiles.Length, Allocator.TempJob);
        Debug.Log(noise.Settings);
        JobHandle job = new NoiseJob
        {
            tiles = tiles,
            settings=noise.Settings,
            results = results
        }.Schedule(tiles.Length, 32);

        // sets the tiles
        job.Complete();
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[results.Length];
        for (int i = 0; i < results.Length; i++)
            pixels[i] = new Color(results[i], results[i], results[i], 1f);

        // draw
        texture.SetPixels(pixels);
        texture.Apply();
        GetComponent<RawImage>().texture = texture;
        tiles.Dispose();
        results.Dispose();
    }
}
