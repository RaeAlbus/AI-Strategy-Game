using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEvent
{
    void Do();
    void Undo();

    bool IsDone();
    bool CanUndo();
}
