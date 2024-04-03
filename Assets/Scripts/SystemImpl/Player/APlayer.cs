using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class APlayer : MonoBehaviour, IPlayer
{
    [SerializeField]
    protected int m_allegiance;

    public int GetAllegiance() => m_allegiance;

    public abstract void OnTurnStart();
    public abstract IEnumerator IESelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate);
}
