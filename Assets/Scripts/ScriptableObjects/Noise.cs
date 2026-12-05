using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    public int octaves;
    public float scale;
    public float persistence;
    public float lacunarity;

    private int seed;
    private Action regenerateTerrain;
    private Vector2[] octaveOffsets;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void SetRegenerateTerrainFunction(Action function)
    {
        regenerateTerrain = function;
    }

    // called when values are updated in editor
    public void OnValidate()
    {
        regenerateTerrain?.Invoke();
        SetOctaveOffsets(seed);
    }

    // sets up the octave offset values
    public void SetOctaveOffsets(int seed)
    {
        this.seed = seed;
        System.Random random = new System.Random(seed);
        octaveOffsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++)
            octaveOffsets[i] = new Vector2(random.Next(-1000000, 1000000), random.Next(-1000000, 1000000));
    }

    // gets an octave offset
    public Vector2 GetOctaveOffset(int index)
    {
        return octaveOffsets[index];
    }
}
