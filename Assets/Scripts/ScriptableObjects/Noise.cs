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
        public NoiseGenerator.Octave[] octaves;

        [ShowIf("transformSettings.type", NoiseCoordTransform.Type.DomainWarp)]
        public NoisePostProcessing.Settings[] postProcessing;

        [SerializeReference]
        [ShowIf("transformSettings.type", NoiseCoordTransform.Type.DomainWarp)]
        public CoordTransform[] coordinateTransformations;
    }

    [SerializeField] private float scale;
    [SerializeField] private NoiseGenerator.Octave[] octaves;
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
        System.Random random = new(seed);
        BlobBuilder builder = new(Allocator.Temp);
        ref NoiseGenerator.Settings root = ref builder.ConstructRoot<NoiseGenerator.Settings>();

        // load settings
        root.scale = scale;
        CoordTransform settings = new CoordTransform
        {
            octaves=octaves,
            postProcessing=postProcessing,
            coordinateTransformations=coordinateTranformations
        };
        InitSettings(ref root, settings, random, builder);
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
            for (int i = 0; i < transform.coordinateTransformations.Length; i++)
                if (transform.coordinateTransformations[i] == null)
                    transform.coordinateTransformations[i] = new();
            InitCoordTransforms(transform.coordinateTransformations);
        }
    }

    private void InitSettings(ref NoiseGenerator.Settings curr, CoordTransform settings, System.Random random, BlobBuilder builder)
    {
        // init arrays
        BlobBuilderArray<NoiseGenerator.Octave> octavesBlob = builder.Allocate(ref curr.octaves, settings.octaves.Length);
        BlobBuilderArray<NoisePostProcessing.Settings> processesBlob = builder.Allocate(ref curr.postProcessing, settings.postProcessing.Length);
        BlobBuilderArray<NoiseCoordTransform.Settings> transformationsBlob = builder.Allocate(ref curr.coordinateTransformations, settings.coordinateTransformations.Length);

        // fill values
        for (int i = 0; i < settings.postProcessing.Length; i++)
            processesBlob[i] = settings.postProcessing[i];
        for (int i = 0; i < settings.octaves.Length; i++)
        {
            octavesBlob[i].frequency = settings.octaves[i].frequency;
            octavesBlob[i].amplitude = settings.octaves[i].amplitude;
            octavesBlob[i].offset = new(random.Next(-1000, 1000), random.Next(-1000, 1000));
        }

        // recursively init noise settings in transformations
        for (int i = 0; i < settings.coordinateTransformations.Length; i++)
        {
            ref NoiseGenerator.Settings transformationNoise = ref transformationsBlob[i].noise;
            transformationNoise.scale = settings.coordinateTransformations[i].transformSettings.noise.scale;

            if (settings.coordinateTransformations[i].transformSettings.type == NoiseCoordTransform.Type.DomainWarp)
                InitSettings(ref transformationNoise, settings.coordinateTransformations[i], random, builder);
            transformationsBlob[i] = settings.coordinateTransformations[i].transformSettings;
        }
    }
}
