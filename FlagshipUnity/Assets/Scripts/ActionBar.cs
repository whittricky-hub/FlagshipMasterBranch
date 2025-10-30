using UnityEngine;

public class ActionBar : Singleton<ActionBar>
{
    //Singleton = one instance of actionBar class
    //^^ the class only has one instance - could have static stuff that points to that one instance
    //Purpose: Display health of a piece you've clicked on and show the actions that piece can take : moving and attacking/ sending missile
    //
    public GameObject buttonPanel;      
    private UnitControl selectedUnit;   //field
    public UnitControl SelectedUnit => selectedUnit; //property - has get permissions only

  

    public void MoveButton()
    {
        selectedUnit.InitiatePieceMovement();

    }

    public void AttackButton()
    {
        selectedUnit.InitiatePieceAttack(); 
    }

    public void MissileButton()
    {
        selectedUnit.InitiateMissileAttack();
    }

    /// <summary>
    /// Shows the the actions from the actionBar for that specific piece
    /// </summary>
    /// <param name="piece"></param>
    public void OnSelectUnit(UnitControl unit)
    {
        buttonPanel.SetActive(true);
        selectedUnit = unit;
    }

    public void OnDeselectPiece()
    {
        //make button panel disappear
        buttonPanel.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
