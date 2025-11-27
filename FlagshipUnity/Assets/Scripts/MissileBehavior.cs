using UnityEngine;
using System.Collections.Generic;

public class MissileBehavior : MonoBehaviour
{
    //Set location based on where clicked
    //  then set more locations in a plus shape around the clicked location
    int turnCounter = 0;
    Vector3Int landingPosition;
    BoardMask explosionRadius;
    [SerializeField] GameObject missileLandingSpotPrefab;
    List<GameObject> explosionSpots;

    public void OnTurnPass()
    {
        turnCounter--;
        if (turnCounter <= 0) Explode();
        

        //After clicking a square on the board, paint the squares according to the MissileExplosionRadius until the end on the next player's turn (this does account for the multiple actions players can take in one turn)
        //Once the other players has concluded their turn, deal damage to any ships on those painted sqaures
        // - have not thought about other layers - assuming this is just for sea level for now


    }

    public void Explode()
    {

    }
    private void OnDestroy()
    {
        foreach (GameObject go in explosionSpots)
        {
            Destroy(go);
        }
        
    }

    public void Init(Vector3Int landingPosition, BoardMask explosionRadius)
    {
        this.landingPosition = landingPosition;
        this.explosionRadius = explosionRadius;
        foreach (var pos in explosionRadius.CenterPosition(landingPosition)) // looping through each of the cells for the explosion
        {
            var spot = Instantiate(missileLandingSpotPrefab);
            spot.transform.position = pos;
            explosionSpots.Add(spot);

        }

        Instantiate(missileLandingSpotPrefab);
    }

}