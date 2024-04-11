using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridLoader : MonoBehaviour
{
    [SerializeField]
    private TerrainMeshGeneration terrain;
    public TerrainMeshGeneration Terrain {  get { return terrain; } }

    private Grid virtualGrid;
    public Grid VirtualGrid { get { return virtualGrid; } }
    
    private MeshRenderer meshRenderer;

    [SerializeField]
    private Vector3 offset;
    private bool loaded = false;

    // Start is called before the first frame update
    void Start()
    {
        
        virtualGrid = new Grid(Mathf.RoundToInt(terrain.shape.x),
            Mathf.RoundToInt(terrain.shape.y),
            terrain.transform.localScale.x,
            this.offset, 
            terrain);
        
        meshRenderer = terrain.gameObject.GetComponent<MeshRenderer>();
        IGrid.Instance = virtualGrid;
        print("Loaded grid of size:"+terrain.shape.x+","+terrain.shape.y);
    }

    // Update is called once per frame
    void Update()
    {
        if (!loaded)
        {
            //virtualGrid.UpdateWithTerrainHeight(terrain);
            loaded = true;
        }
    }
}
