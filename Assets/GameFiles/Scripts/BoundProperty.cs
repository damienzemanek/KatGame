using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

[Serializable, InlineProperty]
public struct BoundProperty<T, TReceiver> where TReceiver : class, new()
{
    [ShowInInspector, HideLabel] public T value;
    [HideInInspector] public T defaultValue;
    [HideInInspector] public TReceiver bound;
    public bool isBound = false;


    public void Bind(TReceiver binding)
    {
        bound = binding;
        isBound = true;
    }

    public static BoundProperty<T, TReceiver> CreateUnbound(T defaultValue = default) => new(defaultValue);
    BoundProperty(T defaultValue)
    {
        value = defaultValue;
        bound = null;
        isBound = false;
    }
    
    
    public static BoundProperty<T, TReceiver> CreateBound(TReceiver binding, T defaultValue = default) => new(binding, defaultValue);
    BoundProperty(TReceiver bound, T defaultValue = default)
    {
        this.defaultValue = defaultValue;
        value = defaultValue;
        this.bound = bound;
        isBound = true;
    }
    
    public static implicit operator T(BoundProperty<T, TReceiver> prop) => prop.value;
}

[InlineProperty]
public struct Ordered<T>
{
    public int order;
    public T value;
    public Ordered(int order, T value)
    {
        this.order = order;
        this.value = value;
    }
}

public static class BoundPropertyExtensions
{
    public static TextMeshProUGUI Update<T>(this ref BoundProperty<T, TMProFormatted> property, string additionalText = "")
    {
        var ugui = property.bound.cachedPoolGetFunc();
        ugui.text = property.bound.format.strForm + "  ";
        ugui.text += property.value.ToString();
        ugui.text += additionalText;
        ugui.fontSize = property.bound.format.textSize;
        ugui.fontStyle = property.bound.format.fontStyle;
        Debug.Log("Updated Bound Property: " + ugui.text);
        return ugui;
    }
    public static Ordered<TextMeshProUGUI> UpdateOrLazyInit<T>(
        this ref BoundProperty<T, TMProFormatted> property,
        TextMeshProFormat frmt,
        Func<TextMeshProUGUI> getter)
    {
        if (!property.isBound) {
            property.Bind(new (frmt, getter));
            Debug.Log("Bound Property: " + property.bound.format.strForm + "  " + property.value); }
        var ugui = property.Update();
        return new Ordered<TextMeshProUGUI>(property.bound.format.sortOrder, ugui);
    }
    
}