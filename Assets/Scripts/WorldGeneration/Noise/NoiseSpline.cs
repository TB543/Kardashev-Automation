using System;
using Unity.Burst;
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
        public NoiseGenerator.Settings noise;
        [NonSerialized]
        public int biome;
    }

    // resolves the splines value
    public static NoiseJob.Result Resolve(float2 tile, float noise, ref BlobArray<NoiseSpline.Settings> settings)
    {
        for (int i = 0; i < settings.Length; i++)
        {
            if (noise >= settings[i].min && noise <= settings[i].max)
            {
                switch (settings[i].type)
                {
                    case NoiseJob.Type.Noise:
                        return NoiseGenerator.Perlin(tile, ref settings[i].noise);
                    case NoiseJob.Type.Biome:
                        return new NoiseJob.Result { type = NoiseJob.Type.Biome, value = settings[i].biome };
                    case NoiseJob.Type.Value:
                        return new NoiseJob.Result { type = NoiseJob.Type.Value, value = settings[i].value };
                }
            }
        }

        return new NoiseJob.Result { type = NoiseJob.Type.Noise, value=noise };
    }
}
