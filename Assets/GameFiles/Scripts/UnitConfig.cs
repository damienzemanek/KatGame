using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;



[Serializable]
public struct TextMeshProFormat
{
    public string strForm;
    public int textSize;
    public FontStyles fontStyle;
    public int sortOrder;
}
    
[Serializable]
public class TMProFormatted
{
    public TMProFormatted() { }
        
    public Func<TextMeshProUGUI> cachedPoolGetFunc;
    public TextMeshProFormat format;

    public TMProFormatted(
        TextMeshProFormat format,
        Func<TextMeshProUGUI> cachedPoolGetFunc)
    {
        this.format = format; 
        this.cachedPoolGetFunc = cachedPoolGetFunc;
    }
}

[Serializable]
[CreateAssetMenu(fileName = "New Unit Config", menuName = "SO/Unit Config")]
public class UnitConfig : EntityConfig
{
    [Serializable]
    public class UnitStats
    {
        [ShowInInspector] public BoundProperty<float, TMProFormatted> speed;
        [ShowInInspector] public BoundProperty<int, TMProFormatted> dmg;
        [ShowInInspector] public BoundProperty<float, TMProFormatted> attackDelayDuration;
        [ShowInInspector] public BoundProperty<float, TMProFormatted> attackRange;
        [ShowInInspector] public BoundProperty<int, TMProFormatted> health;
    }
    
    public float DEFAULT_speed = 1f;
    public int DEFAULT_attackStrength = 1;
    public float DEFAULT_attackDelayDuration = 1f;
    public float DEFAULT_attackRange = 1f;
    public int DEFAULT_health = 10;
    
    public UnitStats CreateUnitBoundProperties()
    { 
        var newStats = new  UnitStats();
        newStats.speed = BoundProperty<float, TMProFormatted>.CreateUnbound(DEFAULT_speed);
        newStats.dmg = BoundProperty<int, TMProFormatted>.CreateUnbound(DEFAULT_strength);
        newStats.attackDelayDuration = BoundProperty<float, TMProFormatted>.CreateUnbound(DEFAULT_attackDelayDuration);
        newStats.attackRange = BoundProperty<float, TMProFormatted>.CreateUnbound(DEFAULT_attackRange);
        newStats.health = BoundProperty<int, TMProFormatted>.CreateUnbound(DEFAULT_health);
        return newStats;
    }
}