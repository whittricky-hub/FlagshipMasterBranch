using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// This will be the manager of global events surrounding the game of Flagship, including 
/// but not limited to turns, the status of game over, or starting a new game, etc.
/// </summary>
public class GameManager : Singleton<GameManager>       //this end part makes this a singleton
{
    //this should handle the phase of the game
    //turns, gameover states        etc. global stuff
    //shouldn't keep track of pieces, the board

    //want the pieces to keep track of their position, not the board or the game doing that

    //turns - always 2 players, but the players may take multiple actions during one turn

    //Select is getting a list of every unit for every player - select many merges them all together into one list
    public List<UnitControl> neutralUnits = new List<UnitControl>();
    //public IEnumerable<UnitControl> AllLivingUnits=>players.Select(p=>p.aliveUnits).SelectMany(u=>u);

    public IEnumerable<UnitControl> AllLivingUnits => players.SelectMany(position => position.aliveUnits).Concat(neutralUnits);

    public PlayerState[] players;



    int activePlayerIndex = 0;      //Number to track what player is active

    int actionsTaken = 0;
    public PlayerState ActivePlayer => players[activePlayerIndex]; //implements the get function - lambda expression

    public void ProgressTurn()
    {
        actionsTaken++; //TODO Display how manys actions you have left for your turn
        if (actionsTaken == 2)
        {
            activePlayerIndex++; //TODO Display who's turn it is
            actionsTaken = 0;
        }
        if (activePlayerIndex >= 2)
            activePlayerIndex = 0;          //works the same way as before, but allows future changes
    }

    public void StartGame()
    {
        for (int i = 0; i < players.Length; i++) 
        {
            PlayerState player = players[i];
            foreach (var unit in player.aliveUnits)
            {
                //looping through all units - get the
                unit.Team = i;
            }

            //for each player, assign each player controls (and units)
        }
    }

    

}
