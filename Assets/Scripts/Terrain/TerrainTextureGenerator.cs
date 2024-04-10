using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainTextureGenerator : MonoBehaviour
{

	public static Texture2D GenerateTexture(Dictionary<Vector2, float> heights, Dictionary<Vector2, int> positions, TerrainType[] regions, int width, int depth) 
    {

		Color[] colorMap = new Color[width * depth];

        foreach (var pair in positions)
        {
            int index = pair.Value;
            Vector2 key = pair.Key;

            float currentHeight = heights[key];

            for(int i = 0; i < regions.Length; i++)
            {
                if (currentHeight <= regions [i].height) {
					colorMap [index] = regions [i].color;
					break;
				}
                //colorMap[index] = Color.Lerp (regions[0].color, Color.white, heights[key]);
            }
        }

        // Create texture and apply colormap of pixels
		Texture2D texture = new Texture2D (width, depth);
		texture.filterMode = FilterMode.Point;
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.SetPixels(colorMap);
		texture.Apply ();

		return texture;
	}

}
