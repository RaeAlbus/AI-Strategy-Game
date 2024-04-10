using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearAreaEvent : AEvent
{
    public override IEnumerator Do()
    {
        GameController.Instance.AreaView.DumpArea();

        yield break;
    }

    public override void Undo()
    {
        // TODO
        Debug.LogError("TODO: implement undo feature for ClearAreaEvent");
    }
}
