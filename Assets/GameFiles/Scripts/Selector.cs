using System;
using System.Collections.Generic;
using System.Linq;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using static Selectable;

public class Selector : MonoBehaviour
{
    public bool HasHovered(out Selectable _currentlyHovered)
        => (_currentlyHovered = currentlyHovered) != null;
    
    public enum SelectionState
    {
        None,
        Selected,
        QueuedAction,
    }
    
    public float selectorRayDist = 100f;
    public LayerMask selectionMask;

    public struct SelectionCtx
    {
        public Selectable selectable;
        public Selection selectionInfo;
    }
    
    [ReadOnly] public SelectionState selectionState;
    [ReadOnly] public List<SelectionCtx> currSelections = new();
    [ReadOnly] public Selectable currentlyHovered;
    [ReadOnly] public Vector3 mousePos;
    [BoxGroup("Refs")] [Required] public Camera cam;
    [BoxGroup("Refs")] [Required] public InputReader_RTS inputReader;
    
    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        PollForSelection();
    }

    public void PollForSelection()
    {
        currentlyHovered = null;
        Ray rayMouse = cam.ScreenPointToRay(mousePos);
        if (!Physics.Raycast(rayMouse.origin, rayMouse.direction, out RaycastHit hit, selectorRayDist, selectionMask)) return;
        if (!hit.collider.gameObject.Has(out Selectable hover)) return;
        Debug.DrawLine(rayMouse.origin, hit.point, Color.red);
        currentlyHovered = hover;
    }

    public void TrySelectSomething()
    {
        if (!HasHovered(out var hovered))
        {
            if (currSelections.Any(s => s.selectable == currentlyHovered)) return;
            // if(currentlySelected != null) currentlySelected.UnSelect(this, out _);
            return;
        }
        selectionState = SelectionState.Selected;
        // if(currentlySelected != null) currentlySelected.UnSelect(this, out _);
        var ctx = new SelectionCtx();
        ctx.selectable = currentlyHovered;
        currSelections.Add(ctx);
        currentlySelected = hovered;
        currentlySelected.Select(this, out _);
    }
    
    
}