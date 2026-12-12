using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

[BurstCompile]
public static class NoiseSpline
{
    // settings for the spline
    [Serializable]
    public struct Settings
    {
        public NoiseJob.Type type;
        public float min;
        public float max;

        [ShowIf("type", NoiseJob.Type.Value)]
        public float value;

        [NonSerialized]
        public BlobArray<int> biomes;
    }

    // struct for return type
    public struct Result
    {
        public NoiseJob.Type type;
        public float value;
        public NativeHashSet<int> biomes;
    }

    // resolves the splines value
    public static Result Resolve(float2 tile, float noise, ref BlobArray<NoiseSpline.Settings> settings)
    {
        for (int i = 0; i < settings.Length; i++)
        {
            if (noise >= settings[i].min && noise <= settings[i].max)
            {
                switch (settings[i].type)
                {
                    case NoiseJob.Type.Noise:
                        return new Result { type = NoiseJob.Type.Noise, value = noise };
                    case NoiseJob.Type.Value:
                        return new Result { type = NoiseJob.Type.Value, value = settings[i].value };
                    case NoiseJob.Type.Biome:
                        NativeHashSet<int> biomes = new(settings[i].biomes.Length, Allocator.TempJob);
                        for (int j = 0; j < settings[i].biomes.Length; j++)
                            biomes.Add(settings[i].biomes[j]);
                        return new Result { type = NoiseJob.Type.Biome, biomes = biomes };
                }
            }
        }

        return new Result { type = NoiseJob.Type.Noise, value=noise };
    }
}
