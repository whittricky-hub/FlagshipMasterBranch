using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;
using static GridPlates;

/// <summary>
/// This file is the component that controls all the units of the game.
/// It control the literal control of the mouse, the health of the units,
/// the movement and allow attacking capabilities, etc.
/// Anything in the grid this code controls
/// </summary>
public class UnitControl : MonoBehaviour
{

    //TODO Priorities: Turns -> Timed explosion hits
    //TODO Priorities part 2: Title screen, a set board space

    private PlayerState owner;
    Camera cam;

    private Color transparentColor = new Color(1f, 1f, 1f, .15f);


    Collider2D mycollider;


    public BoardMask moveablePositions;
    public BoardMask attackablePositions;
    //TODO: Extra1 Fire Emblem Movement - Implement movement so that you need a clear path to your choosen position
    //TODO: C2 Boey Placing - Ships can place boeys
    //TODO: C1 Terrain obstacles - The Grid spawns with however many boeys that are pieces that cannot be moved by either player/ team
    //TODO: Extra2 Subs Anchor Hook - Subs can choose to latch onto a ship above it, forcing both it and the ship to be locked out of movement


    
    public BoardMask missiablePositions;
    public BoardMask explosionRadius;

    public Vector3Int Position { get => position; set { position = value; transform.position = (Vector3)value + new Vector3(0.5f, 0.5f, -0.1f); } } 
    //value is a key word, it represent what you'll be changing
  

    //3 ints tied together
    [SerializeField]        //this is an attribute - specifically for position
    private Vector3Int position;     // will be referenced with the getter and setter
                                     // when you edit the property, it will transform the actually position of the unit
    public int Team { get; set; } // Captial for properties
    public enum Teams { GOOD = 0, BAD = 1, NEUTRAL=2};
    public Teams TeamType;
    
    // layers: 0 for sea level/ boats, -1 for subs/ underwater, +1 for sky/ planes 

    //public const int SEA_LEVEL = 0;
    //public const int SKY = 1;
    //public const int UNDERWATER = -1;
    // No magic numbers!! Make these^^ constants
    //public int layer;
    public enum LayerType { UNDERWATER = -1, SEA_LEVEL = 0, SKY = 1};
    public LayerType UnitLayer;
    //public LayerType CurrentlySelectedLayer = LayerType.SEA_LEVEL;

    private bool isTransparent = false;
    private bool IsAUnitPerformingAction = false;

    


    public int Health = 3; // placeholder for each of the pieces health / how manys times a single piece can be hit by an attack


    private void OnValidate()
    {
        
        Position = position;      //unity can only access fields, not processes
        //^^ if in unity position is changed, Position will update with it
        if (moveablePositions != null)
        {
            moveablePositions.Set(0, 0, true);
        }
    }

    public void setTransparent(bool value)
    {
        isTransparent = value;
        checkColliderEnabled();
        if(value)
            this.GetComponentInChildren<SpriteRenderer>().color = transparentColor;
        else
            this.GetComponentInChildren<SpriteRenderer>().color = Color.white;

        

    }

    private void checkColliderEnabled()
    {
        Debug.Log("This is isTransparent = " + isTransparent);
        Debug.Log("This is IsAUnitPerformingAction = " + IsAUnitPerformingAction);
        mycollider.enabled = !isTransparent && !IsAUnitPerformingAction;
    }


    private void OnMouseUp() 
    {


        ActionBar.Instance.OnDeselectPiece();
        //if (interactionLocked)
        //    return; // ignore clicks while in movement/attack selection mode
        
        if (GameManager.Instance.ActivePlayer.aliveUnits.Contains(this))
        {
            Debug.Log(name); // isn't happening until I change something in unity, such as position?
            ActionBar.Instance.OnSelectUnit(this);  // Selecting the unit you've clicked on
        }
        

        else
        {
            Debug.Log("This unit isn't on your team!");     // TODO: This is fine for now, but do make it so that, later on/ after your done implementing everything and don't need to test stuff out anymore, that this makes it so that you can only control *your* units during your turn
            ActionBar.Instance.OnSelectedEnemyUnit(this);
        }


    }
    public void OnUnitDeath(UnitControl unit) // TODO Implement units dying
    {
        GridPlates.Instance.UnitPerformingAction -= unit.OnAUnitPerformingAction;
        GridPlates.Instance.UnitEndingAction -= unit.OnAUnitEndingAction;

        GameManager.Instance.players[unit.Team].aliveUnits.Remove(unit);

        if (unit.Team >= 0)
            GameManager.Instance.players[unit.Team].aliveUnits.Remove(unit);
        else
            GameManager.Instance.neutralUnits.Remove(unit);
        if (unit.UnitLayer == LayerType.SEA_LEVEL && unit.TeamType != Teams.NEUTRAL)
            SpawnControl.Instance.SpawnBooey(unit.Position);

        Destroy(unit.gameObject);

        Debug.Log($"Unit {unit.name} died. Booey spawned at {unit.Position}");
        //if (unit.UnitLayer == LayerType.SEA_LEVEL)
        //    SpawnControl.Instance.SpawnBooey(this.position);

        //unit.gameObject.SetActive(false);
        //Debug.Log("A unit should have died");
            //replace it's position with a boey
                //if the unit was on SKY plane put it on the plane belwo but only if there isn't a unit already there
    }

    //New script - prob singleton, attach prefabs (enum for boey, missle, ...)
    //Allows spawning of units, missile, etc.
    //has method that takes in vector3int for position, enum for what to spawn

    //Missile control scirpt that handles the beahvior of missiles and also counts how many turns it takes to deal it's damage
        //will have to figure out how to give it it's own grid plates that don't dissapear whenever grid plates are cleared

    public void InitiatePieceMovement()
    {
        OnAUnitPerformingAction();
        
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MOVE, movementFilterer()); 
        //filter out all moveablePosition *on that layer* where there is a unit
    }

    private IEnumerable<Vector3Int> movementFilterer()
    {
        var unitsToCompare = GameManager.Instance.AllLivingUnits.Where(u => u.UnitLayer == UnitLayer); //getting all units that match *this* units current layer

        foreach (var pos in moveablePositions.CenterPosition(Position))
        {
            if (!unitsToCompare.Where(u => u != null).Select(u => u.Position).Contains(pos))
                yield return pos;

        }



    }

    public void MoveToPosition(Vector3Int pos)
    {
        //Can do animations and or sounds effects HERE 
        Position = pos;

    }

    public void InitiatePieceAttack()
    {

        OnAUnitPerformingAction();
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.ATTACK, attackablePositions.CenterPosition(Position)); //TODO Make it so it checks if other units are on the same layer or not - if not, they can spawn a grid plate there


    }

    public void InitiateMissileAttack()
    {
        OnAUnitPerformingAction();
        GridPlates.Instance.DrawPlates(GridPlates.PlateType.MISSILE, missiablePositions.CenterPosition(Position)); 
    }


    public void AttackSelectedPosition(Vector3Int attackPos)
    {
        List<UnitControl> unitsToKill = new List<UnitControl>();

        foreach(var livingUnit in GameManager.Instance.AllLivingUnits){
            if (livingUnit == null)
                continue;
            if(livingUnit.Position == attackPos && livingUnit.UnitLayer == this.UnitLayer && livingUnit.TeamType != this.TeamType ) // checks to see if the position of the ATTACK GridPlate selected, the layer of the attacking unit to the unit being attacked, and the teams of the two units are each the same / not the same in regards to the teams
                livingUnit.Health -= 1;
            if (livingUnit.Health <= 0)
            {
                unitsToKill.Add(livingUnit);

            }

        }
        foreach (var u in unitsToKill)
            OnUnitDeath(u);
            
    }

    public void AttackSurroundingPosition(Vector3Int attackPos)
    {
        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.Position == attackPos && livingUnit.UnitLayer == this.UnitLayer)
            { // TODO: Fix this from *not* doing friendly fire


                //explosionRadius.Contains(livingUnit.Position)) //Setting it with the BoardMask
                livingUnit.Health -= 1;
                if (livingUnit.Health <= 0)
                {
                    livingUnit.gameObject.SetActive(false);     //TODO Make a 'debris' field and spawn it at that livingUnit's last position
                    Debug.Log("A unit should have died");
                }

            }
        }                                   

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        ActionBar.Instance.SetVisualsFalse();
        //ActionBar.Instance.SeaLevelButton();
        
        cam = Camera.main;

        GridPlates.Instance.UnitEndingAction += OnAUnitEndingAction;
        GridPlates.Instance.UnitPerformingAction += OnAUnitPerformingAction; // this is an event that all units will be subscribed to

        Position = position;

        mycollider = GetComponent<Collider2D>();
        mycollider.enabled = true;


    }
    //void OnDrawGizmos()
    //{
    //    if (mycollider == null)
    //        mycollider = GetComponent<Collider2D>();

    //    if (mycollider != null)
    //    {
    //        Gizmos.color = Color.green;
    //        Gizmos.DrawWireCube(mycollider.bounds.center, mycollider.bounds.size);
    //    }
    //}



    private void OnDestroy()
    {
        GridPlates.Instance.UnitPerformingAction -= OnAUnitPerformingAction;
        GridPlates.Instance.UnitEndingAction -= OnAUnitEndingAction;

    }

    private void OnDisable()
    {

        if (GridPlates.Instance != null)
        {
            GridPlates.Instance.UnitPerformingAction -= OnAUnitPerformingAction;
            GridPlates.Instance.UnitEndingAction -= OnAUnitEndingAction;
        }
    }



    private void OnAUnitPerformingAction() 
    {
        //disable box collider for all units until an attack or move has taken place - then call UnitDeselect
        IsAUnitPerformingAction = true;
        checkColliderEnabled();



    }

    public void OnAUnitEndingAction()
    {
        IsAUnitPerformingAction=false;
        checkColliderEnabled();
    }

   

    // Update is called once per frame
    void Update()
    {


    }
}
