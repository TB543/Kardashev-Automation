using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile]
public struct BiomeGenerator : IJobParallelFor
{
    // settings for biome generation
    [Serializable]
    public struct Settings
    {
        [Range(0f, 1f)]
        public float minTemperature;

        [Range(0f, 1f)]
        public float maxTemperature;

        [Range(0f, 1f)]
        public float minHumidity;

        [Range(0f, 1f)]
        public float maxHumidity;

        [Range(0f, 1f)]
        public float minElevation;

        [Range(0f, 1f)]
        public float maxElevation;
    }

    [ReadOnly]
    public NativeArray<int2> tiles;
    [ReadOnly]
    public NoiseGenerator.Settings continentalness;
    [ReadOnly]
    public NoiseGenerator.Settings elevation;
    [ReadOnly]
    public NoiseGenerator.Settings temperature;
    [ReadOnly]
    public NoiseGenerator.Settings humidity;
    [ReadOnly]
    public NativeArray<Settings> biomes;

    [WriteOnly]
    public NativeArray<float> results;

    // finds a biome given the perlin & biome parameters, returns the index of the biome
    public void Execute(int index)
    {
        // get noise values
        float c = NoiseGenerator.Perlin(tiles[index], continentalness);
        float e = NoiseGenerator.Perlin(tiles[index], elevation);
        float t = NoiseGenerator.Perlin(tiles[index], temperature);
        float h = NoiseGenerator.Perlin(tiles[index], humidity);
        t = h = 0;  // todo Nan support

        // matching biome
        for (int i = 0; i < biomes.Length; i++)
        {
            if (t >= biomes[i].minTemperature && t <= biomes[i].maxTemperature && h >= biomes[i].minHumidity &&
                h <= biomes[i].maxHumidity && e >= biomes[i].minElevation && e <= biomes[i].maxElevation)
                results[index] = i;
        }
    }
}
