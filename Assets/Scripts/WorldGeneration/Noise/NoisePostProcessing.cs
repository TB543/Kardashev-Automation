using System;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile]
public static class NoisePostProcessing
{
    // all the available functions for post processing
    public enum Type
    {
        Contrast,
        Terrace,
        Ridge,
        Threshold,
        Redistribute,
        Remap
    }

    // struct to store the post processing function and parameters
    [Serializable]
    public struct Settings
    {
        public Type type;

        [ShowIf("type", Type.Contrast)]
        public float contrast;

        [ShowIf("type", Type.Terrace)]
        public int steps;

        [ShowIf("type", Type.Threshold)]
        public float threshold;

        [ShowIf("type", Type.Redistribute)]
        public float power;

        [NonSerialized]
        public float range;
    }

    // applies all post processing
    public static float Process(float noise, ref BlobArray<Settings> processes)
    {
        for (int i = 0; i< processes.Length; i++)
        {
            switch (processes[i].type)
            {
                case Type.Contrast:
                    noise = Contrast(noise, processes[i].contrast);
                    break;
                case Type.Terrace:
                    noise = Terrace(noise, processes[i].steps);
                    break;
                case Type.Ridge:
                    noise = Ridge(noise);
                    break;
                case Type.Threshold:
                    noise = Threshold(noise, processes[i].threshold);
                    break;
                case Type.Redistribute:
                    noise = Redistribute(noise, processes[i].power);
                    break;
                case Type.Remap:
                    noise = Remap(noise, processes[i].range);
                    break;
            }
        }
        return noise;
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
        return noise >= threshold ? noise : 0f;
    }

    // applies redistribution
    private static float Redistribute(float noise, float power)
    {
        return math.pow(noise, power);
    }

    // remap to [0, 1]
    private static float Remap(float noise, float range)
    {
        return math.unlerp(-range, range, noise);
    }
}
