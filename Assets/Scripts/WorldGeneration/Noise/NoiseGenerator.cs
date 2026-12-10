using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Entities;

[BurstCompile]
public static class NoiseGenerator
{
    // full parameters for noise generation dynamically generated at runtime
    [Serializable]
    public struct Settings
    {
        public int octaves;
        public float scale;
        public float persistence;
        public float lacunarity;

        [NonSerialized]
        public BlobArray<int2> octaveOffsets;
        [NonSerialized]
        public BlobArray<NoisePostProcessing.Settings> postProcessing;
        [NonSerialized]
        public BlobArray<NoiseCoordTransform.Settings> coordinateTransformations;
    }

    // perlin noise generator
    public static float Perlin(float2 tile, ref Settings settings)
    {
        // base values
        float amplitude = 1f;
        float frequency = 1f;
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;
        float2 coordinate = NoiseCoordTransform.Transform(tile / settings.scale, ref settings.coordinateTransformations);

        // calculates base noise
        for (int i = 0; i < settings.octaves; i++)
        {
            int2 offset = settings.octaveOffsets[i];
            float sampleX = coordinate.x * frequency + offset.x;
            float sampleY = coordinate.y * frequency + offset.y;

            float perlinValue = noise.cnoise(new float2(sampleX, sampleY));
            noiseHeight += perlinValue * amplitude;

            maxPossibleHeight += amplitude;
            amplitude *= settings.persistence;
            frequency *= settings.lacunarity;
        }

        // Normalize back to [0, 1] and apply post processing
        noiseHeight = math.unlerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
        return NoisePostProcessing.Process(noiseHeight, ref settings.postProcessing);
    }
}
