using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//Change name "game" to be gameManager - be specific, be easy to understand
//Want to be a singleton

public class Game : MonoBehaviour       //Monobehavior = base class of a component/ unity item
{
    //Reference from Unity IDE
    public GameObject chesspiece;

    //Matrices needed, positions of each of the GameObjects
    //Also separate arrays for the players in order to easily keep track of them all
    //Keep in mind that the same objects are going to be in "positions" and "playerBlack"/"playerWhite"
    private GameObject[,] positions = new GameObject[8, 8];
    private GameObject[] playerBlack = new GameObject[16];
    private GameObject[] playerWhite = new GameObject[16];

    //current turn
    private string currentPlayer = "white";

    //Game Ending
    private bool gameOver = false;

    /// <summary>
    /// On startup, fill the arrays playerBlack and PlayerWhite with GameObjects.
    /// Each of these game objects will hold a title (the name of the piece) and it's respective x and y postition. 
    /// Afterwards, it sets the given starting position of all of the pieces
    /// </summary>
    public void Start()
    {
        playerWhite = new GameObject[] { CreatePiece("white_rook", 0, 0), CreatePiece("white_knight", 1, 0),
            CreatePiece("white_bishop", 2, 0), CreatePiece("white_queen", 3, 0), CreatePiece("white_king", 4, 0),
            CreatePiece("white_bishop", 5, 0), CreatePiece("white_knight", 6, 0), CreatePiece("white_rook", 7, 0),
            CreatePiece("white_pawn", 0, 1), CreatePiece("white_pawn", 1, 1), CreatePiece("white_pawn", 2, 1),
            CreatePiece("white_pawn", 3, 1), CreatePiece("white_pawn", 4, 1), CreatePiece("white_pawn", 5, 1),
            CreatePiece("white_pawn", 6, 1), CreatePiece("white_pawn", 7, 1) };
        playerBlack = new GameObject[] { CreatePiece("black_rook", 0, 7), CreatePiece("black_knight",1,7),
            CreatePiece("black_bishop",2,7), CreatePiece("black_queen",3,7), CreatePiece("black_king",4,7),
            CreatePiece("black_bishop",5,7), CreatePiece("black_knight",6,7), CreatePiece("black_rook",7,7),
            CreatePiece("black_pawn", 0, 6), CreatePiece("black_pawn", 1, 6), CreatePiece("black_pawn", 2, 6),
            CreatePiece("black_pawn", 3, 6), CreatePiece("black_pawn", 4, 6), CreatePiece("black_pawn", 5, 6),
            CreatePiece("black_pawn", 6, 6), CreatePiece("black_pawn", 7, 6) };

        //Set all piece positions on the positions board
        for (int i = 0; i < playerBlack.Length; i++)
        {
            SetPosition(playerBlack[i]);
            SetPosition(playerWhite[i]);
        }
    }

    /// <summary>
    /// Creates and returns the game oject chesspiece that holds a name, x position, and y position
    /// </summary>
    /// <param name="name"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public GameObject CreatePiece(string name, int x, int y)
    {
        GameObject obj = Instantiate(chesspiece, new Vector3(0, 0, -1), Quaternion.identity);
        Chessman cm = obj.GetComponent<Chessman>(); //We have access to the GameObject, we need the script
        cm.name = name; //This is a built in variable that Unity has, so we did not have to declare it before
        cm.SetXBoard(x);
        cm.SetYBoard(y);
        cm.Activate(); //It has everything set up so it can now Activate()
        return obj;
    }

    /// <summary>
    /// Sets the position of the given piece on the array 'positions' (which represents everything on the board
    /// </summary>
    /// <param name="obj"></param>
    public void SetPosition(GameObject obj)
    {
        Chessman cm = obj.GetComponent<Chessman>();

        //Overwrites either empty space or whatever was there
        positions[cm.GetXBoard(), cm.GetYBoard()] = obj;
    }

    public void SetPositionEmpty(int x, int y)
    {
        positions[x, y] = null;
    }

    /// <summary>
    /// Returns the position of a object
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public GameObject GetPosition(int x, int y)
    {
        return positions[x, y];
    }

    /// <summary>
    /// Checks to see if a position is legally on the board or not
    /// In code terms, checks if the position would be within the array or not
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public bool IsPositionOnBoard(int x, int y)
    {
        if (x < 0 || y < 0 || x >= positions.GetLength(0) || y >= positions.GetLength(1)) return false;
        return true;
    }

    public string GetCurrentPlayer()
    {
        return currentPlayer;
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void NextTurn()
    {
        if (currentPlayer == "white")
        {
            currentPlayer = "black";
        }
        else
        {
            currentPlayer = "white";
        }
    }

    public void Update()
    {
        if (gameOver == true && Input.GetMouseButtonDown(0))
        {
            gameOver = false;

            //Using UnityEngine.SceneManagement is needed here
            SceneManager.LoadScene("Game"); //Restarts the game by loading the scene over again
        }
    }

    
}
