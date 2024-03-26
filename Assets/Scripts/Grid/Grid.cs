using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGrid
{
    public ICell GetCellFromWorldPos(Vector3 pos);
    public ICell GetCellFromPos(Vector2 pos);
    
}

public class Grid : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
