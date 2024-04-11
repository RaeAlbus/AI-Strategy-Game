using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TerrainMeshGeneration : MonoBehaviour
{
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private MeshCollider meshCollider;

    [Tooltip("Terrain Values")]
    [SerializeField]
    private int width = 1;
    public int Width { get { return width; } }
    [SerializeField]
    private int depth = 1;
    public int Depth { get { return depth; } } 
    [SerializeField]
    private float step = 1;
    public float Step { get { return step; } }  
    [SerializeField]
    private Vector3 offset;
    public Vector3 Offset { get { return offset; } }
    [SerializeField]
    private float scale = 1f;
    [SerializeField]
    private int seed = 1;
    [SerializeField]
    private int octaves = 1;
    [SerializeField]
    [Range(0,1)]
    private float persistance = 1f;
    [SerializeField]
    private float lacunarity = 1f;
    [SerializeField]
    private float heightScale = 1f;
    [SerializeField]
    private AnimationCurve heightCurve;
    [SerializeField]
    private TerrainType[] regions;

    public Vector2 shape { get { return new Vector2(width, depth); } }

    private Vector3[] vertices;
    private int[] triangles;
    private Vector3[] normals;
    public Vector3[] Normals {  get { return normals; } }
    private Vector2[] uvs;
    private Dictionary<Vector2, float> heightMapping;
    private Dictionary<Vector2, int> positionIndexMapping;
    private Dictionary<Vector2, int> pixelPositionIndexMapping;
    [SerializeField]
    private bool autoSetOffset = true;

    public Material noiseMaterial;

    // Start is called before the first frame update
    void Start()
    {
        heightMapping = new Dictionary<Vector2, float>();
        Generate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CheckAddRequirements()
    {
        if (meshFilter == null)
        {
            meshFilter = this.gameObject.AddComponent<MeshFilter>();
        }
        meshFilter = gameObject.GetComponent<MeshFilter>();

        if(meshRenderer == null)
        {
            meshRenderer = this.gameObject.AddComponent<MeshRenderer>();
        } 
        meshRenderer = gameObject.GetComponent<MeshRenderer>();

        heightMapping = new Dictionary<Vector2, float>();
        positionIndexMapping = new Dictionary<Vector2, int>();
        pixelPositionIndexMapping = new Dictionary<Vector2, int>();
    }
    
    public void Generate()
    {
        CustomGenerate(offset,width, depth, step);
        AddMeshCollider();
    }

    private void AddMeshCollider()
    {
        if (meshCollider == null)
        {
            meshCollider = gameObject.AddComponent<MeshCollider>();
        }
        meshCollider.sharedMesh = meshFilter.sharedMesh;
    }

    /// <summary>
    /// Generates a custom surface with width # of vertices.
    /// </summary>
    /// <param name="offset"></param>
    /// <param name="width"></param>
    /// <param name="depth"></param>
    /// <param name="step"></param>
    public void CustomGenerate(Vector3 offset,int width=1,int depth=1,float step=1)
    {
        CheckAddRequirements();
        
        if (autoSetOffset)
        {
            offset = new Vector3((-width / 2.0f)*step, 0, (-depth / 2.0f)*step);
        }

        int index = 0;

        // Define the initial vertices for this mesh.
        vertices = new Vector3[(width + 1) * (depth + 1)];
        normals = new Vector3[vertices.Length];
        uvs = new Vector2[vertices.Length];
        for (int z = 0; z < depth + 1; z++)
        {
            for(int x = 0; x < width + 1; x++)
            {
                // Set vertices
                vertices[index] = new Vector3(x*step,0,z*step)+offset;

                // Append position as keys for quick lookup.
                heightMapping[new Vector2(vertices[index].x, vertices[index].z)] = 0;
                positionIndexMapping[new Vector2(vertices[index].x, vertices[index].z)] = index;
                
                normals[index] = Vector3.up;
                uvs[index] = new Vector2((float)x / width, (float)z / depth);
                index++;
            }
        }

        Vector3[] vertices2 = new Vector3[(width + 1) * (depth + 1)];
        index = 0;
        for (int z = 0; z < depth; z++)
        {
            for(int x = 0; x < width; x++)
            {
                // Set vertices
                vertices2[index] = new Vector3(x*step,0,z*step)+offset;

                // Append position as keys for quick lookup.
                pixelPositionIndexMapping[new Vector2(vertices2[index].x, vertices2[index].z)] = index;

                index++;
            }
        }

        //Define the triangles of this mesh
        triangles = new int[width*depth*6];
 
        index = 0;
        for (int z = 0; z < depth; z++)
        {
            for(int x = 0; x < width; x++)
            {
                //First Triangle of Quad:
                //get current triangle index by `length of row` * `current row index` + x.
                triangles[index] = z * (width + 1) + x;
                triangles[index + 1] = (z + 1) * (width + 1) + x;
                triangles[index + 2] = z * (width + 1) + x + 1;

                triangles[index + 3] = z * (width + 1) + x + 1;
                triangles[index + 4] = (z + 1) * (width + 1) + x;
                triangles[index + 5] = (z + 1) * (width + 1) + x + 1;

                index += 6;

            }
        }

        Mesh mesh = new Mesh { name = "Procedural Terrain" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.normals = normals;
        mesh.uv = uvs;
        //meshRenderer.material = noiseMaterial;
        meshFilter.mesh = mesh;

        Dictionary<Vector2, float> heights = NoiseMap.GenerateNoise(width, depth, pixelPositionIndexMapping, scale, seed, octaves, persistance, lacunarity);
        SetHeights(heights);

        meshRenderer.gameObject.GetComponent<MeshCollider>().sharedMesh = mesh;
        //Texture2D texture = TerrainTextureGenerator.GenerateTexture(heights, pixelPositionIndexMapping, regions, width, depth);
        //meshRenderer.sharedMaterial.mainTexture = texture;
        //meshRenderer.sharedMaterial.SetTexture("_Texture", texture);
        //meshRenderer.transform.localScale = new Vector3 (texture.width, 1, texture.height);

    }

    /// <summary>
    /// Get the projected height of a position on this mesh. Default is 0 if no x,z position is found.
    /// </summary>
    /// <param name="position"> Position you're testing</param>
    /// <returns></returns>
    public float GetHeight(Vector3 position)
    {
        if (heightMapping == null)
        {
            Generate();
        }
        
        Vector2 mapped = new Vector2(position.x, position.z);

        if (heightMapping.ContainsKey(mapped))
        {
            return heightMapping[mapped];
        }
        ///If no position is found, find closest.
        float minDist = Mathf.Infinity;
        Vector2 closest = Vector2.positiveInfinity;
        foreach(var pair in heightMapping)
        {
            float dist = Vector2.Distance(mapped,pair.Key);
            if (dist < minDist)
            {
                minDist = dist; 
                closest = pair.Key;
            }
        }
        if(minDist == Mathf.Infinity)
        {
            return 0;
        }
        else
        {
            
            return heightMapping[closest];
        }
        
    }

    public Vector2 GetClosestPosition(Vector3 position)
    {
        // Adjust the position to account for the step scale and offset
        // First, reverse the offset, then scale according to the step.
        Vector2 adjustedPosition = new Vector2((position.x - offset.x)/step, (position.z - offset.z)/step);

        float minDist = Mathf.Infinity;
        Vector2 closest = Vector2.positiveInfinity;

        foreach (KeyValuePair<Vector2, float> pair in heightMapping)
        {
            // Calculate the distance from the current adjusted position to the target position.
            // No need to adjust each key in the dictionary because they were created with the same scale and offset in mind.
            float dist = Vector2.Distance(adjustedPosition, pair.Key);

            if (dist < minDist)
            {
                minDist = dist;
                closest = pair.Key;
            }
        }

        // Adjust the closest position back using the step and offset to return the original space's position.
        Vector2 closestInOriginalSpace = new Vector2(closest.x * step + offset.x, closest.y * step + offset.z);

        // For debugging: Output the adjusted position, the closest position found in the grid space, their distance, and the closest position in the original space.
        Debug.Log($"Adjusted Position: {adjustedPosition}, Closest Grid Position: {closest}, Distance: {minDist}, Closest in Original Space: {closestInOriginalSpace}");

        return closestInOriginalSpace;
    }

    /// <summary>
    /// Set the heights given a mapping of 2D positions on mesh to their respective heights.
    /// </summary>
    /// <param name="heightMaps"></param>
    public void SetHeights(Dictionary<Vector2, float> heightMaps)
    {
        foreach(var pair in heightMaps)
        {
            int index = positionIndexMapping[pair.Key];
            float height = pair.Value;
            heightMapping[pair.Key] = height;
            vertices[index] = new Vector3(pair.Key.x, heightCurve.Evaluate(height) * heightScale, pair.Key.y);
          //  Debug.Log(height);
        }
        meshFilter.sharedMesh.vertices = vertices;
        RecalculateNormals();

        Debug.Log("Heights set");
    }

    private void RecalculateNormals()
    {
        for (int index = 0; index < vertices.Length; index++)
        {
            Vector3 sumOfCrossProducts = Vector3.zero;
            Vector3 vertex = vertices[index];

            // Convert the vertex index back to x,z grid position to find neighbors
            int x = index % (width + 1);
            int z = index / (width + 1);

            // For each vertex, consider four direct neighbors (up, down, left, right) to form vectors
            // calculate cross products for these vectors.
            if (x > 0 && z > 0 && x < width && z < depth)
            {
                Vector3 left = vertices[index - 1] - vertex;
                Vector3 right = vertices[index + 1] - vertex;
                Vector3 down = vertices[index - (width + 1)] - vertex;
                Vector3 up = vertices[index + (width + 1)] - vertex;

                // Calculate cross products and sum them
                sumOfCrossProducts += Vector3.Cross(up, right).normalized;
                sumOfCrossProducts += Vector3.Cross(right, down).normalized;
                sumOfCrossProducts += Vector3.Cross(down, left).normalized;
                sumOfCrossProducts += Vector3.Cross(left, up).normalized;
            }

            // The average of the cross products gives a rough approximation of the normal
            normals[index] = sumOfCrossProducts.normalized;
        }

        // After calculating all normals, update the mesh
        meshFilter.sharedMesh .normals = normals;
    }

}

[System.Serializable]
public struct TerrainType {

	public string name;
	public float height;
	public Color color;

}