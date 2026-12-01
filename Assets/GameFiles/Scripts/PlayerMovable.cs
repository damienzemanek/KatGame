using System;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AI;


public class PlayerMovable : MonoBehaviour, ISelectableCapabaility
{
    [Required] public NavMeshAgent agent;
    
    void Awake()
    {
        agent.updateRotation = false;
    }

    public void OnSelect(Selectable.SelectCtx ctx)
    {
        Mover.Instance.selected = this;
        Mover.Instance.MoveAvaliable();
    }

    public void OnUnSelect(Selectable.SelectCtx ctx)
    {
        agent.SetDestination(Mover.Instance.worldPos);
        Mover.Instance.MoveUnavailable(); 
    }

}


