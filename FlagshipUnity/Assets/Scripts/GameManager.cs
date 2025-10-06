using UnityEngine;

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

    public PlayerState[] players;

    int activePlayerIndex = 0;      //Number ot track what player is active
    public PlayerState ActivePlayer => players[activePlayerIndex]; //implements the get function - lambda expression

    public void ProgressTurn()
    {
       activePlayerIndex++;
        if (activePlayerIndex >= players.Length)
            activePlayerIndex = 0;          //works the same way as before, but allows future changes
    }




}
