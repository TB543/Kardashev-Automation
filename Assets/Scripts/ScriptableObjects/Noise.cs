using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    public NoiseGenerator.Settings settings;
    public NoiseGenerator.PostProcessing[] postProcessing;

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
        if (settings.octaveOffsets.IsCreated) 
            settings.octaveOffsets.Dispose();
        if (settings.postProcessing.IsCreated)
            settings.postProcessing.Dispose();
    }

    // sets up the octave offset values
    private void RefreshSettings()
    {
        // destroys old octave offsets
        if (settings.octaveOffsets.IsCreated)
            settings.octaveOffsets.Dispose();
        if (settings.postProcessing.IsCreated)
            settings.postProcessing.Dispose();

        // initalizes octave offsets
        System.Random random = new System.Random(seed);
        settings.octaveOffsets = new NativeArray<int2>(settings.octaves, Allocator.Persistent);
        for (int i = 0; i < settings.octaves; i++)
            settings.octaveOffsets[i] = new int2(random.Next(-1000000, 1000000), random.Next(-1000000, 1000000));
        settings.postProcessing = new NativeArray<NoiseGenerator.PostProcessing>(postProcessing.Length, Allocator.Persistent);
        for (int i = 0; i < postProcessing.Length; i++)
            settings.postProcessing[i] = postProcessing[i];
    }
}
