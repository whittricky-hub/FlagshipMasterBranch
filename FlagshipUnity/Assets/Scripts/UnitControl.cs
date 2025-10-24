using System.Collections.Generic;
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

    public static bool interactionLocked = false; 



    public BoardMask moveablePositions;
    public BoardMask attackablePositions;

    public Vector3Int Position{get => position; set{position = value; transform.position = value; /*transform.position = GridPlates.Instance.GetWorldCenterFromCell(value); */} }
    //value is a key word, it represent what you'll be changing

//    public Vector3Int Position
//{
//    get => position;
//    set
//    {
//        position = value;
//        // Convert the grid cell center to world space
//        transform.position = GridPlates.Instance.GetWorldCenterFromCell(value);
//    }
//}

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



    private void OnValidate() // TODO Figure out how to have multiple units and not have everything break - probably need to fix the hitboxes spawning correctly
    {
        //Position= position;      //unity can only access fields, not processes
        //^^ if in unity position is changed, Position will update with it
        if (moveablePositions != null)
        {
            //moveablePositions.Set(0, 0, true);
        }
    }


    private void OnMouseUp()
    {

        if (interactionLocked)
            return; // ignore clicks while in movement/attack selection mode

        Debug.Log(name); // isn't happening until I change something in unity, such as position?
        ActionBar.Instance.OnSelectUnit(this);  // Selecting the unit you've clicked on

        
        
    }

    public void InitiatePieceMovement()
    {
        interactionLocked = true;
        //GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, moveablePositions); // TODO Change 'moveablePositions' to not be one static location - change to where the unit already is

        var movePositions = new List<Vector3Int>();
        movePositions.Add(Position + new Vector3Int(1, 0, 0));
        movePositions.Add(Position + new Vector3Int(-1, 0, 0));
        movePositions.Add(Position + new Vector3Int(0, 1, 0));
        movePositions.Add(Position + new Vector3Int(0, -1, 0));

        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, movePositions);
    }

    public void MoveToPosition(Vector3Int pos) //TODO Fix the sprite and hitbox not being on a tile but on the inbetweens
    {
        //Can do animations and or sounds effects HERE 
        Position = pos;
        
    }

    public void InitiatePieceAttack()
    {
        interactionLocked = true;

        var attackPositions = new List<Vector3Int>();
        attackPositions.Add(Position + new Vector3Int(0, 0, 0));
        attackPositions.Add(Position + new Vector3Int(1, 0, 0));
        attackPositions.Add(Position + new Vector3Int(-1, 0, 0));
        attackPositions.Add(Position + new Vector3Int(0, 1, 0));
        attackPositions.Add(Position + new Vector3Int(0, -1, 0));


        GridPlates.Instance.DrawPlates(GridPlates.PlateType.ATTACK, attackPositions); // TODO Change 'attackablePositions' to react to where you click on the grid - then confirm after

    }

    public void AttackSelectedPosition(Vector3Int pos)
    {
        if (pos == Position /* && this.owner != owner*/)   //any instance of a unit is at pos and isn't owned by the current player)
            this.Health -= 1;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() //TODO Fix unit's hitboxes not being aligned at the start of the game - so you don't have to touch unitys UI for some reason/ for the game to update from outside the game
    {
        //Summon all of pieces to their respective starting positions
        cam = Camera.main;
        GridPlates.Instance.UnitSelected += UnitSelect; // this is an event that all units will be subsscribed to

        Position = position;

        var collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
            collider.enabled = true;
        }

    }

    private void UnitSelect() // TODO Fill this out so that you dont always have the unit's hitboxes on
    {
        //disable box collider for all units until an attack or move has taken place - then call UnitDeselect
    }

    private void UnitDeselect()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        
    }
}
