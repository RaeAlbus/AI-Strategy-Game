using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICell
{
    public Vector2 GetPos();
    public Vector3 GetWorldPos();
    public State GetState();
    public enum State { Traversable, Obstacle};
    public float GetValue();
    public void SetValue(float value);
}
public class Cell : ICell
{
    private Vector2 _pos;
    private Vector3 _worldPos;
    private ICell.State _state;
    private float value;
    public Cell(Vector2 pos, Vector3 worldPos, ICell.State state) {
        this._pos = pos;
        this._worldPos = worldPos;
        this._state = state;
        this.value = 0;
    }
    public Vector2 GetPos()
    {
        return this._pos;
    }

    public ICell.State GetState()
    {
        return this._state;
    }

    public float GetValue()
    {
        return this.value;
    }
    public void SetValue(float value)
    {
        this.value = value;
    }

    public Vector3 GetWorldPos()
    {
        return this._worldPos;
    }

    
}
