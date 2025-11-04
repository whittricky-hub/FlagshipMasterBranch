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

    bool interactionLocked = false;

    Collider2D mycollider;


    public BoardMask moveablePositions;
    public BoardMask attackablePositions;
    //attackExplosionTiles
    //TODO: B1 Top Left Movement Square -  Fix it so that it doesn't always force the top left movement square to be on
    //TODO: D1 Fire Emblem Movement - Implement movement so that you need a clear path to your choosen position
    //TODO: D2a Boey Placing - Ships can place boeys
    //TODO: D2b Terrain obstacles - The Grid spawns with however many boeys that are pieces that cannot be moved by either player/ team
    //TODO: Z Subs Anchor Hook - Subs can choose to latch onto a ship above it, forcing both it and the ship to be locked out of movement
    public BoardMask missiablePositions;
    public BoardMask explosionRadius;

    public Vector3Int Position { get => position; set { position = value; transform.position = (Vector3)value+(Vector3)Vector2.one*.5f; } } 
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



    private void OnValidate() // TODO 1 Adding New Units Problems: When adding a new unit, it screws around with many things. How to add a new unit with it being able to control properly and not have other units freak out as well?
    {
        
        //TODO: 3 - Have a button that hides / shows certain units depending on what layer you're currently own
        Position = position;      //unity can only access fields, not processes
        //^^ if in unity position is changed, Position will update with it
        if (moveablePositions != null)
        {
            moveablePositions.Set(0, 0, true);
        }
    }




    private void OnMouseUp() 
    {
        //TODO: 2 - Fix not being able to click on units that aren't on z layer 0 - probably need to set z someplace different than the unity bar
        //if (interactionLocked)
        //    return; // ignore clicks while in movement/attack selection mode

        Debug.Log(name); // isn't happening until I change something in unity, such as position?
        ActionBar.Instance.OnSelectUnit(this);  // Selecting the unit you've clicked on



    }

    public void InitiatePieceMovement()
    {
        OnAUnitSelected();
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, moveablePositions.CenterPosition(Position)); 
        
    }

    public void MoveToPosition(Vector3Int pos)
    {
        //Can do animations and or sounds effects HERE 
        Position = pos;

    }

    public void InitiatePieceAttack()
    {

        OnAUnitSelected();
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.ATTACK, attackablePositions.CenterPosition(Position));


    }

    public void InitiateMissileAttack()
    {
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MISSILE, missiablePositions.CenterPosition(Position)); // TODO: Make it so that after you've selected the position for the missile, make it do damage across multiple squares - specifically according to the Explosion Radius BoardMask

    }


    public void AttackSelectedPosition(Vector3Int attackPos)
    {
        foreach(var livingUnit in GameManager.Instance.AllLivingUnits){
            if(livingUnit.Position == attackPos )
                livingUnit.Health -= 1;
        }
            
    }

    public void AttackSurroundingPosition(Vector3Int attackPos) // TODO: Implement to be the same as AttackSelectedPosition, but use the area defined by Explosion Radius BoardMasks
    {
        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            // manually setting the explosion radius
            if (attackPos == livingUnit.Position && attackPos.y == livingUnit.Position.y /*&& livingUnit.Team != this.Team*/) //Can get a unit at a position?
            //if (attackPos.x == livingUnit.Position.x && attackPos.y == livingUnit.Position.y)

                    //TODO Fix this^ method from hitting teammates - like, add a check to see if this.team is != to livingUnit.Position at attackPos or something alike

                    //explosionRadius.Contains(livingUnit.Position)) //Setting it with the BoardMask
                    livingUnit.Health -= 1;     //TODO (Add a different tile? - think it's getting confused as a ATTACK tile?)Issue of when you click the do a missile attack but click directly on a unit, it does damage to them instead of missing
        }                                   

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        ActionBar.Instance.SetSelectionVisualFalse();
        //TODO: C1 Z Axis  - Make it so that multiple pieces can only share a tile if their have different z positions
        cam = Camera.main;

        GridPlates.Instance.UnitSelected += OnAUnitSelected; // this is an event that all units will be subscribed to
        GridPlates.Instance.UnitDeselected += OnAUnitDeselected;

        Position = position;

        mycollider = GetComponent<Collider2D>();

        //if (collider != null)
        //{
        //    collider.enabled = false;
        //    collider.enabled = true;
        //}
    }

    

    private void OnDestroy()
    {
        GridPlates.Instance.UnitSelected -= OnAUnitSelected; 
        GridPlates.Instance.UnitDeselected -= OnAUnitDeselected;

    }


    private void OnAUnitSelected() 
    {
        //disable box collider for all units until an attack or move has taken place - then call UnitDeselect
        interactionLocked = true;
        mycollider.enabled = false;
        
        
    }

    public void OnAUnitDeselected()
    {
        interactionLocked = false;
        mycollider.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {


    }
}
