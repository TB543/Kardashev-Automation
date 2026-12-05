using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile]
public struct BiomeResolver : IJobParallelFor
{
    [ReadOnly]
    public NativeArray<int2> tiles;
    [ReadOnly]
    public Noise.Settings elevation;
    [ReadOnly]
    public Noise.Settings temperature;
    [ReadOnly]
    public Noise.Settings humidity;
    [ReadOnly]
    public NativeArray<Biome.Settings> biomes;
    
    [WriteOnly]
    public NativeArray<int> results;

    public void Execute(int index)
    {
        // get noise values
        float e = GetNoise(tiles[index], elevation);
        float t = GetNoise(tiles[index], temperature);
        float h = GetNoise(tiles[index], humidity);

        // matching biome
        for (int i = 0; i < biomes.Length; i++)
        {
            if (t >= biomes[i].minTemperature && t <= biomes[i].maxTemperature && h >= biomes[i].minHumidity &&
                h <= biomes[i].maxHumidity && e >= biomes[i].minElevation && e <= biomes[i].maxElevation)
                results[index] = i;
        }
    }

    private float GetNoise(int2 tile, Noise.Settings settings)
    {
        float amplitude = 1f;
        float frequency = 1f;
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;
        float baseX = tile.x / settings.scale;
        float baseY = tile.y / settings.scale;

        for (int i = 0; i < settings.octaves; i++)
        {
            int2 offset = settings.octaveOffsets[i];
            float sampleX = baseX * frequency + offset.x;
            float sampleY = baseY * frequency + offset.y;

            // Remap from [0, 1] to [-1, 1] for better octave blending
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2f - 1f;
            noiseHeight += perlinValue * amplitude;

            maxPossibleHeight += amplitude;
            amplitude *= settings.persistence;
            frequency *= settings.lacunarity;
        }

        // Normalize back to [0, 1]
        return Mathf.InverseLerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
    }
}
