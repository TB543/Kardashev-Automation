using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    [Serializable]
    public class CoordTransform
    {
        [Unpack]
        public NoiseCoordTransform.Settings transformSettings;

        [ShowIf("transformSettings.type", NoiseCoordTransform.Type.DomainWarp)]
        public NoisePostProcessing.Settings[] postProcessing;

        [SerializeReference]
        [ShowIf("transformSettings.type", NoiseCoordTransform.Type.DomainWarp)]
        public CoordTransform[] coordinateTransformations;

        [NonSerialized]
        public int arraySize;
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
        // initialize
        regenerateTerrain = function;
        this.seed = seed;
        OnDestroy();
        BlobBuilder builder = new(Allocator.Temp);
        ref NoiseGenerator.Settings root = ref builder.ConstructRoot<NoiseGenerator.Settings>();

        // load settings
        root.octaves = noise.octaves;
        root.scale = noise.scale;
        root.persistence = noise.persistence;
        root.lacunarity = noise.lacunarity;
        InitSettings(ref root, postProcessing, coordinateTranformations, new(seed), builder);
        blob = builder.CreateBlobAssetReference<NoiseGenerator.Settings>(Allocator.Persistent);
        builder.Dispose();
    }

    // called when values are updated in editor
    private void OnValidate()
    {
        InitCoordTransforms(coordinateTranformations);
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

    // creates serialized references for coord transforms as needed
    private void InitCoordTransforms(CoordTransform[] transforms)
    {
        foreach (CoordTransform transform in transforms)
        {
            if (transform.coordinateTransformations == null) continue;
            for (int i = transform.arraySize; i < transform.coordinateTransformations.Length; i++)
                transform.coordinateTransformations[i] = new();
            transform.arraySize = transform.coordinateTransformations.Length;
            InitCoordTransforms(transform.coordinateTransformations);
        }
    }

    private void InitSettings(ref NoiseGenerator.Settings curr, NoisePostProcessing.Settings[] processes, CoordTransform[] transformations, System.Random random, BlobBuilder builder)
    {
        // init arrays
        var octaveOffsets = builder.Allocate(ref curr.octaveOffsets, curr.octaves);
        var postProcessing = builder.Allocate(ref curr.postProcessing, processes.Length);
        var coordinateTransformations = builder.Allocate(ref curr.coordinateTransformations, transformations.Length);

        // fill values
        for (int i = 0; i < curr.octaves; i++)
            octaveOffsets[i] = new(random.Next(-1000, 1000), random.Next(-1000, 1000));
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
