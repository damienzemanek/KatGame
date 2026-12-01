using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

[Serializable, InlineProperty]
public struct BoundProperty<T, TReceiver>
{
    [ShowInInspector, HideLabel] public T value;
    [HideInInspector] public T defaultValue;
    [HideInInspector] public TReceiver bound;
    
    public BoundProperty(TReceiver bound, T defaultValue = default)
    {
        this.defaultValue = defaultValue;
        value = defaultValue;
        this.bound = bound;
    }
    
    public static implicit operator T(BoundProperty<T, TReceiver> prop) => prop.value;
}

public static class BoundPropertyExtensions
{
    public static void Set<T>(this ref BoundProperty<T, UnitConfig.TMProFormatted> property, T value)
    {
        property.value = value;
        property.Update();
    }

    public static void Update<T>(this ref BoundProperty<T, UnitConfig.TMProFormatted> property)
    {
        var ugui = property.GetTMPro();
        ugui.text = string.Format(string.IsNullOrEmpty(property.bound.format.strForm)
                ? "{0}"
                : property.bound.format.strForm,
                property.value);   
        ugui.fontSize = property.bound.format.textSize;
        ugui.fontStyle = property.bound.format.fontStyle;
    }

    public static void Hide<T>(this ref BoundProperty<T, UnitConfig.TMProFormatted> property)
    {
        Blackboard_HUD.Instance.inspectionTMProPool.Release(property.bound.cached);
        property.bound.cached = null;
    }

    public static TextMeshProUGUI GetTMPro<T>(this ref BoundProperty<T, UnitConfig.TMProFormatted> property)
    {
        if (property.bound.cached == null)
            property.bound.cached = property.bound.getter();
        
        return property.bound.cached;
    }
}