using UnityEngine;

public class GridHelpers : MonoBehaviour
{
    public static T GetComponentAtCell<T>(ICell cell) where T : MonoBehaviour
    {
        var grid = IGrid.Instance;

        var colliders = Physics.OverlapSphere(cell.GetWorldPos() + grid.GetCellOffset(), grid.GetCellScale() * 0.5f);
        Debug.DrawLine(cell.GetWorldPos(), cell.GetWorldPos() + Vector3.up * 10,color:Color.red,duration:10);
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
