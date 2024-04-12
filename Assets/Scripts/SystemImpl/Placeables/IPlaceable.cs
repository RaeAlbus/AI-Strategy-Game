using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlaceable
{
    void PlacedBy(IPlayer player);
    void Detonate();
}
