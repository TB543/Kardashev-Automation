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
        Value,
        Multiple
    }

    // return value with metadata
    public struct Result
    {
        public Type type;
        public float value;
        public ulong biomes;
    }

    [ReadOnly]
    public NativeArray<float2> tiles;
    [ReadOnly]
    public NativeArray<BlobAssetReference<NoiseGenerator.Settings>> noises;

    [WriteOnly]
    public NativeArray<Result> results;

    // runs perlin in parallel
    public void Execute(int index)
    {
        Result result = new Result { };
        Result curr;
        for (int i = 0; i < noises.Length; i++)
        {
            // gets first value
            curr = NoiseGenerator.Perlin(tiles[index], ref noises[i].Value);
            if (i == 0)
                result = curr;

            // adds value to results based on return type
            if (result.type != curr.type)
                result.type = Type.Multiple;
            switch (curr.type)
            {
                case Type.Noise:
                    result.value += curr.value;
                    continue;
                case Type.Value:
                    result.value += curr.value;
                    continue;
                case Type.Biome:
                    result.biomes &= curr.biomes;
                    continue;
            }
        }
        results[index] = result;
    }
}
