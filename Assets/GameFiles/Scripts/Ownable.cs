using System;
using EMILtools.Extensions;
using UnityEngine;

[RequireComponent(typeof(Entity))]
public class Ownable : MonoBehaviour
{
    public Tracked<Ownable> myTracker = new();
    
    public Entity entity;   
    public string ownerName;

    void Awake() => myTracker.target = this;
    void Start() => entity ??= this.Get<Entity>();
    
    
}
