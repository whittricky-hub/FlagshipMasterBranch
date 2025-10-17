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

    public BoardMask moveablePositions;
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


        ActionBar.Instance.OnSelectUnit(this);  // Selecting the unit you've clicked on

        Debug.Log(name);
        
    }

    public void InitiatePieceMovement()
    {
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, moveablePositions);

    }

    public void MoveToPosition(Vector3Int pos)
    {
        //Can do animations and or sounds effects HERE 
        Position = pos;
        
    }

    public void InitiatePieceAttack()
    {
        //GridPlates.Instance.DrawPlates(GridPlates.PlateType.ATTACK, attackablePositions);

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Summon all of pieces to their respective starting positions

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
