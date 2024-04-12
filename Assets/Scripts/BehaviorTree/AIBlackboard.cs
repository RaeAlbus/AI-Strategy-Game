using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIBlackboard : BlackBoardLocal
{

    public new OccupancyMap occupancyMap = OccupancyMap.Instance;

    private static AIBlackboard instance;

    public static AIBlackboard Instance;

    public AIBlackboard(BlackBoardLocal board) : base(board) { }
}


