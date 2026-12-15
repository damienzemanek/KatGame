using System;
using System.Collections.Generic;
using DesignPatterns.CreationalPatterns;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Blackboard_HUD : Singleton<Blackboard_HUD>
{
    [Required] public RectTransform rect_region;
    [Required] public Transform parent_selections;
    [Required] public GameObject pr_vlg_selection;

    [NonSerialized, ShowInInspector] public Pooled<Selection> selectionPool;

    [SerializeField] public TextMeshProFormat nameFormat;
    [SerializeField] public TextMeshProFormat strengthFormat;
    [SerializeField] public TextMeshProFormat speedFormat;
    [SerializeField] public TextMeshProFormat healthFormat;
    [SerializeField] public TextMeshProFormat dmgFormat;
    [SerializeField] public TextMeshProFormat rangeFormat;
    [SerializeField] public TextMeshProFormat attackDelayDurationFormat;

    protected override void Awake()
    {
        base.Awake();
        selectionPool = new(
            createFunc: () => Instantiate(pr_vlg_selection, parent_selections).Get<Selection>(),
            onGet: (selection) =>
            {
                selection.detailPool.ReleaseAll();
                selection.ShowSelecion();
            },
            onRelease: (selection) =>
            {
                selection.HideSelecion();
            },
            0
        );
    }
}