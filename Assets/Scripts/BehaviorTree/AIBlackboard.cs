using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIBlackboard : MonoBehaviour
{
    //Placeholder for occupancy Map

    //Vector2 playerLastSeenPos;

    private static AIBlackboard instance;

    public Vector2 lastSeenPlayerPos;

    public static AIBlackboard Instance
    {
        get
        {
            if(instance == null)
            {
                instance = FindObjectOfType<AIBlackboard>();

                if(instance == null)
                {
                    Debug.LogError("AIBlackboard instance not found in the scene.");
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
