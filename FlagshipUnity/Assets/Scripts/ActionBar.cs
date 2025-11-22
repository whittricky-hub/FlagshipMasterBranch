using System.Linq;
using UnityEngine;

public class ActionBar : Singleton<ActionBar>
{
    //Singleton = one instance of actionBar class
    //^^ the class only has one instance - could have static stuff that points to that one instance
    //Purpose: Display health of a piece you've clicked on and show the actions that piece can take : moving and attacking/ sending missile
    //
    public GameObject buttonPanel;      
    private UnitControl selectedUnit = null;   //field
    public Transform selectionVisual;
    public Transform healthVisual;
    public Transform healthVisual2;
    public Transform healthVisual3;
    public Transform BrokenShipVisual; // TODO :: Extra, add a end turn and undo button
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

    public void SkyButton()
    {
        selectedUnit = null;
        selectionVisual.gameObject.SetActive(false);
        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.UnitLayer != UnitControl.LayerType.SKY)
                livingUnit.GetComponent<SpriteRenderer>().enabled = false;
            else
                livingUnit.GetComponent<SpriteRenderer>().enabled = true;
        }
    }

    public void SeaLevelButton()
    {
        selectedUnit = null;
        selectionVisual.gameObject.SetActive(false);

        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.UnitLayer != UnitControl.LayerType.SEA_LEVEL)
                livingUnit.GetComponent<SpriteRenderer>().enabled = false; // TODO - make it so that they are HIDDEN (and cant be clicked on), not full on not active
            else
                livingUnit.GetComponent<SpriteRenderer>().enabled = true;
        }
    }

    public void UnderwaterButton()
    {
        selectedUnit = null;
        selectionVisual.gameObject.SetActive(false);

        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.UnitLayer != UnitControl.LayerType.UNDERWATER)
                livingUnit.GetComponent<SpriteRenderer>().enabled = false;
            else
                livingUnit.GetComponent<SpriteRenderer>().enabled = true; ;
        }
    }

    /// <summary>
    /// Shows the the actions from the actionBar for that specific piece
    /// </summary>
    /// <param name="piece"></param>
    public void OnSelectUnit(UnitControl unit)      //TODO Add indicator of whose turn it is and what unit is selected
    {
        //buttonPanel.SetActive(true);
        selectedUnit = unit;
        selectionVisual.gameObject.SetActive(true); 
        selectionVisual.position = (Vector3)unit.Position + (Vector3)Vector2.one*.5f;
        if (selectedUnit.Health == 3)
        {
            healthVisual.gameObject.SetActive(true);
            healthVisual2.gameObject.SetActive(true);
            healthVisual3.gameObject.SetActive(true);
        }
        if (selectedUnit.Health == 2)
        {
            healthVisual.gameObject.SetActive(true);
            healthVisual2.gameObject.SetActive(true);
        }
        if (selectedUnit.Health == 1)
        {
            healthVisual.gameObject.SetActive(true);

        }
    }
    public void OnSelectedEnemyUnit(UnitControl unit)
    {
        selectedUnit = unit;
        selectionVisual.gameObject.SetActive(false);
        if (selectedUnit.Health == 3)
        {
            healthVisual.gameObject.SetActive(true);
            healthVisual2.gameObject.SetActive(true);
            healthVisual3.gameObject.SetActive(true);
        }
        if (selectedUnit.Health == 2)
        {
            healthVisual.gameObject.SetActive(true);
            healthVisual2.gameObject.SetActive(true);
        }
        if (selectedUnit.Health == 1)
        {
            healthVisual.gameObject.SetActive(true);
        }
        selectedUnit = null;
    }

    public void OnDeselectPiece()
    {
        //make button panel disappear
        //buttonPanel.SetActive(false);      only makes the move button dissappear?
        selectionVisual.gameObject.SetActive(false);
        healthVisual.gameObject.SetActive(false);
        healthVisual3.gameObject.SetActive(false);
        healthVisual.gameObject.SetActive(false);


        selectedUnit = null;

    }
    public void SetVisualsFalse() 
    {
        selectionVisual.gameObject.SetActive(false);
        healthVisual.gameObject.SetActive(false);
        healthVisual3.gameObject.SetActive(false);
        healthVisual2.gameObject.SetActive(false);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
