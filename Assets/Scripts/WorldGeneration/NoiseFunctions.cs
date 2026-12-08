using Unity.Burst;
using Unity.Mathematics;

[BurstCompile]
public static class NoiseFunctions
{
    // perlin noise generator
    public static float Perlin(int2 tile, NoiseSO.Settings settings)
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

            float perlinValue = noise.cnoise(new float2(sampleX, sampleY));
            noiseHeight += perlinValue * amplitude;

            maxPossibleHeight += amplitude;
            amplitude *= settings.persistence;
            frequency *= settings.lacunarity;
        }

        // Normalize back to [0, 1]
        return math.unlerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
    }
}
