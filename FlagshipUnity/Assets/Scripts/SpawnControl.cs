using Unity.VisualScripting;
using UnityEngine;

public class SpawnControl : Singleton<SpawnControl>
{
    enum Hazards { MISSILE, BOOEY }

    [SerializeField] private GameObject booeyPrefab;

    
    public void SpawnBooey(Vector3Int pos)
    {
        GameObject obj =Instantiate(booeyPrefab, pos, Quaternion.identity);
        UnitControl booey = obj.GetComponent<UnitControl>();

        booey.Position = pos;
        booey.TeamType = UnitControl.Teams.NEUTRAL;
        booey.Team = 2;
        booey.Health = 2;
        
        GameManager.Instance.neutralUnits.Add(booey);
    }

}
