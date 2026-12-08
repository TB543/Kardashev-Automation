using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.ProjectAuditor.Editor;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class NoiseDebug : MonoBehaviour
{
    [SerializeField] NoiseSO noise;
    [SerializeField] private int size = 2000;

    [BurstCompile]
    public struct NoiseJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<int2> tiles;
        [ReadOnly]
        public NoiseSO.Settings noise;

        [WriteOnly]
        public NativeArray<float> results;

        // runs perlin in parallel
        public void Execute(int index)
        {
            results[index] = NoiseFunctions.Perlin(tiles[index], noise);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        noise.Init(OnValidate, 0);
        OnValidate();
    }

    private void OnValidate()
    {
        // setup job
        NativeArray<int2> tiles = new NativeArray<int2>(size * size, Allocator.TempJob);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tiles[(size * y) + x] = new int2(x, y);

        // submits job to calculate biomes for each tile
        NativeArray<float> results = new NativeArray<float>(tiles.Length, Allocator.TempJob);
        JobHandle job = new NoiseJob
        {
            tiles = tiles,
            noise=noise.settings,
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
    }
}
