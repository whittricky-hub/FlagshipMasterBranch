using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;

/// <summary>
/// Displays the boxes/ tiles that are interacted with in the game
/// </summary>
public class GridPlates : Singleton<GridPlates>
{
    private Tilemap tilemap; // this is a field - a declaration of where an object can be stored
    //int x = 5     the 5 is the object, the x is the field storing said object
    [SerializeField] private TileBase movePlate; 
    [SerializeField] private TileBase attackPlate;
    [SerializeField] private TileBase missilePlate;



    Camera cam;

    public enum PlateType {MOVE, ATTACK, MISSILE }; //TODO: Add a Missile type and a tile in the Pallet Manager
    // TODO: Gotta make it so that there's more space on the board - and that all of the moveable spaces are within a set 'board'

    public event System.Action UnitSelected;
    public event System.Action UnitDeselected;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        tilemap = GetComponent<Tilemap>();

    }

    private void GridPlates_UnitSelected()
    {
        throw new System.NotImplementedException();

    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="platetype"></param>
    /// <param name="positions"></param>
    public void DrawPlates(PlateType platetype, IEnumerable<Vector3Int> positions) 
    {
        tilemap.ClearAllTiles();
        UnitSelected?.Invoke(); // When gridPlates are spawned, disable the colliders for the units

        

        foreach (Vector3Int position in positions)
        {

            var unitsToCompare = platetype == PlateType.ATTACK ? GameManager.Instance.ActivePlayer.aliveUnits : GameManager.Instance.AllLivingUnits; // If attacking, checking/ exclude your units, if not, continue as normal
                                                                                                                                                     //A unit on a tile about to drawn on is from a differnt team AND the tile about to be drawn is an attack tile, draw anyway
                                                                                                                                                     //if platetype == attack, go ahead and draw - but don't hurt your own units
                                                                                                                                                     // can attack empty tiles

            if (position.y <= -5 || position.y>=4 || position.x<=-5 ||position.x>=4) // checking for the grid border
                continue;
            if (unitsToCompare.Where(u => u != null).Select(u => u.Position).Contains(position) && platetype != PlateType.MISSILE)
            {
                continue;
            }
           
            tilemap.SetTile(position,PlateMap(platetype));
        }
    }

    private TileBase PlateMap(PlateType plateType) => plateType switch
    {
        PlateType.MOVE => movePlate,
        PlateType.ATTACK => attackPlate,
        PlateType.MISSILE => missilePlate,
        _ => throw new System.NotImplementedException()
    };

    public Vector3 GetWorldCenterFromCell(Vector3Int cell)
    {
        return tilemap.GetCellCenterWorld(cell);
    }

    public void OnMouseUp()
    {
        //SetPositionOfBoat(this);
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

       Vector3 mouseWorldPosition =cam.ScreenToWorldPoint(Input.mousePosition);
       Vector3Int cellPosition = tilemap.WorldToCell(mouseWorldPosition);        //Grabbing the position of your mouse, and converting it to the cells on the grid
                                                                                 //Debug.Log(var);

        //if move plate on the place you click
        if (tilemap.GetTile(cellPosition) == movePlate)
        {
            //Call the unit to move to cellPosition
            ActionBar.Instance.SelectedUnit.MoveToPosition(cellPosition);
            //Afterwards, delete the plates created
            //ActionBar.Instance.OnDeselectPiece();
            GameManager.Instance.ProgressTurn();



        }
        else if (tilemap.GetTile(cellPosition) == attackPlate)
        {
            ActionBar.Instance.SelectedUnit.AttackSelectedPosition(cellPosition);
            //ActionBar.Instance.OnDeselectPiece();
            //Afterwards, delete the plates created
            GameManager.Instance.ProgressTurn();


        }
        else if (tilemap.GetTile(cellPosition) == missilePlate)
        {
            ActionBar.Instance.SelectedUnit.AttackSurroundingPosition(cellPosition);
            // TODO: A2 Attack Explosion -  Where you click on the grid would create a "+" hurt box area (Drawing and actually attacking) at that position
            // TODO: A3 Distant Attack Time - Have the distant attack take a turn to apply the damage

            //ActionBar.Instance.OnDeselectPiece();
            GameManager.Instance.ProgressTurn();

        }


        ActionBar.Instance.SetVisualsFalse();
        ActionBar.Instance.OnDeselectPiece();
        //TODO: Fix this ^^ activating when clicking on the ActionBar Buttons - and get rid of it in each of the if/ else if statements
        UnitDeselected.Invoke();
        tilemap.ClearAllTiles();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
