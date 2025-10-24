using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Displays the boxes/ tiles that are interacted with in the game
/// </summary>
public class GridPlates : Singleton<GridPlates>
{
    private Tilemap tilemap; // this is a field - a declaration of where an object can be stored
    //int x = 5     the 5 is the object, the x is the field storing said object
    [SerializeField] private TileBase movePlate; 
    [SerializeField] private TileBase attackPlate;

    Camera cam;

    public enum PlateType {MOVE, ATTACK };

    public event System.Action UnitSelected;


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
        foreach (Vector3Int position in positions)
        {
            tilemap.SetTile(position,PlateMap(platetype));
        }
    }

    private TileBase PlateMap(PlateType plateType) => plateType switch
    {
        PlateType.MOVE => movePlate,
        PlateType.ATTACK => attackPlate,
        _ => throw new System.NotImplementedException()
    };

    public Vector3 GetWorldCenterFromCell(Vector3Int cell)
    {
        return tilemap.GetCellCenterWorld(cell);
    }

    public void OnMouseUp()
    {
        //SetPositionOfBoat(this);

       Vector3 mouseWorldPosition =cam.ScreenToWorldPoint(Input.mousePosition);
       Vector3Int cellPosition = tilemap.WorldToCell(mouseWorldPosition);        //Grabbing the position of your mouse, and converting it to the cells on the grid
       //Debug.Log(var);

        //if move plate on the place you click
        if (tilemap.GetTile(cellPosition) == movePlate)
        {
            //Call the unit to move to cellPosition
            ActionBar.Instance.SelectedUnit.MoveToPosition(cellPosition);    
            //Afterwards, delete the plates created
            tilemap.ClearAllTiles();
            UnitControl.interactionLocked = false;

        }
        if (tilemap.GetTile(cellPosition) == attackPlate)
        {
             
            ActionBar.Instance.SelectedUnit.AttackSelectedPosition(cellPosition); // TODO B2 Where you click on the grid would create a "+" symbol (Drawing and actually attacking) at that position
            
            //Afterwards, delete the plates created
            tilemap.ClearAllTiles();
            UnitControl.interactionLocked = false;

        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
