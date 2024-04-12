using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAIBlackBoard
{
    public void UpdateOccupancyForUnits();

    //Selects optimal destination for AI units
    public Vector2 selectDestination(GridUnit gridUnit);
    
}
