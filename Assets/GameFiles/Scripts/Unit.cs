using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using EMILtools.Extensions;
using EMILtools.Systems;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.AI;


[Serializable]
public class Tracked<T> where T : class
{
    public T target;
    public Publisher<Tracked<T>> onTargetLost = new();

    public void LoseTarget()
    {
        onTargetLost.Publish(this);
        onTargetLost = null;
    }
}

[RequireComponent(typeof(Inspectable), typeof(Ownable))]
public class Unit : Entity
{
    public enum UnitState
    {
        Idle,
        Moving,
        Attacking,
    }
    

    [BoxGroup("UNIT")] [Required] public NavMeshAgent agent;
    [BoxGroup("UNIT")] [Required] public Animator animator;
    [BoxGroup("UNIT")] [Required] public Transform tfm_vision;
    [BoxGroup("UNIT")] [Required] public Transform tfm_attackIndicator;
    [BoxGroup("UNIT")] [NonSerialized, ShowInInspector] public UnitConfig.UnitStats currStats;
    [BoxGroup("UNIT")] public LayerMask attackableLayers;
    [BoxGroup("UNIT")] public List<Tracked<Ownable>> attackables = new();
    [BoxGroup("UNIT")] public UnitState state;
    [BoxGroup("UNIT")] public float attackTimer = 0;
    List<object> sortingBuffer = new();
    Inspectable inspectable;
    Ownable ownable;
    UnitConfig cfgUnit => cfgEntity as UnitConfig;

    bool agentMoving;
    public Action onMoveStop;
    SubResolvableCtx<Tracked<Ownable>> RemoveTargetTracker;
    bool RemoveTracker(Tracked<Ownable> tracker)
    {
        attackables.Remove(tracker);
        return true;
    }
    
    void Awake()
    {
        onMoveStop += CheckForTargets;
        RemoveTargetTracker = new SubResolvableCtx<Tracked<Ownable>>(RemoveTracker);
        ownable = this.Get<Ownable>();
    }
    
    public override void Start()
    {
        base.Start();
        inspectable = this.Get<Inspectable>();
        inspectable.onInspect += DisplayUnitDetails;
        inspectable.onUnInspect += UnDisplayUnitDetails;
        
        currStats = cfgUnit.CreateInitialBoundProperties(Blackboard_HUD.Instance);
        float r = currStats.attackRange;
        tfm_vision.localScale = new Vector3(r, r, r);
        
        tfm_attackIndicator.gameObject.SetActive(false);
        attackTimer = currStats.attackDelayDuration;
        agent.speed = currStats.speed;
    }

    void CheckForTargets()
    {
        if(attackables.Count <= 0) return;
        state = UnitState.Attacking;
    }

    void FixedUpdate()
    {
        agentMoving = agent.velocity.sqrMagnitude > 0.02f;
        if (agentMoving)
        {
            state = UnitState.Moving;
            tfm_attackIndicator.gameObject.SetActive(false);
        }
        
        if (state == UnitState.Moving)
        {
            if (!agentMoving)
            {
                Debug.Log($"{gameObject.name}: Reached destination");
                state = UnitState.Idle;
                tfm_attackIndicator.gameObject.SetActive(false);
                onMoveStop?.Invoke();
            }
        }

        if (state == UnitState.Attacking)
        {
            attackTimer += Time.fixedDeltaTime;
            TryAttackClosest();
        }
    }
    

    public void DisplayUnitDetails(Inspectable inspectable)
    {
        entityStats.entityName.Update();
        entityStats.strength.Update();
        currStats.speed.Update();
        currStats.health.Update();
        currStats.attackDelayDuration.Update();
        currStats.attackRange.Update();
        currStats.dmg.Update();
        Sort(Blackboard_HUD.Instance.rect_region);
    }

    public void UnDisplayUnitDetails(Inspectable inspectable)
    {
        entityStats.entityName.Hide();
        entityStats.strength.Hide();
        currStats.speed.Hide();
        currStats.health.Hide();
        currStats.attackDelayDuration.Hide();
        currStats.attackRange.Hide();
        currStats.dmg.Hide();
        
    }
    

    public void EntityEnterVision(GameObject entity)
    {
        if (!entity.Has(out Ownable ownable)) return; // not an ownable
        if (this.ownable.ownerName == ownable.ownerName) return; // same owner
        attackables.Add(ownable.myTracker);

        ownable.myTracker.onTargetLost.Add(RemoveTargetTracker);
        
        if(state == UnitState.Idle) 
            CheckForTargets();
    }
    
    public void EntityExitVision(GameObject entity)
    {
        if (!entity.Has(out Ownable ownable)) return; // not an ownable
        if (this.ownable.ownerName == ownable.ownerName) return; // same owner
        attackables.Remove(ownable.myTracker);
        
        ownable.myTracker.onTargetLost.Remove(RemoveTargetTracker);
        
        if(state == UnitState.Idle) 
            CheckForTargets();
    }
    

    public void TryAttackClosest()
    {
        if (state == UnitState.Moving) return;
        if (attackables.Count == 0)
        {
            state = UnitState.Idle;
            tfm_attackIndicator.gameObject.SetActive(false);
            return;
        }
        if (attackTimer < currStats.attackDelayDuration) return;
        
        attackTimer = 0;
        
        attackables.RemoveAll(x => x.target == null);
        var closest = attackables.OrderBy(x => (x.target.transform.position - transform.position).sqrMagnitude).First();
        ((Unit)closest.target.entity).TakeDamage(currStats.dmg);
        tfm_attackIndicator.gameObject.SetActive(true);
    }
    

    public void TakeDamage(int dmg)
    {
        currStats.health.value -= dmg;
        animator?.Play("Hit");
        TryDie();
    }

    public void TryDie()
    {
        if (currStats.health.value > 0) return;
        ownable.myTracker.LoseTarget();
        attackables.Clear();
        Destroy(gameObject);
    }
    
    
    
    void Sort(Transform parent)
    {
        sortingBuffer.Clear();

        sortingBuffer.Add((entityStats.entityName.bound.format.sortOrder, entityStats.entityName.bound.cached));
        sortingBuffer.Add((entityStats.strength.bound.format.sortOrder, entityStats.strength.bound.cached));
        sortingBuffer.Add((currStats.speed.bound.format.sortOrder, currStats.speed.bound.cached));
        sortingBuffer.Add((currStats.dmg.bound.format.sortOrder, currStats.dmg.bound.cached));
        sortingBuffer.Add((currStats.attackDelayDuration.bound.format.sortOrder, currStats.attackDelayDuration.bound.cached));
        sortingBuffer.Add((currStats.attackRange.bound.format.sortOrder, currStats.attackRange.bound.cached));
        sortingBuffer.Add((currStats.health.bound.format.sortOrder, currStats.health.bound.cached));

        sortingBuffer.Sort((a, b) =>
        {
            var x = ((int, TextMeshProUGUI))a;
            var y = ((int, TextMeshProUGUI))b;
            return x.Item1.CompareTo(y.Item1);
        });

        for (int i = 0; i < sortingBuffer.Count; i++)
        {
            var element = ((int, TextMeshProUGUI))sortingBuffer[i];

            if (element.Item2 != null)
                element.Item2.transform.SetSiblingIndex(i + 1);
        }
    }
}