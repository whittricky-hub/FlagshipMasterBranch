using System.Collections.Generic;
using UnityEngine;

[System.Serializable]   // The contents of PlayerState are visible in the editor - so you can change the name of the players in unity
public class PlayerState
{
    public List<UnitControl> aliveUnits;
    public List<UnitControl> deadUnits;


    [field: SerializeField]     //tells unity to make "Name" visible
    public string Name { get; set; }    //A property


}
