using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TerrainMeshGeneration))]
[CanEditMultipleObjects]
public class TerrainMeshGenerationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        //DrawDefaultInspector();
        if (GUILayout.Button("Generate"))
        {
            ((TerrainMeshGeneration)target).Generate();
        }
    }

}
