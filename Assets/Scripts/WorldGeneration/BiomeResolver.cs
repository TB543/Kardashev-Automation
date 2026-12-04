using System;
using UnityEngine;

public class BiomeResolver
{
    private Biome[] biomes;
    private int seed;

    // creates the biome resolver
    public BiomeResolver(Biome[] biomes, int seed)
    {
        this.biomes = biomes;
        this.seed = seed;
    }

    // gets the biome for a given tile
    public Biome GetBiome(Vector2Int tile)
    {
        // get noise values
        float elevation = GetNoise(tile, 4, 200, (float)0.5, 2, seed);
        float temperature = 0;
        float humidity = 0;

        // mathcing biome
        foreach (Biome biome in biomes)
        {
            if (temperature >= biome.minTemperature && temperature <= biome.maxTemperature && humidity >= biome.minHumidity && 
                humidity <= biome.maxHumidity && elevation >= biome.minElevation && elevation <= biome.maxElevation)
            {
                return biome;
            }
        }
        return null;
    }

    // perlin noise generator
    private float GetNoise(Vector2Int tile, int octaves, float scale, float persistence, float lacunarity, int seed)
    {
        System.Random random = new System.Random(seed);
        float amplitude = 1f;
        float frequency = 1f;
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (tile.x / scale) * frequency + random.Next(-100000, 100000);
            float sampleY = (tile.y / scale) * frequency + random.Next(-100000, 100000);

            // Remap from [0, 1] to [-1, 1] for better octave blending
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2f - 1f;
            noiseHeight += perlinValue * amplitude;

            maxPossibleHeight += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        // Normalize back to [0, 1]
        return Mathf.InverseLerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
    }
}
