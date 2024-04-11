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

    private OccupancyMap occupancyMap;
    public OccupancyMap OccupancyMap { get { return occupancyMap; } }
    private OccupancyMap teamOccupancyMap;
    public OccupancyMap TeamOccupancyMap { get { return teamOccupancyMap; } }
    
    private MeshRenderer meshRenderer;

    [SerializeField]
    private Vector3 offset;
    private bool loaded = false;
    [SerializeField]
    private float slopeAngleThreshold = 20;
    [SerializeField]
    private float maxUnitRangeDist = 50f;
    private void Awake()
    {
        virtualGrid = new Grid(Mathf.RoundToInt(terrain.shape.x),
            Mathf.RoundToInt(terrain.shape.y),
            terrain,
            degreesThreshhold:slopeAngleThreshold);

        occupancyMap = new OccupancyMap(terrain,maxUnitRangeDist);
        teamOccupancyMap = new OccupancyMap(terrain, maxUnitRangeDist,teamMode:true);

        meshRenderer = terrain.gameObject.GetComponent<MeshRenderer>();
        IGrid.Instance = virtualGrid;
        print("Loaded grid of size:" + terrain.shape.x + "," + terrain.shape.y);
    }
    // Start is called before the first frame update
    void Start()
    {
        
        
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            occupancyMap.UpdateOccupancy();
            teamOccupancyMap.UpdateTeamOccupancy();
        }
            
     
    }

    private void OnDrawGizmosSelected()
    {
        if (virtualGrid == null) return;
        if (occupancyMap==null) return;
        if (virtualGrid.CellMapping== null) return;

        Vector3 center_offset = virtualGrid.GetCellOffset();

        /*foreach (var cell in virtualGrid.CellMapping)
        {
            Gizmos.color = (cell.Value.GetState() == ICell.State.Traversable) ? Color.green : Color.red;

            Gizmos.DrawSphere(cell.Value.GetWorldPos(), 0.5f);
        }*/
        foreach(var cell in virtualGrid.CellMapping)
        {
            ICell relCel = teamOccupancyMap.GetCellFromPos(cell.Key);
            if(relCel == null) continue;
            float val = relCel.GetValue();
            if (val < 0)
            {
                Gizmos.color = Color.Lerp(Color.white, Color.blue, Mathf.Abs(val));
            }
            else
            {
                Gizmos.color = Color.Lerp(Color.white, Color.red, Mathf.Abs(val));
            }
            
            Gizmos.DrawSphere(cell.Value.GetWorldPos(), 0.5f);
        }
    }
}
