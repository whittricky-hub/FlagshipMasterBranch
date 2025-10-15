using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

//[System.Serializable] // allows this to be edited in unity

//public class BoardMask      //Making a mask / aka a grid with binary values of the grid squares
//{
//    public int rows = 4;
//    public int columns = 4;
//    public bool[] boolGrid;


//    public bool Get(int x, int y)
//    {
//        return boolGrid[x * rows + y];  //

//    }
//    public void Set(int x, int y, bool value)
//    {
//         boolGrid[x * rows + y] = value;  // the math is to figure out the specifica index in the emulated grid

//    }
//    public void Init()
//    {
//        if(boolGrid == null || boolGrid.Length!= rows*columns) // if the 2d grid doesn't match the 2d grid, it's time to re-initialize
//        {
//            boolGrid = new bool[rows*columns];
//        }
//    }
///--------------------------------
///using UnityEngine;



/// <summary>
/// This is all to make it so that in unity, as part of the unit control component,
/// I can quickly mark when a unit will be allowed to move
/// </summary>
[System.Serializable]
public class BoardMask : IEnumerable<Vector3Int>        // board mask is a colelction of points we can go to

{
    public int rows = 4;
    public int cols = 4;
    public bool[] values;

    public void EnsureSize()
    {
        int targetSize = rows * cols;
        if (values == null || values.Length != targetSize)
        {
            bool[] newValues = new bool[targetSize];
            if (values != null)
            {
                for (int i = 0; i < Mathf.Min(values.Length, newValues.Length); i++)
                    newValues[i] = values[i];
            }
            values = newValues;
        }
    }

    public bool Get(int r, int c) => values[r * cols + c];

    /// <summary>
    /// Iterates through every point in the grid
    /// </summary>
    /// <returns></returns>
    /// <exception cref="System.NotImplementedException"></exception>
    public IEnumerator<Vector3Int> GetEnumerator()  // one function - from an interface "IEnumerator" -  that can return multiple times
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int idx = r * cols + c;
                if (values[idx])
                {
                    yield return new Vector3Int(c, r, 0); // yield: stop what you're doing, return this value, come back later
                }
            }
        }
    }

    public void Set(int r, int c, bool v) => values[r * cols + c] = v;

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();

    }
}


