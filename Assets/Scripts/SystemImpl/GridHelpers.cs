using UnityEngine;

public class GridHelpers : MonoBehaviour
{
    public static T GetComponentAtCell<T>(ICell cell) where T : MonoBehaviour
    {
        var grid = IGrid.Instance;

        var colliders = Physics.OverlapSphere(cell.GetWorldPos() + grid.GetCellOffset(), grid.GetCellScale() * 0.5f);

        foreach (Collider c in colliders)
        {
            if (c.gameObject.TryGetComponent<T>(out var component))
            {
                return component;
            }
        }

        return null;
    }
}
