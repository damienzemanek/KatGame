using System.Collections.Generic;
using System.Linq;
using DesignPatterns.CreationalPatterns;
using TMPro;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public GameObject winScreen;
    public TextMeshProUGUI txt_winnerName;
    
    public List<Region> regions = new();
    public List<string> owners = new();

    protected override void Awake()
    {
        base.Awake();
        regions.AddRange(FindObjectsByType<Region>()); // o well its not perfomrnatn
    }

    public void CheckForRegionOwnership()
    {
        foreach (var region in regions.Where(region => region.isOwned && !owners.Contains(region.ownerName)))
            owners.Add(region.ownerName);

        foreach (var owner in owners)
        {
            if (regions.All(region => region.ownerName == owner))
            {
                SomeoneWon(owner);
                return;
            }
        }
    }

    public void SomeoneWon(string ownername)
    {
        winScreen.SetActive(true);
        txt_winnerName.text = $"{ownername}";
    }
    
    
}