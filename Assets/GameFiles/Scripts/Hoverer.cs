// using System;
// using DesignPatterns.CreationalPatterns;
// using Sirenix.OdinInspector;
// using UnityEngine;
//
// public class Hoverer : Singleton<Hoverer>
// {
//     [Required] public RectTransform rect_region;
//     [Required] public Transform parent_armyDisplays;
//     [Required] public GameObject pr_disp_army;
//
//     [NonSerialized] public Pooled<UI_ArmyDisplay> armyDisplayPool;
//     
//     protected override void Awake()
//     {
//         base.Awake();
//         armyDisplayPool = new Pooled<UI_ArmyDisplay>(
//             createFunc: () =>
//             {
//                 var ui = Instantiate(pr_disp_army).GetComponent<UI_ArmyDisplay>();
//                 ui.transform.SetParent(parent_armyDisplays, false);
//                 return ui;
//             },
//             onGet: (disp) =>
//             {
//                 disp.gameObject.SetActive(true);
//                 rect_region.RefreshLayoutGroupsImmediateAndRecursive();
//             },
//             onRelease: (disp) =>
//             {
//                 disp.gameObject.SetActive(false);
//                 rect_region.RefreshLayoutGroupsImmediateAndRecursive();
//             },
//             4);
//     }
//
// }