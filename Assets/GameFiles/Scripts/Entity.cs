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
        public BoundProperty<string, TMProFormatted> entityName;
        public BoundProperty<int, TMProFormatted> strength; 
    }
}