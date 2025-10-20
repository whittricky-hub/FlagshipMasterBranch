using UnityEngine;

/// <summary>
/// This file is the component that controls all the units of the game.
/// It control the literal control of the mouse, the health of the units,
/// the movement and allow attacking capabilities, etc.
/// Anything in the grid this code controls
/// </summary>
public class UnitControl : MonoBehaviour
{

    private PlayerState owner;
    Camera cam;


    public BoardMask moveablePositions;
    public BoardMask attackablePositions;

    public Vector3Int Position{get => position; set{position = value; transform.position = value;}}
    //value is a key word, it represent what you'll be changing

    //3 ints tied together
    [SerializeField]        //this is an attribute - specifically for position
    private Vector3Int position;     // will be referenced with the getter and setter
                                       // when you edit the property, it will transform the actually position of the unit

    // layers: 0 for sea level/ boats, -1 for subs/ underwater, +1 for sky/ planes 
    // No magic numbers!! Make these^^ constants

    public const int SEA_LEVEL = 0;
    public const int SKY = 1;
    public const int UNDERWATER = -1;

    public int Health = 3; // placeholder for each of the pieces health / how manys times a single piece can be hit by an attack



    private void OnValidate()
    {
        Position=position;      //unity can only access fields, not processes
        //^^ if in unity position is changed, Position will update with it
        if (moveablePositions != null)
        {
            //moveablePositions.Init();
        }
    }


    private void OnMouseUp()
    {

        //Debug.Log(name); // isn't happening until I change something in unity, such as position?
        ActionBar.Instance.OnSelectUnit(this);  // Selecting the unit you've clicked on

        
        
    }

    public void InitiatePieceMovement()
    {
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, moveablePositions); // TODO Change 'moveablePositions' to not be one static location - change to where the unit already is

    }

    public void MoveToPosition(Vector3Int pos)
    {
        //Can do animations and or sounds effects HERE 
        Position = pos;
        
    }

    public void InitiatePieceAttack()
    {
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.ATTACK, attackablePositions); // TODO Change 'attackablePositions' to react to where you click on the grid - then confirm after

    }

    public void AttackSelectedPosition(Vector3Int pos)
    {
        if (/*this.owner != owner**/ pos == Position)   //any instance of a unit is at pos and isn't owned by the current player)
            this.Health -= 1;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Summon all of pieces to their respective starting positions
        cam = Camera.main;


    }

    // Update is called once per frame
    void Update()
    {
        
        
    }
}
