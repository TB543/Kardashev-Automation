using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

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
        [NonSerialized]
        public NativeArray<CoordinateTransformation> coordinateTransformations;
    }

    // all avialable functions for coordinate transformations
    [Serializable]
    public enum CoordinateTransformationType
    {
        AxisStretch,
        DomainWarp
    }

    // struct to store the coordinate transformation function and parameters
    [Serializable]
    public struct CoordinateTransformation
    {
        public CoordinateTransformationType type;

        [ShowIf("type", CoordinateTransformationType.AxisStretch)]
        public float x;
        [ShowIf("type", CoordinateTransformationType.AxisStretch)]
        public float y;
    }

    // all the available functions for post processing
    [Serializable]
    public enum PostProcessingType
    {
        Contrast,
        Terrace,
        Ridge,
        Threshold
    }

    // struct to store the post processing function and parameters
    [Serializable]
    public struct PostProcessing
    {
        public PostProcessingType type;

        [ShowIf("type", PostProcessingType.Contrast)]
        public float contrast;

        [ShowIf("type", PostProcessingType.Terrace)]
        public int steps;

        [ShowIf("type", PostProcessingType.Threshold)]
        [Range(0f, 1f)]
        public float threshold;
    }

    // perlin noise generator
    public static float Perlin(float2 tile, Settings settings)
    {
        // base values
        float amplitude = 1f;
        float frequency = 1f;
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;
        float2 coordinate = CoordinateTransform(tile / settings.scale, settings.coordinateTransformations);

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
        return PostProcess(noiseHeight, settings.postProcessing);
    }

    // applies all coordinate transformations
    private static float2 CoordinateTransform(float2 coordinate, NativeArray<CoordinateTransformation> transformations)
    {
        foreach (CoordinateTransformation transformation in transformations)
        {
            switch (transformation.type)
            {
                case CoordinateTransformationType.AxisStretch:
                    coordinate = AxisStretch(coordinate, transformation.x, transformation.y);
                    break;
                case CoordinateTransformationType.DomainWarp:
                    break;
            }
        }
        return coordinate;
    }

    // applies all post processing
    private static float PostProcess(float noise, NativeArray<PostProcessing> processes)
    {
        foreach (PostProcessing postProcessing in processes)
        {
            switch (postProcessing.type)
            {
                case PostProcessingType.Contrast:
                    noise = Contrast(noise, postProcessing.contrast);
                    break;
                case PostProcessingType.Terrace:
                    noise = Terrace(noise, postProcessing.steps);
                    break;
                case PostProcessingType.Ridge:
                    noise = Ridge(noise);
                    break;
                case PostProcessingType.Threshold:
                    noise = Threshold(noise, postProcessing.threshold);
                    break;
            }
        }
        return noise;
    }

    // applies axis streching
    private static float2 AxisStretch(float2 coordinate, float x, float y)
    {
        coordinate.x = coordinate.x * x;
        coordinate.y = coordinate.y * y;
        return coordinate;
    }

    private static float2 DomainWarp(float2 coordinate, Settings noiseSettings)
    {
        float warpX = Perlin(coordinate, noiseSettings);
        return coordinate;
    }

    // applies contrast to noise
    private static float Contrast(float noise, float contrast)
    {
        return math.clamp((noise - 0.5f) * contrast + 0.5f, 0f, 1f);
    }

    // applies terracing
    private static float Terrace(float noise, int steps)
    {
        return math.round(noise * steps) / steps;
    }

    // applies ridging
    private static float Ridge(float noise)
    {
        return 2f * (0.5f - math.abs(0.5f - noise));
    }

    // applies threshold
    private static float Threshold(float noise, float threshold)
    {
        return noise >= threshold ? 1f : 0f;
    }
}
