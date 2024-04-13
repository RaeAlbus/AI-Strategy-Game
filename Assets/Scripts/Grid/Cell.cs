using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICell
{
    public static readonly float OBSTACLE_VALUE = 100f;

    public Vector2 GetPos();
    public Vector3 GetWorldPos();
    public State GetState();
    public enum State { Traversable, Obstacle};
    public float GetValue();
    public void SetValue(float value);
    public ICell CloneCell();

    public float GetTraversability(); // 1f is regular cost, 0f is free, 2f is double cost, 100f is bruh
    public void SetTraversability(float value);
}
public class Cell : ICell
{
    private Vector2 _pos;
    private Vector3 _worldPos;
    private ICell.State _state;
    private float value;
    private float traversability;
    private Vector3 norm;
    public Vector3 Norm { get { return norm; } }
    
    public Cell(Vector2 pos, Vector3 worldPos, ICell.State state) {
        this._pos = pos;
        this._worldPos = worldPos;
        this._state = state;
        this.value = 0;
        this.traversability = 1f;
        this.norm = Vector3.up;
        
    }
    public Cell(Vector2 pos, Vector3 worldPos, ICell.State state, Vector3 normal, float traversability)
    {
        this._pos = pos;
        this._worldPos = worldPos;
        this._state = state;
        this.value = 0;
        this.traversability = traversability;
        this.norm = normal;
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

    public float GetTraversability()
    {
        return traversability;
    }

    public void SetTraversability(float value)
    {
        this.traversability = value;
    }

    public ICell CloneCell()
    {
        return new Cell(new Vector2(_pos.x, _pos.y), new Vector3(_worldPos.x, _worldPos.y, _worldPos.z), _state, norm, traversability);
    }
}
