using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackboardComponent : MonoBehaviour
{
    public BlackBoardLocal localBlackboard;

    // Start is called before the first frame update
    void Start()
    {
        localBlackboard = AIBlackboard.Instance;
    }

    //Creates copy of global blackboard for this AI when it gets signal jammed
    private void CreateLocalBoard()
    {
        BlackBoardLocal blackBoardLocal = new BlackBoardLocal(localBlackboard);
    }

    //Rejoins AI to the global blackboard when its signal is no longer jammed
    private void EnterGlobalBlackboard()
    {
        localBlackboard = AIBlackboard.Instance;
    }

    public Vector2 PickDestination(GridUnit gridUnit)
    {
        return localBlackboard.selectDestination(gridUnit);
    }

    public void UpdateBlackboard()
    {
        localBlackboard.UpdateOccupancyForUnits();
    }
    
}
