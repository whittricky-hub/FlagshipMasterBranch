//using UnityEngine;
//using UnityEditor;


//[CustomPropertyDrawer(typeof(BoardMask))]  // This is A Property
//public class BoardMaskDrawer : PropertyDrawer
//    //this is a custom file to tell the editor to display a custom ui for anything with teh BoardMask
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        var rowsProp = property.FindPropertyRelative("rows");
//        float cellSize = 20f;
//        return (rowsProp.intValue * cellSize) + EditorGUIUtility.singleLineHeight;
//    }
//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        var rowsProp = property.FindPropertyRelative("rows");
//        var columnsProp = property.FindPropertyRelative("columns");
//        var boolGridProp = property.FindPropertyRelative("boolGrid");
//        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive),label); // this is all to physically display text in unity 0.0

//        int rows = rowsProp.intValue;
//        int columns = columnsProp.intValue;

//        float cellSize = 20f;
//        Rect gridRect = new Rect(position.x, position.y, columns*cellSize, rows*cellSize);  //made a rectangle to draw the board in

//        for (int i = 0;i < rows; i++)
//        {

//            for (int j = 0; j < columns; j++)
//            {
//                int index = i*columns + j; // index in the 1D array
//                if (index < boolGridProp.arraySize)
//                {
//                    SerializedProperty gridProp = boolGridProp.GetArrayElementAtIndex(index);
//                    Rect cellRect = new Rect(gridRect.x + j * cellSize,gridRect.y+i*cellSize, cellSize, cellSize);  //the rectangle *within the rectangle
//                    gridProp.boolValue = EditorGUI.Toggle(cellRect, gridProp.boolValue);    //toggle box

//                }
//            }
//        }




//        EditorGUI.EndProperty();
//    }

//-------------------------------

using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(BoardMask))]
public class BoardMaskDrawer : PropertyDrawer
{
    private const float CellSize = 20f;
    private const float ScrollHeight = 200f; // Max visible grid area

    // Keep track of scroll position per-property
    private Vector2 scroll;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // Get props
        var rowsProp = property.FindPropertyRelative("rows");
        var colsProp = property.FindPropertyRelative("cols");
        var valuesProp = property.FindPropertyRelative("values");

        // Draw foldout
        property.isExpanded = EditorGUI.Foldout(
            new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight),
            property.isExpanded,
            label,
            true
        );

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;

            // Row + Col fields
            Rect rowField = new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + 2, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(rowField, rowsProp);

            Rect colField = new Rect(position.x, rowField.y + EditorGUIUtility.singleLineHeight + 2, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(colField, colsProp);

            int rows = Mathf.Max(1, rowsProp.intValue);
            int cols = Mathf.Max(1, colsProp.intValue);
            valuesProp.arraySize = rows * cols;

            // Grid area
            float gridHeight = rows * CellSize;
            float gridWidth = cols * CellSize;

            Rect scrollViewRect = new Rect(position.x, colField.y + EditorGUIUtility.singleLineHeight + 4, position.width, ScrollHeight);
            Rect contentRect = new Rect(0, 0, gridWidth, gridHeight);

            scroll = GUI.BeginScrollView(scrollViewRect, scroll, contentRect);

            // Draw grid checkboxes
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int idx = r * cols + c;
                    SerializedProperty valProp = valuesProp.GetArrayElementAtIndex(idx);

                    Rect cellRect = new Rect(c * CellSize, r * CellSize, CellSize, CellSize);
                    valProp.boolValue = EditorGUI.Toggle(cellRect, valProp.boolValue);
                }
            }

            GUI.EndScrollView();

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (!property.isExpanded)
            return EditorGUIUtility.singleLineHeight;

        var rowsProp = property.FindPropertyRelative("rows");
        int rows = Mathf.Max(1, rowsProp.intValue);
        float gridHeight = rows * CellSize;

        // height = foldout + 2 fields + scroll area
        return EditorGUIUtility.singleLineHeight // foldout
             + (EditorGUIUtility.singleLineHeight + 2) * 2 // rows + cols
             + 4
             + Mathf.Min(gridHeight, ScrollHeight); // show scroll height max
    }

}
