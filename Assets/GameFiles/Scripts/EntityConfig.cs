using System;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public abstract class EntityConfig : ScriptableObject
{
    [BoxGroup("ENTITY")] public string DEFAULT_entityName = "NEW ENTITY";
    [BoxGroup("ENTITY")] public int DEFAULT_strength = 1;

    public Entity.EntityStats CreateEntityBoundProperties()
    {
        var newStats = new Entity.EntityStats();
        newStats.entityName = BoundProperty<string, TMProFormatted>.CreateUnbound(DEFAULT_entityName);
        newStats.strength = BoundProperty<int, TMProFormatted>.CreateUnbound(DEFAULT_strength);
        return newStats;
    }
}