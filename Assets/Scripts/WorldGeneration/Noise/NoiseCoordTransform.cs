using System;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

[BurstCompile]
public static class NoiseCoordTransform
{
    // all avialable functions for coordinate transformations
    public enum Type
    {
        AxisStretch,
        DomainWarp
    }

    // struct to store the coordinate transformation function and parameters
    [Serializable]
    public struct Settings
    {
        public Type type;

        [ShowIf("type", Type.AxisStretch)]
        public float x;
        [ShowIf("type", Type.AxisStretch)]
        public float y;

        [ShowIf("type", Type.DomainWarp)]
        public float warpStrength;
        [ShowIf("type", Type.DomainWarp)]
        [Unpack]
        public NoiseGenerator.Settings noise;
    }

    // applies all coordinate transformations
    public static float2 Transform(float2 coordinate, ref BlobArray<Settings> transformations)
    {
        for (int i = 0; i < transformations.Length; i++)
        {
            switch (transformations[i].type)
            {
                case Type.AxisStretch:
                    coordinate = AxisStretch(coordinate, transformations[i].x, transformations[i].y);
                    break;
                case Type.DomainWarp:
                    coordinate = DomainWarp(coordinate, transformations[i].warpStrength, ref transformations[i].noise);
                    break;
            }
        }
        return coordinate;
    }

    // applies axis streching
    private static float2 AxisStretch(float2 coordinate, float x, float y)
    {
        coordinate.x = coordinate.x * x;
        coordinate.y = coordinate.y * y;
        return coordinate;
    }

    private static float2 DomainWarp(float2 coordinate, float warpStrength, ref NoiseGenerator.Settings noise)
    {
        float warpX = NoiseGenerator.Perlin(coordinate, ref noise).value;
        float warpY = NoiseGenerator.Perlin(coordinate + 100, ref noise).value;
        coordinate.x = coordinate.x + warpX * warpStrength;
        coordinate.y = coordinate.y + warpX * warpStrength;
        return coordinate;
    }
}
