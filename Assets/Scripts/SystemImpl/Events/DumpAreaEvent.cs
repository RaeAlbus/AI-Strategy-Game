using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DumpAreaEvent : AEvent
{
    // TODO this should be undo-able, and the undo-action should re-draw the area.
    public override IEnumerator Do()
    {
        Debug.LogWarning("TODO");

        GameController.Instance.AreaView.DumpArea();

        yield break;
    }
}
