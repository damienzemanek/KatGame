using System;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public abstract class EntityConfig : ScriptableObject
{
    [BoxGroup("ENTITY")] public string DEFAULT_entityName = "NEW ENTITY";
    [BoxGroup("ENTITY")] public int DEFAULT_strength = 1;
    
    public Entity.EntityStats CreateInitialBoundProperties(Blackboard_HUD dependancy) => new()
    {
        entityName = new BoundProperty<string, UnitConfig.TMProFormatted>
        (new UnitConfig.TMProFormatted(dependancy.nameFormat, dependancy.inspectionTMProPool.GetFromPool),
            DEFAULT_entityName),
        strength = new BoundProperty<int, UnitConfig.TMProFormatted>
        (new UnitConfig.TMProFormatted(dependancy.strengthFormat, dependancy.inspectionTMProPool.GetFromPool),
            DEFAULT_strength),

    };
}