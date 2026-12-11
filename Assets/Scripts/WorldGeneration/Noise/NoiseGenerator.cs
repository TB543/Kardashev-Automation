using System;
using Unity.Burst;
using Unity.Mathematics;
using Unity.Entities;

[BurstCompile]
public static class NoiseGenerator
{
    // settings for an individual octave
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
    }

    // perlin noise generator
    public static float Perlin(float2 tile, ref Settings settings)
    {
        // base values
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;
        float2 coordinate = NoiseCoordTransform.Transform(tile / settings.scale, ref settings.coordinateTransformations);

        // calculates base noise
        for (int i = 0; i < settings.octaves.Length; i++)
        {
            Octave octave = settings.octaves[i];
            noiseHeight += noise.cnoise(coordinate * octave.frequency + octave.offset) * octave.amplitude;
            maxPossibleHeight += octave.amplitude;
        }

        // Normalize back to [0, 1] and apply post processing
        noiseHeight = math.unlerp(-maxPossibleHeight, maxPossibleHeight, noiseHeight);
        return NoisePostProcessing.Process(noiseHeight, ref settings.postProcessing);
    }
}
