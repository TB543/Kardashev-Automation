using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;

[BurstCompile]
public struct NoiseJob : IJobParallelFor
{
    // all available result types
    [Serializable]
    public enum Type
    {
        Noise,
        Biome,
        Value
    }

    // return value with metadata
    public struct Result
    {
        public Type type;
        public float value;
    }

    [ReadOnly]
    public NativeArray<float2> tiles;
    [ReadOnly]
    public BlobAssetReference<NoiseGenerator.Settings> noise;

    [WriteOnly]
    public NativeArray<Result> results;

    // runs perlin in parallel
    public void Execute(int index)
    {
        results[index] = NoiseGenerator.Perlin(tiles[index], ref noise.Value);
    }
}
