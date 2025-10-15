using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;


public class GridPlates : Singleton<GridPlates>
{
    private Tilemap tilemap; // this is a field
    [SerializeField] private TileBase movePlate;
    [SerializeField] private TileBase attackPlate;
    public enum PlateType {MOVE, ATTACK };


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        for (int i = -4; i < 4; i++)
        {
            for (int j = -4; j < 4; j++)
            {
                Vector3Int temp = new Vector3Int(i, j, 0);
                tilemap = GetComponent<Tilemap>();
                tilemap.SetTile(temp, movePlate);
            }
        }
    }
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
