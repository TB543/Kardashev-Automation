using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    public NoiseGenerator.Settings baseSettings;
    public NoiseGenerator.Modifiers[] modifiers;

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
        if (baseSettings.modifiers.IsCreated)
            baseSettings.modifiers.Dispose();
    }

    // sets up the octave offset values
    private void RefreshSettings()
    {
        // destroys old octave offsets
        if (baseSettings.octaveOffsets.IsCreated)
            baseSettings.octaveOffsets.Dispose();
        if (baseSettings.modifiers.IsCreated)
            baseSettings.modifiers.Dispose();

        // initalizes octave offsets
        System.Random random = new System.Random(seed);
        baseSettings.octaveOffsets = new NativeArray<int2>(baseSettings.octaves, Allocator.Persistent);
        for (int i = 0; i < baseSettings.octaves; i++)
            baseSettings.octaveOffsets[i] = new int2(random.Next(-1000, 1000), random.Next(-1000, 1000));
        baseSettings.modifiers = new NativeArray<NoiseGenerator.Modifiers>(modifiers.Length, Allocator.Persistent);
        for (int i = 0; i < modifiers.Length; i++)
            baseSettings.modifiers[i] = modifiers[i];
    }
}
