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
        NoiseSpline.Result result = new NoiseSpline.Result { };
        NoiseSpline.Result curr;
        for (int i = 0; i < noises.Length; i++)
        {
            // gets first value
            curr = NoiseGenerator.Perlin(tiles[index], ref noises[i].Value);
            if (i == 0)
            {
                result.type = curr.type;
                result.biomes = curr.biomes;
            }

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
                    if (i != 0)
                        result.biomes = Intersect(result.biomes, curr.biomes);
                    continue;
            }
        }

        // sets first biome to the result value
        if (result.biomes.IsCreated)
        {
            NativeArray<int> biomes = result.biomes.ToNativeArray(Allocator.Temp);
            biomes.Sort();
            result.value = biomes.Length > 0 ? biomes[0] : -1;
            biomes.Dispose();
        }
        results[index] = new Result { type = result.type, value = result.value };
        if (result.biomes.IsCreated)
            result.biomes.Dispose();
    }

    // gets the intersection between 2 sets. disposes original sets
    private NativeHashSet<int> Intersect(NativeHashSet<int> a, NativeHashSet<int> b)
    {
        // ensures sets exist
        if (!a.IsCreated) a = new(0, Allocator.Temp);
        if (!b.IsCreated) b = new(0, Allocator.Temp);
        if (a.Count < b.Count) (a, b) = (b, a);
        NativeHashSet<int> interset = new(a.Count, Allocator.Temp);

        // gets intersect
        foreach (int val in a)
            if (b.Contains(val))
                interset.Add(val);

        // free and return
        a.Dispose();
        b.Dispose();
        return interset;
    }
}
