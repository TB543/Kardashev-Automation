using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class NoiseSO : ScriptableObject
{
    [Serializable]
    public struct Settings
    {
        public int octaves;
        public float scale;
        public float persistence;
        public float lacunarity;

        [NonSerialized]
        public NativeArray<int2> octaveOffsets;
    }

    public Settings settings;

    private int seed;
    private Action regenerateTerrain;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init(Action function, int seed)
    {
        regenerateTerrain = function;
        this.seed = seed;
        SetOctaveOffsets();
    }

    // called when values are updated in editor
    private void OnValidate()
    {
        SetOctaveOffsets();
        regenerateTerrain?.Invoke();
    }

    // frees on destroy
    private void OnDestroy()
    {
        if (settings.octaveOffsets.IsCreated)
            settings.octaveOffsets.Dispose();
    }

    // sets up the octave offset values
    private void SetOctaveOffsets()
    {
        // destroys old octave offsets
        if (settings.octaveOffsets.IsCreated)
            settings.octaveOffsets.Dispose();

        // initalizes octave offsets
        System.Random random = new System.Random(seed);
        settings.octaveOffsets = new NativeArray<int2>(settings.octaves, Allocator.Persistent);
        for (int i = 0; i < settings.octaves; i++)
            settings.octaveOffsets[i] = new int2(random.Next(-1000000, 1000000), random.Next(-1000000, 1000000));
    }
}
