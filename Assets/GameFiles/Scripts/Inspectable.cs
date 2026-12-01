using System;
using UnityEngine;

public class Inspectable : MonoBehaviour, ISelectableCapabaility
{
    public Action<Inspectable> onInspect;
    public Action<Inspectable> onUnInspect;
    
    public void OnSelect(Selectable.SelectCtx ctx)
    {
        onInspect?.Invoke(this);
    }

    public void OnUnSelect(Selectable.SelectCtx ctx)
    {
        onUnInspect?.Invoke(this);
        Blackboard_HUD.Instance.inspectionTMProPool.ReleaseAll();
        Blackboard_HUD.Instance.rect_region.RefreshLayoutGroupsImmediateAndRecursive();
    }
}
