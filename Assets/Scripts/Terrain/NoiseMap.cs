using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class NoiseMap
{

	public static Dictionary<Vector2, float> GenerateNoise(int mapWidth, int mapHeight, Dictionary<Vector2, int> positions, float scale) {

		Dictionary<Vector2, float> nosieDictionary = new Dictionary<Vector2, float>();

		if (scale <= 0) {
			scale = 0.0001f;
		}

		foreach (var pair in positions)
		{
			float sampleX = pair.Key.x / scale;
			float sampleY = pair.Key.y / scale;

			float perlinValue = Mathf.PerlinNoise (sampleX, sampleY);
			nosieDictionary.Add(new Vector2(pair.Key.x, pair.Key.y), perlinValue);
		}

		return nosieDictionary;
	}

}
