using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;

[BurstCompile]
public static class NoiseGenerator
{
    // parameters for noise generation
    [Serializable]
    public struct Settings
    {
        public int octaves;
        public float scale;
        public float persistence;
        public float lacunarity;

        [NonSerialized]
        public NativeArray<int2> octaveOffsets;
        [NonSerialized]
        public NativeArray<PostProcessing> postProcessing;
    }

    // all the available functions for post processing
    [Serializable]
    public enum PostProcessingType
    {
        Contrast,
    }

    // struct to store the post processing function and parameters
    [Serializable]
    public struct PostProcessing
    {
        public PostProcessingType type;

        [ShowIf("type", PostProcessingType.Contrast)]
        public float contrast;
    }

    // perlin noise generator
    public static float Perlin(int2 tile, Settings settings)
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

        // Normalize back to [0, 1] and apply post processing
        noiseHeight = math.unlerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
        foreach (PostProcessing postProcessing in settings.postProcessing)
        {
            switch (postProcessing.type)
            {
                case PostProcessingType.Contrast:
                    noiseHeight = Contrast(noiseHeight, postProcessing);
                    break;
            }
        }
        return noiseHeight;
    }

    // applies contrast to noise
    private static float Contrast(float noise, PostProcessing parameters)
    {
        return math.clamp((noise - 0.5f) * parameters.contrast + 0.5f, 0f, 1f);
    }
}
