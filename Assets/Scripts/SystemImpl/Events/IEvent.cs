using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEvent
{
    IEnumerator Do();
    void Undo();

    bool CanUndo();
}
