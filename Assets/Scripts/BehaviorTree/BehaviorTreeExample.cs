using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using UnityEngine;
using UnityEngine.AI;

public class BehaviorTreeExample : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject goon;
    public Group group = Group.Solo;

    public enum Group
    {
        Solo,
        Group1,
        Group2
    }

    private bool canAct = true;
    private bool isAngry = false;

    [SerializeField]
    private BehaviorTree _tree;


    private void Awake()
    {
       
    }
}