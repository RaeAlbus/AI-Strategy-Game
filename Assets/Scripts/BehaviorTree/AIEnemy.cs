using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using UnityEngine;
using UnityEngine.AI;


public class AIEnemy : MonoBehaviour
{
    public NavMeshAgent agent;
    //Probably a blackboard class to store information
    //Most likely a class that will store goals for the enemies 

    bool playerInView;

    IEnemyGoal EnemyGoal;

    [SerializeField]
    private BehaviorTree _tree;


    private void Awake()
    {
        _tree = new BehaviorTreeBuilder(gameObject)
            .Selector()
                .Condition(() => playerInView)
                .Sequence()
                    .Do("Shoot Player", () =>
                    {
                        ShootPlayer();
                        return TaskStatus.Success;
                    })
                .End()
                .Do("AI Goal", () =>
                {
                    if(EnemyGoal.GoalTask())
                    {
                        return TaskStatus.Success;
                    }
                    else
                    {
                        return TaskStatus.Failure;
                    }
                })
                .End()
                .Build();




    }

    // Method that will handle shooting the player if not already implemented elsewhere
    //Probably in System implementation but placeholder for now
    private void ShootPlayer()
    {
        return; 
    }

    private void RunGoal()
    {
        return;
    }

    private void Update()
    {
        _tree.Tick();
    }
}
