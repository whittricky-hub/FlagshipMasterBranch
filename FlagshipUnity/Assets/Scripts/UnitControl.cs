using System.Collections.Generic;
using System.Linq;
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

    new Collider2D collider;


    public BoardMask moveablePositions;
    public BoardMask attackablePositions;
    //attackExplosionTiles

    public Vector3Int Position { get => position; set { position = value; transform.position = (Vector3)value+(Vector3)Vector2.one*.5f; } } // TODO A2 Fix the sprite and hitbox not being on a tile but on the inbetweens 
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
    public int Team { get; set; } // Captial for properties

    // layers: 0 for sea level/ boats, -1 for subs/ underwater, +1 for sky/ planes 
    // No magic numbers!! Make these^^ constants

    public const int SEA_LEVEL = 0;
    public const int SKY = 1;
    public const int UNDERWATER = -1;

    public int Health = 3; // placeholder for each of the pieces health / how manys times a single piece can be hit by an attack



    private void OnValidate() // TODO A3 Figure out how to have multiple units and not have everything break
    {
        Position = position;      //unity can only access fields, not processes
        //^^ if in unity position is changed, Position will update with it
        if (moveablePositions != null)
        {
            moveablePositions.Set(0, 0, true);
        }
    }


    private void OnMouseUp() //TODO C1: If you click on just the grid (aka not a unit or a move/ attack plates), cancel anthing you were once doing (That being remove the plates)
    {

        if (interactionLocked)
            return; // ignore clicks while in movement/attack selection mode

        Debug.Log(name); // isn't happening until I change something in unity, such as position?
        ActionBar.Instance.OnSelectUnit(this);  // Selecting the unit you've clicked on



    }

    public void InitiatePieceMovement()
    {
        OnAUnitSelected();
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, moveablePositions.CenterPosition(Position)); // TODO Change 'moveablePositions' to not be one static location - change to where the unit already is
        
    }

    public void MoveToPosition(Vector3Int pos)
    {
        //Can do animations and or sounds effects HERE 
        Position = pos;

    }

    public void InitiatePieceAttack()
    {

        OnAUnitSelected();
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.ATTACK, attackablePositions.CenterPosition(Position)); // TODO Change 'moveablePositions' to not be one static location - change to where the unit already is

       
    }

    public void AttackSelectedPosition(Vector3Int attackPos)
    {
        foreach(var livingUnit in GameManager.Instance.AllLivingUnits){
            if(livingUnit.Position == attackPos)
                livingUnit.Health -= 1;
        }
            
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //TODO D1: Summon all of pieces to their respective starting positions - including z
        //TODO D2: Make it so that multiple pieces can only share a tile if their have different z positions
        cam = Camera.main;

        GridPlates.Instance.UnitSelected += OnAUnitSelected; // this is an event that all units will be subscribed to
        GridPlates.Instance.UnitDeselected += OnAUnitDeselected;

        Position = position;

        collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
            collider.enabled = true;
        }

        

    }



    private void OnAUnitSelected() // TODO A1 Fill this out so that you dont always have the unit's hitboxes on
    {
        //disable box collider for all units until an attack or move has taken place - then call UnitDeselect
        interactionLocked = true;
        collider.enabled = false;
        
        
    }

    public void OnAUnitDeselected()
    {
        interactionLocked = false;
        collider.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {


    }
}
