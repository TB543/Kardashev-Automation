using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile]
public struct BiomeResolver : IJobParallelFor
{
    public enum DebugReturnType
    {
        NoDebug,
        ElevationNoise,
        TemperatureNoise,
        HumidityNoise
    }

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
    [ReadOnly]
    public DebugReturnType returnType;

    [WriteOnly]
    public NativeArray<float> results;

    // finds a biome given the perlin & biome parameters, returns the index of the biome
    public void Execute(int index)
    {
        // get noise values
        float e = GetNoise(tiles[index], elevation);
        float t = GetNoise(tiles[index], temperature);
        float h = GetNoise(tiles[index], humidity);
        t = h = 0;  // todo Nan support

        // handles debug return types
        switch (returnType)
        {
            case DebugReturnType.ElevationNoise:
                results[index] = e;
                return;
            case DebugReturnType.TemperatureNoise:
                results[index] = t;
                return;
            case DebugReturnType.HumidityNoise:
                results[index] = h;
                return;
        }

        // matching biome
        for (int i = 0; i < biomes.Length; i++)
        {
            if (t >= biomes[i].minTemperature && t <= biomes[i].maxTemperature && h >= biomes[i].minHumidity &&
                h <= biomes[i].maxHumidity && e >= biomes[i].minElevation && e <= biomes[i].maxElevation)
                results[index] = i;
        }
    }

    // perlin noise generator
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
            float perlinValue = noise.snoise(new float2(sampleX, sampleY));
            noiseHeight += perlinValue * amplitude;

            maxPossibleHeight += amplitude;
            amplitude *= settings.persistence;
            frequency *= settings.lacunarity;
        }

        // Normalize back to [0, 1]
        return math.unlerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
    }
}
