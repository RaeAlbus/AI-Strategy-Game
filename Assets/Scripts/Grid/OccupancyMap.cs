using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.Universal;
using UnityEngine;

public class OccupancyMap : IGrid
{

    private int width, height;
    private Grid m_data;
    private float maxUnitRangeDist;
    private TerrainMeshGeneration m_terrainGen;
    private float traversableSlopeAngle;

    // Write a constructor that takes an IGrid as a parameter and sets its own size off of the grid's size
    public OccupancyMap(TerrainMeshGeneration terrain,float traversableSlopeAngleThreshold=20,float maxUnitRangeDist = 50,bool teamMode=false)
    {
        (width, height) = (terrain.Width, terrain.Depth);
        m_data = new Grid(width, height, terrain,traversableSlopeAngleThreshold);
        this.maxUnitRangeDist = maxUnitRangeDist;
        m_terrainGen = terrain;
        this.traversableSlopeAngle = traversableSlopeAngleThreshold;
        if (!teamMode)
            UpdateOccupancy();

    }
    private OccupancyMap(TerrainMeshGeneration terrain, float traversableSlopeAngleThreshold = 20, float maxUnitRangeDist = 50, Grid m_data=null)
    {
        (width, height) = (terrain.Width, terrain.Depth);
        this.m_data = m_data;
        this.maxUnitRangeDist = maxUnitRangeDist;
        m_terrainGen = terrain;
        this.traversableSlopeAngle = traversableSlopeAngleThreshold;
        
        UpdateOccupancy();
    }

    public OccupancyMap Copy()
    {
        return new OccupancyMap(m_terrainGen, traversableSlopeAngle, maxUnitRangeDist,this.m_data);
    }

    public void UpdateOccupancy()
    {
        List<KeyValuePair<Vector2Int, ICell>> updates = new List<KeyValuePair<Vector2Int, ICell>>();
        foreach (var pair in m_data.CellMapping)
        {
            if (pair.Value.GetState() == ICell.State.Traversable)
            {
                float newVal = SetValueForCell(pair.Value.GetWorldPos(), pair.Key, pair.Value, maxUnitRangeDist);
                pair.Value.SetValue(newVal);
                // just verify that the we are not setting a value to a copy.

                updates.Add(pair);
            }
        }
        foreach (var pair in updates)
        {
            m_data.SetCell(pair.Key, pair.Value);
        }
    }
    public void UpdateTeamOccupancy()
    {
        float pTeamCohesion, eTeamCohesion;
        Vector3 pTeamCenter, eTeamCenter;
        (pTeamCohesion, pTeamCenter) = GetTeamCohesion(0, maxUnitRangeDist);
        (eTeamCohesion, eTeamCenter) = GetTeamCohesion(1, maxUnitRangeDist);
        
        List<KeyValuePair<Vector2Int, ICell>> updates = new List<KeyValuePair<Vector2Int, ICell>>();
        foreach (var pair in m_data.CellMapping)
        {
            if (pair.Value.GetState() == ICell.State.Traversable)
            {
                float t1Val = SetTeamValueForCell(pair.Value.GetWorldPos(), maxUnitRangeDist, pTeamCohesion,pTeamCenter);
                float t2Val = SetTeamValueForCell(pair.Value.GetWorldPos(), maxUnitRangeDist, eTeamCohesion, eTeamCenter);
                pair.Value.SetValue(Mathf.Clamp(-t1Val+t2Val,-1,1));
                // just verify that the we are not setting a value to a copy.

                updates.Add(pair);
            }
        }
        foreach (var pair in updates)
        {
            m_data.SetCell(pair.Key, pair.Value);
        }
    }

    private float SetValueForCell(Vector3 wPos, Vector2Int pos, ICell cell,float cellMaxDist)
    {
        float tWeight = 0;
        foreach(GridUnit unit in GameObject.FindObjectsOfType<GridUnit>())
        {
            float weight = 1-(Mathf.Min(Vector3.Distance(wPos, unit.transform.position)/cellMaxDist,1));
            if (unit.GetAllegiance() == 0)
            {
                tWeight -= weight;
            }else if (unit.GetAllegiance() == 1)
            {
                tWeight += weight;
            }
        }
        return Mathf.Clamp(tWeight,-1,1);
    }
    private float SetTeamValueForCell(Vector3 wPos, float maxUnitRangeDist, float cohesion, Vector3 avgPoint)
    {
        float dist = Vector3.Distance(wPos, avgPoint)*cohesion/maxUnitRangeDist;
        float tWeight = 1 - Mathf.Min(dist,1);
        return Mathf.Clamp(tWeight,-1,1);
    }

    private (float,Vector3) GetTeamCohesion(int teamNum, float maxCellDist)
    {
        Vector3 teamCenter = Vector3.zero;
        int teamSize = 0;
        
        foreach (GridUnit unit in GameObject.FindObjectsOfType<GridUnit>())
        {
            if (unit.GetAllegiance() == teamNum)
            {
                teamCenter += unit.transform.position;
                teamSize += 1;
            }
        }
        teamCenter /= teamSize+1;
        float cohesion = 1;
        foreach (GridUnit unit in GameObject.FindObjectsOfType<GridUnit>())
        {
            if (unit.GetAllegiance() == teamNum)
            {
                float dist = Vector3.Distance(teamCenter,unit.transform.position);
                cohesion *= 1 - Mathf.Min(dist - maxCellDist,0) / maxCellDist;
            }
        }

        return (cohesion,teamCenter);
    }

    public ICell GetCellFromPos(Vector2 pos)
    {
        return m_data.GetCellFromPos(pos);
    }

    public ICell GetCellFromWorldPos(Vector3 pos)
    {
        return m_data.GetCellFromWorldPos(pos);
    }

    public Vector3 GetCellOffset()
    {
        return m_data.GetCellOffset();
    }

    public float GetCellScale()
    {
        return m_data.GetCellScale();
    }

    public (int x, int y) GetGridSize()
    {
        return m_data.GetGridSize();
    }

    public Vector3 SnapPositionToGrid(Vector3 position)
    {
        return m_data.SnapPositionToGrid(position);
    }
}
