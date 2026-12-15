using System;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class Selection : MonoBehaviour
{
    [Required] public Transform parent_inspectionDetailParent;
    [Required] public GameObject pr_inspectionDetailText;
    [NonSerialized, ShowInInspector] public Pooled<TextMeshProUGUI> detailPool;

    protected void Awake()
    {
        detailPool = new(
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

    public void ShowSelecion()
    {
        gameObject.SetActive(true);
    }

    public void HideSelecion()
    {
        gameObject.SetActive(false);
    }
}
