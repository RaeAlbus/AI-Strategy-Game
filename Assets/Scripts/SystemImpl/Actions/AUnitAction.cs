using System.Collections;
using UnityEngine;

// [CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Generic", order = 1)]
public abstract class AUnitAction : ScriptableObject
{
    protected string p_actionName;
    protected int p_maxActionResources;

    public abstract IEnumerator ActionEnumeration();

    public string GetActionName() => p_actionName;
    public int GetMaxActionResources() => p_maxActionResources;
}
