using UnityEngine;

public class ActionBar : Singleton<ActionBar>
{
    //Singleton = one instance of actionBar class
    //^^ the class only has one instance - could have static stuff that points to that one instance
    //Purpose: Display health of a piece you've clicked on and show the actions that piece can take : moving and attacking/ sending missile
    //
    public GameObject buttonPanel;      
    private UnitControl selectedUnit;   //field
    public Transform selectionVisual;
    public UnitControl SelectedUnit => selectedUnit; //property - has get permissions only


    public void MoveButton()
    {
        selectedUnit.InitiatePieceMovement();
        selectionVisual.gameObject.SetActive(true);



    }

    public void AttackButton()
    {
        selectedUnit.InitiatePieceAttack();
        selectionVisual.gameObject.SetActive(true);

    }

    public void MissileButton()
    {
        selectedUnit.InitiateMissileAttack();
        selectionVisual.gameObject.SetActive(true);

    }

    /// <summary>
    /// Shows the the actions from the actionBar for that specific piece
    /// </summary>
    /// <param name="piece"></param>
    public void OnSelectUnit(UnitControl unit)
    {
        buttonPanel.SetActive(true);
        selectedUnit = unit;
        selectionVisual.gameObject.SetActive(true); //TODO Make it so that it isn't theer when the game starts
        selectionVisual.position = unit.Position; // TODO Change to be slightly to the right and up (to actually match the unit's image position)

    }

    public void OnDeselectPiece()
    {
        //make button panel disappear
        buttonPanel.SetActive(false);
        selectionVisual.gameObject.SetActive(false);

    }
    public void SetSelectionVisualFalse() 
    {
        selectionVisual.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
