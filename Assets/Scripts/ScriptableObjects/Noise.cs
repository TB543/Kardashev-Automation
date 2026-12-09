using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    public NoiseGenerator.Settings baseSettings;
    public NoiseGenerator.PostProcessing[] postProcessing;
    public NoiseGenerator.CoordinateTransformation[] coordinateTranformations;

    private int seed;
    private Action regenerateTerrain;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init(Action function, int seed)
    {
        regenerateTerrain = function;
        this.seed = seed;
        RefreshSettings();
    }

    // called when values are updated in editor
    private void OnValidate()
    {
        if (!Application.isPlaying) return;
        RefreshSettings();
        regenerateTerrain?.Invoke();
    }

    // frees on destroy
    public void OnDestroy()
    {
        if (!Application.isPlaying) return;
        if (baseSettings.octaveOffsets.IsCreated) 
            baseSettings.octaveOffsets.Dispose();
        if (baseSettings.postProcessing.IsCreated)
            baseSettings.postProcessing.Dispose();
        if (baseSettings.coordinateTransformations.IsCreated)
            baseSettings.coordinateTransformations.Dispose();
    }

    // sets up the octave offset values
    private void RefreshSettings()
    {
        // destroys old arrays
        if (baseSettings.octaveOffsets.IsCreated)
            baseSettings.octaveOffsets.Dispose();
        if (baseSettings.postProcessing.IsCreated)
            baseSettings.postProcessing.Dispose();
        if (baseSettings.coordinateTransformations.IsCreated)
            baseSettings.coordinateTransformations.Dispose();

        // initalizes arrays
        System.Random random = new System.Random(seed);
        baseSettings.octaveOffsets = new NativeArray<int2>(baseSettings.octaves, Allocator.Persistent);
        for (int i = 0; i < baseSettings.octaves; i++)
            baseSettings.octaveOffsets[i] = new int2(random.Next(-1000, 1000), random.Next(-1000, 1000));
        baseSettings.postProcessing = new NativeArray<NoiseGenerator.PostProcessing>(postProcessing.Length, Allocator.Persistent);
        for (int i = 0; i < postProcessing.Length; i++)
            baseSettings.postProcessing[i] = postProcessing[i];
        baseSettings.coordinateTransformations = new NativeArray<NoiseGenerator.CoordinateTransformation>(coordinateTranformations.Length, Allocator.Persistent);
        for (int i = 0; i < coordinateTranformations.Length; i++)
            baseSettings.coordinateTransformations[i] = coordinateTranformations[i];
    }
}
