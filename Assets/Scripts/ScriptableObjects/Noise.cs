using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    [Serializable]
    public struct CoordTransform
    {
        public NoiseCoordTransform.Settings transformSettings;
        public NoisePostProcessing.Settings[] postProcessing;
        public CoordTransform[] coordinateTransformations;  // todo fix serialization warning + make editor pretty
    }

    [SerializeField] private NoiseGenerator.Settings noise;
    [SerializeField] private NoisePostProcessing.Settings[] postProcessing;
    [SerializeField] private CoordTransform[] coordinateTranformations;

    private int seed;
    private Action regenerateTerrain;
    private BlobAssetReference<NoiseGenerator.Settings> blob;

    public BlobAssetReference<NoiseGenerator.Settings> Settings => blob;

    // sets the function to regenerate the terrain (called when values are changed in unity editor when debugging)
    public void Init(Action function, int seed)
    {
        regenerateTerrain = function;
        this.seed = seed;
        OnDestroy();
        BlobBuilder builder = new BlobBuilder(Allocator.Temp);
        ref NoiseGenerator.Settings root = ref builder.ConstructRoot<NoiseGenerator.Settings>();
        root.octaves = noise.octaves;
        root.scale = noise.scale;
        root.persistence = noise.persistence;
        root.lacunarity = noise.lacunarity;
        InitSettings(ref root, postProcessing, coordinateTranformations, new System.Random(seed), builder);
        blob = builder.CreateBlobAssetReference<NoiseGenerator.Settings>(Allocator.Persistent);
        builder.Dispose();
    }

    // called when values are updated in editor
    private void OnValidate()
    {
        if (!Application.isPlaying) return;
        Init(regenerateTerrain, seed);
        regenerateTerrain?.Invoke();
    }

    // frees on destroy
    public void OnDestroy()
    {
        if (!Application.isPlaying) return;
        if (blob.IsCreated)
            blob.Dispose();
    }

    private void InitSettings(ref NoiseGenerator.Settings curr, NoisePostProcessing.Settings[] processes, CoordTransform[] transformations, System.Random random, BlobBuilder builder)
    {
        // init arrays
        var octaveOffsets = builder.Allocate(ref curr.octaveOffsets, curr.octaves);
        var postProcessing = builder.Allocate(ref curr.postProcessing, processes.Length);
        var coordinateTransformations = builder.Allocate(ref curr.coordinateTransformations, transformations.Length);

        // fill values
        for (int i = 0; i < curr.octaves; i++)
            octaveOffsets[i] = new int2(random.Next(-1000, 1000), random.Next(-1000, 1000));
        for (int i = 0; i < processes.Length; i++)
            postProcessing[i] = processes[i];

        // recursively init noise settings in transformations
        for (int i = 0; i < transformations.Length; i++)
        {
            ref var transformationNoise = ref coordinateTransformations[i].noise;
            transformationNoise.octaves = transformations[i].transformSettings.noise.octaves;
            transformationNoise.scale = transformations[i].transformSettings.noise.scale;
            transformationNoise.persistence = transformations[i].transformSettings.noise.persistence;
            transformationNoise.lacunarity = transformations[i].transformSettings.noise.lacunarity;

            if (transformations[i].transformSettings.type == NoiseCoordTransform.Type.DomainWarp)
                InitSettings(ref transformationNoise, transformations[i].postProcessing, transformations[i].coordinateTransformations, random, builder);
            coordinateTransformations[i] = transformations[i].transformSettings;
        }
    }
}
