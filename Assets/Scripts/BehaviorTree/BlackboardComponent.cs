using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackboardComponent : MonoBehaviour
{
    public BlackBoardLocal myBlackboard;

    private void Start()
    {
        myBlackboard = GameController.Instance.GlobalBlackboard;
    }

    //Creates copy of global blackboard for this AI when it gets signal jammed
    public void CreateLocalBoard()
    {
        myBlackboard = GameController.Instance.GlobalBlackboard.Clone();
    }

    //Rejoins AI to the global blackboard when its signal is no longer jammed
    public void EnterGlobalBlackboard()
    {
        myBlackboard = GameController.Instance.GlobalBlackboard;
    }

    public Vector2 PickDestination(GridUnit gridUnit)
    {
        return myBlackboard.selectDestination(gridUnit);
    }

    public void UpdateBlackboard()
    {
        myBlackboard.UpdateOccupancyForUnits();
    }
    
}
