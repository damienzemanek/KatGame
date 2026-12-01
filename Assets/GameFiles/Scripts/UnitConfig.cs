using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;



[Serializable]
[CreateAssetMenu(fileName = "New Unit Config", menuName = "SO/Unit Config")]
public class UnitConfig : EntityConfig
{
    [Serializable]
    public struct TextMeshProFormat
    {
        public string strForm;
        public int textSize;
        public FontStyles fontStyle;
        public int sortOrder;
    }
    
    [Serializable]
    public struct TMProFormatted
    {
        public Func<TextMeshProUGUI> getter;
        public TextMeshProUGUI cached;
        public TextMeshProFormat format;

        public TMProFormatted(
            TextMeshProFormat format,
            Func<TextMeshProUGUI> getter)
        {
            this.format = format; 
            this.getter = getter;
        }
    }
    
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
    
    public UnitStats CreateInitialBoundProperties(Blackboard_HUD dependancy)
    {
       return new UnitStats()
        {
            speed = new (new TMProFormatted(dependancy.speedFormat, dependancy.inspectionTMProPool.GetFromPool), DEFAULT_speed),
            dmg = new(new TMProFormatted(dependancy.dmgFormat, dependancy.inspectionTMProPool.GetFromPool), DEFAULT_attackStrength),
            attackDelayDuration = new(new TMProFormatted(dependancy.attackDelayDurationFormat, dependancy.inspectionTMProPool.GetFromPool), DEFAULT_attackDelayDuration),
            attackRange = new(new TMProFormatted(dependancy.rangeFormat, dependancy.inspectionTMProPool.GetFromPool), DEFAULT_attackRange),
            health = new(new TMProFormatted(dependancy.healthFormat, dependancy.inspectionTMProPool.GetFromPool), DEFAULT_health)
        };
    }
}