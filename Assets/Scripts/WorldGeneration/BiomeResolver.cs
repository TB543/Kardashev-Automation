using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

[BurstCompile]
public struct BiomeResolver : IJobParallelFor
{
    [ReadOnly]
    public NativeArray<int2> tiles;
    [ReadOnly]
    public NoiseSO.Settings continentalness;
    [ReadOnly]
    public NoiseSO.Settings elevation;
    [ReadOnly]
    public NoiseSO.Settings temperature;
    [ReadOnly]
    public NoiseSO.Settings humidity;
    [ReadOnly]
    public NativeArray<BiomeSO.Settings> biomes;

    [WriteOnly]
    public NativeArray<float> results;

    // finds a biome given the perlin & biome parameters, returns the index of the biome
    public void Execute(int index)
    {
        // get noise values
        float c = NoiseFunctions.Perlin(tiles[index], continentalness);
        float e = NoiseFunctions.Perlin(tiles[index], elevation);
        float t = NoiseFunctions.Perlin(tiles[index], temperature);
        float h = NoiseFunctions.Perlin(tiles[index], humidity);
        t = h = 0;  // todo Nan support

        // matching biome
        for (int i = 0; i < biomes.Length; i++)
        {
            if (t >= biomes[i].minTemperature && t <= biomes[i].maxTemperature && h >= biomes[i].minHumidity &&
                h <= biomes[i].maxHumidity && e >= biomes[i].minElevation && e <= biomes[i].maxElevation)
                results[index] = i;
        }
    }
}
