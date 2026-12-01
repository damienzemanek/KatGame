using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    [BoxGroup("ENTITY")] [SerializeField, Required] public EntityConfig cfgEntity;
    [BoxGroup("ENTITY")] [NonSerialized] public EntityStats entityStats;

    [Serializable]
    public class EntityStats
    {
        public BoundProperty<string, UnitConfig.TMProFormatted> entityName;
        public BoundProperty<int, UnitConfig.TMProFormatted> strength; 
    }

    public virtual void Start()
    {
        entityStats = cfgEntity.CreateInitialBoundProperties(Blackboard_HUD.Instance);
    }
    

}