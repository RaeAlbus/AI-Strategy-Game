using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIBlackboard : MonoBehaviour
{
    //Placeholder for occupancy Map

    //Vector2 playerLastSeenPos;

    //Later fill in with actual reference to Occupancy Map
    IGrid occupancyMap;

    private static AIBlackboard instance;

    public static AIBlackboard Instance
    {
        get
        {
            if(instance == null)
            {
                instance = FindObjectOfType<AIBlackboard>();

                if(instance == null)
                {
                    Debug.LogError("AIBlackboard instance not found in the scene.");
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Method to update the occupancy map based on unit perception
    public void UpdateOccupancyMapForUnitPerception(Vector3 unitPosition, float perceptionRadius)
    {
        IGrid grid = IGrid.Instance;
        // Iterate over a grid of cells around the unit
        (int x, int y) gridSize = grid.GetGridSize();
        for (int i = 0; i < gridSize.x; i++)
        {
            for (int j = 0; j < gridSize.y; j++)
            {
                Vector2Int cellPos = new Vector2Int(i, j);
                Vector3 cellWorldPos = grid.GetCellFromPos(cellPos).GetWorldPos();

                // Check if the cell is within perception radius
                if (Vector3.Distance(cellWorldPos, unitPosition) <= perceptionRadius)
                {
                    // Raycast from the unit to the cell position
                    RaycastHit hit;
                    Vector3 direction = (cellWorldPos - unitPosition).normalized;
                    if (Physics.Raycast(unitPosition, direction, out hit, perceptionRadius))
                    {
                        // If something is hit, mark the cell as occupied with a non-zero value
                        //occupancyMap[cellPos] = 1;
                    }
                    else
                    {
                        // If nothing is hit, mark the cell as empty with a value of 0
                        //occupancyMap[cellPos] = 0;
                    }
                }
            }
        }
    }
}
}
