using UnityEngine;

public class BiomeResolver
{
    private Biome[] biomes;
    private Noise elevationParams;
    private Noise temperatureParams;
    private Noise humidityParams;

    // creates the biome resolver
    public BiomeResolver(Biome[] biomes, Noise elevation, Noise temperature, Noise humidity, int seed)
    {
        this.biomes = biomes;
        elevationParams = elevation;
        temperatureParams = temperature;
        humidityParams = humidity;
        elevationParams.SetOctaveOffsets(seed);
        temperatureParams.SetOctaveOffsets(seed + 1);
        humidityParams.SetOctaveOffsets(seed + 2);
    }

    // gets the biome for a given tile
    public Sprite GetBiomeTile(Vector2Int tile)
    {
        // get noise values
        float elevation = GetNoise(tile, elevationParams);
        float temperature = GetNoise(tile, temperatureParams);
        float humidity = GetNoise(tile, humidityParams);

        // mathcing biome
        foreach (Biome biome in biomes)
        {
            if (temperature >= biome.minTemperature && temperature <= biome.maxTemperature && humidity >= biome.minHumidity && 
                humidity <= biome.maxHumidity && elevation >= biome.minElevation && elevation <= biome.maxElevation)
                return biome.GetTile();
        }
        return null;
    }

    // perlin noise generator
    private float GetNoise(Vector2Int tile, Noise parameters)
    {
        float amplitude = 1f;
        float frequency = 1f;
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;

        for (int i = 0; i < parameters.octaves; i++)
        {
            float sampleX = (tile.x / parameters.scale) * frequency + parameters.GetOctaveOffset(i).x;
            float sampleY = (tile.y / parameters.scale) * frequency + parameters.GetOctaveOffset(i).y;

            // Remap from [0, 1] to [-1, 1] for better octave blending
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2f - 1f;
            noiseHeight += perlinValue * amplitude;

            maxPossibleHeight += amplitude;
            amplitude *= parameters.persistence;
            frequency *= parameters.lacunarity;
        }

        // Normalize back to [0, 1]
        return Mathf.InverseLerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
    }
}
