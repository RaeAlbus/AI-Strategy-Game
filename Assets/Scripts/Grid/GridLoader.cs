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
    private void Awake()
    {
        virtualGrid = new Grid(Mathf.RoundToInt(terrain.shape.x),
            Mathf.RoundToInt(terrain.shape.y),
            terrain.transform.localScale.x,
            this.offset,
            terrain);

        meshRenderer = terrain.gameObject.GetComponent<MeshRenderer>();
        IGrid.Instance = virtualGrid;
        print("Loaded grid of size:" + terrain.shape.x + "," + terrain.shape.y);
    }
    // Start is called before the first frame update
    void Start()
    {
        
        
    }

    private void OnDrawGizmosSelected()
    {
        if (virtualGrid.CellMapping== null) return;

        Vector3 center_offset = virtualGrid.GetCellOffset();

        foreach (var cell in virtualGrid.CellMapping)
        {
            Gizmos.color = (cell.Value.GetState() == ICell.State.Traversable) ? Color.green : Color.red;

            Gizmos.DrawSphere(cell.Value.GetWorldPos(), 0.5f);
        }
    }
}
