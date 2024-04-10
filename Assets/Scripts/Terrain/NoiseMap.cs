using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class NoiseMap
{

	public static Dictionary<Vector2, float> GenerateNoise(int mapWidth, int mapHeight, Dictionary<Vector2, int> positions, float scale, int seed, int octaves, float persistance, float lacunarity) {

		Dictionary<Vector2, float> nosieDictionary = new Dictionary<Vector2, float>();

		System.Random prng = new System.Random (seed);
		Vector2[] octaveOffsets = new Vector2[octaves];
		for (int i = 0; i < octaves; i++) {
			float offsetX = prng.Next (-100000, 100000);
			float offsetY = prng.Next (-100000, 100000);
			octaveOffsets [i] = new Vector2 (offsetX, offsetY);
		}

		// Clamp the values
		if (scale <= 0) {
			scale = 0.0001f;
		}

		float maxNoiseHeight = float.MinValue;
		float minNoiseHeight = float.MaxValue;

		foreach (var pair in positions)
		{
			float amplitude = 1;
			float frequency = 1;
			float noiseHeight = 0;

			for (int i = 0; i < octaves; i++) {
				float sampleX = pair.Key.x / scale * frequency + octaveOffsets[i].x;
				float sampleY = pair.Key.y / scale * frequency + octaveOffsets[i].y;

				float perlinValue = Mathf.PerlinNoise (sampleX, sampleY) * 2 - 1;
				noiseHeight += perlinValue * amplitude;

				amplitude *= persistance;
				frequency *= lacunarity;
			}

			if (noiseHeight > maxNoiseHeight) 
			{
				maxNoiseHeight = noiseHeight;
			} 
			else if (noiseHeight < minNoiseHeight) 
			{
				minNoiseHeight = noiseHeight;
			}

			nosieDictionary.Add(new Vector2(pair.Key.x, pair.Key.y), noiseHeight);
		}

		// Normalize the values
		foreach (var pair in positions)
		{
			nosieDictionary[pair.Key] = Mathf.InverseLerp(minNoiseHeight, maxNoiseHeight, nosieDictionary[pair.Key]);
		}

		return nosieDictionary;
	}

}
