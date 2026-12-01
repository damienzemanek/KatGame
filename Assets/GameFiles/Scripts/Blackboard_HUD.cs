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
    [Required] public Transform parent_inspectionDetailParent;
    [Required] public GameObject pr_inspectionDetailText;
    [NonSerialized, ShowInInspector] public Pooled<TextMeshProUGUI> inspectionTMProPool;

    [SerializeField] public UnitConfig.TextMeshProFormat nameFormat;
    [SerializeField] public UnitConfig.TextMeshProFormat strengthFormat;
    [SerializeField] public UnitConfig.TextMeshProFormat speedFormat;
    [SerializeField] public UnitConfig.TextMeshProFormat healthFormat;
    [SerializeField] public UnitConfig.TextMeshProFormat dmgFormat;
    [SerializeField] public UnitConfig.TextMeshProFormat rangeFormat;
    [SerializeField] public UnitConfig.TextMeshProFormat attackDelayDurationFormat;

    protected override void Awake()
    {
        base.Awake();
        inspectionTMProPool = new(
            createFunc: () => Instantiate(pr_inspectionDetailText, parent_inspectionDetailParent).Get<TextMeshProUGUI>(),
            onGet: (txt) =>
            {
                txt.text = string.Empty;
                txt.gameObject.SetActive(true);
                Debug.Log("Getting text");
            },
            onRelease: (txt) =>
            {
                txt.text = string.Empty;
                txt.gameObject.SetActive(false);
                Debug.Log("Releasing text");
            },
            0
        );
    }
}