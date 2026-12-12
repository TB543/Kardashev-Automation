using System;
using Unity.Burst;
using Unity.Mathematics;
using Unity.Entities;

[BurstCompile]
public static class NoiseGenerator
{
    // settings for an individual octaves
    [Serializable]
    public struct Octave
    {
        public float frequency;
        public float amplitude;

        [NonSerialized]
        public int2 offset;
    }

    // full parameters for noise generation dynamically generated at runtime
    [Serializable]
    public struct Settings
    {
        public float scale;

        [NonSerialized]
        public BlobArray<Octave> octaves;
        [NonSerialized]
        public BlobArray<NoisePostProcessing.Settings> postProcessing;
        [NonSerialized]
        public BlobArray<NoiseCoordTransform.Settings> coordinateTransformations;
        [NonSerialized]
        public BlobArray<NoiseSpline.Settings> splines;
    }

    // perlin noise generator
    public static NoiseJob.Result Perlin(float2 tile, ref Settings settings)
    {
        // base values
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;
        float2 coordinate = NoiseCoordTransform.Transform(tile / settings.scale, ref settings.coordinateTransformations);

        // calculates base noise
        for (int i = 0; i < settings.octaves.Length; i++)
        {
            //if (settings.octaves.Length == 2 && settings.octaves[0].frequency == 0) return new NoiseSpline.Result{ type = NoiseSpline.Type.Biome, value = 1 };
            Octave octave = settings.octaves[i];
            noiseHeight += noise.cnoise(coordinate * octave.frequency + octave.offset) * octave.amplitude;
            maxPossibleHeight += octave.amplitude;
        }

        noiseHeight = NoisePostProcessing.Process(noiseHeight, ref settings.postProcessing);
        return NoiseSpline.Resolve(tile, noiseHeight, ref settings.splines);
    }
}
