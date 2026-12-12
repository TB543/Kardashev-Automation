using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

[CreateAssetMenu(fileName = "Noise", menuName = "Scriptable Objects/Noise")]
public class Noise : ScriptableObject
{
    // struct for supporting nested noise in coordinate transformations, settings are dynamically calculated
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

    // struct for noise splines that will be dynamically converted into noise settings
    [Serializable]
    public struct Spline
    {
        [Unpack]
        public NoiseSpline.Settings settings;

        [ShowIf("settings.type", NoiseJob.Type.Noise)]
        public Noise noise;

        [ShowIf("settings.type", NoiseJob.Type.Biome)]
        public Biome biome;
    }

    [SerializeField] private float scale;
    [ShowSum("amplitude", "Noise Range")]
    [SerializeField] private NoiseGenerator.Octave[] octaves;
    [SerializeField] private NoisePostProcessing.Settings[] postProcessing;
    [SerializeField] private CoordTransform[] coordinateTranformations;
    [SerializeField] private Spline[] splines;

    private int seed;
    private Action regenerateTerrain;
    private Noise parentNoise;
    private BlobAssetReference<NoiseGenerator.Settings> blob;

    public BlobAssetReference<NoiseGenerator.Settings> Settings => blob;

    // initializes noise class and runtime settings
    public void Init(Action function, int seed)
    {
        BlobBuilder builder = new(Allocator.Temp);
        ref NoiseGenerator.Settings root = ref builder.ConstructRoot<NoiseGenerator.Settings>();
        InitBlob(function, seed, builder, ref root, this);
        blob = builder.CreateBlobAssetReference<NoiseGenerator.Settings>(Allocator.Persistent);
        builder.Dispose();
    }

    // called when values are updated in editor
    private void OnValidate()
    {
        InitEditorTransforms(coordinateTranformations);
        if (!Application.isPlaying) return;
        parentNoise.Init(parentNoise.regenerateTerrain, parentNoise.seed);
        regenerateTerrain?.Invoke();
    }

    // frees on destroy
    public void OnDestroy()
    {
        // frees this object
        if (!Application.isPlaying) return;
        if (blob.IsCreated)
            blob.Dispose();

        // frees references to other objects
        if (splines != null)
            foreach (Spline spline in splines)
                if (spline.noise != null)
                    spline.noise.OnDestroy();
    }

    // creates serialized references for coord transforms as needed
    private void InitEditorTransforms(CoordTransform[] transforms)
    {
        foreach (CoordTransform transform in transforms)
        {
            if (transform.coordinateTransformations == null) continue;
            for (int i = 0; i < transform.coordinateTransformations.Length; i++)
                if (transform.coordinateTransformations[i] == null)
                    transform.coordinateTransformations[i] = new();
            InitEditorTransforms(transform.coordinateTransformations);
        }
    }

    // loads the runtime settings into a blob
    private void InitBlob(Action function, int seed, BlobBuilder builder, ref NoiseGenerator.Settings root, Noise parent)
    {
        // initialize
        parentNoise = parent;
        regenerateTerrain = function;
        this.seed = seed;
        OnDestroy();
        System.Random random = new(seed);

        // load runtime splines
        root.scale = scale;
        if (splines != null)
        {
            BlobBuilderArray<NoiseSpline.Settings> splinesBlob = builder.Allocate(ref root.splines, splines.Length);
            for (int i = 0; i < splines.Length; i++)
            {
                splinesBlob[i] = splines[i].settings;
                if (splines[i].noise != null)
                {
                    splines[i].noise.InitBlob(function, random.Next(), builder, ref splinesBlob[i].noise, parent);
                }
                if (splines[i].biome != null)
                {
                    splines[i].biome.Init(function);
                    splinesBlob[i].biome = splines[i].biome.Id;
                }
            }
        }

        // load recursive structure of coordinate transformations
        CoordTransform settings = new CoordTransform
        {
            octaves = octaves,
            postProcessing = postProcessing,
            coordinateTransformations = coordinateTranformations
        };
        InitNoiseSettings(ref root, settings, random, builder);
    }

    // initializes runtime settings for a noise object
    private void InitNoiseSettings(ref NoiseGenerator.Settings curr, CoordTransform settings, System.Random random, BlobBuilder builder)
    {
        // init arrays
        BlobBuilderArray<NoiseGenerator.Octave> octavesBlob = builder.Allocate(ref curr.octaves, settings.octaves.Length);
        BlobBuilderArray<NoisePostProcessing.Settings> processesBlob = builder.Allocate(ref curr.postProcessing, settings.postProcessing.Length);
        BlobBuilderArray<NoiseCoordTransform.Settings> transformationsBlob = builder.Allocate(ref curr.coordinateTransformations, settings.coordinateTransformations.Length);

        // fill octaves
        float range = 0;
        for (int i = 0; i < settings.octaves.Length; i++)
        {
            octavesBlob[i].frequency = settings.octaves[i].frequency;
            octavesBlob[i].amplitude = settings.octaves[i].amplitude;
            octavesBlob[i].offset = new(random.Next(-1000, 1000), random.Next(-1000, 1000));
            range += octavesBlob[i].amplitude;
        }

        // fill post processes
        for (int i = 0; i < settings.postProcessing.Length; i++)
        {
            processesBlob[i] = settings.postProcessing[i];
            processesBlob[i].range = range;
        }

        // recursively init noise settings in transformations
        for (int i = 0; i < settings.coordinateTransformations.Length; i++)
        {
            ref NoiseGenerator.Settings transformationNoise = ref transformationsBlob[i].noise;
            transformationNoise.scale = settings.coordinateTransformations[i].transformSettings.noise.scale;

            if (settings.coordinateTransformations[i].transformSettings.type == NoiseCoordTransform.Type.DomainWarp)
                InitNoiseSettings(ref transformationNoise, settings.coordinateTransformations[i], random, builder);
            transformationsBlob[i] = settings.coordinateTransformations[i].transformSettings;
        }
    }
}
