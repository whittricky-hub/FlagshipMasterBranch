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
    // TODO :: Extra, add a end turn and undo button
    public UnitControl SelectedUnit => selectedUnit; //property - has get permissions only

    
    public void MoveButton()
    {
        selectedUnit.InitiatePieceMovement();
        selectionVisual.GetComponent<SpriteRenderer>().enabled = true;
    }

    public void AttackButton()
    {
        selectedUnit.InitiatePieceAttack();
        selectionVisual.GetComponent<SpriteRenderer>().enabled = true;
    }

    public void MissileButton()
    {
        selectedUnit.InitiateMissileAttack();
        selectionVisual.GetComponent<SpriteRenderer>().enabled = true;
    }

    public void SkyButton()
    {
        selectedUnit = null;
        selectionVisual.GetComponent<SpriteRenderer>().enabled = false;
        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.UnitLayer != UnitControl.LayerType.SKY)
            {
                livingUnit.GetComponentInChildren<SpriteRenderer>().enabled = false;
                livingUnit.GetComponent<BoxCollider2D>().enabled = false;
            }

            else
            {
                livingUnit.GetComponentInChildren<SpriteRenderer>().enabled = true;
                livingUnit.GetComponent<BoxCollider2D>().enabled = true;
            }

        }
    }

    public void SeaLevelButton()
    {
        selectedUnit = null;
        selectionVisual.GetComponent<SpriteRenderer>().enabled = false;

        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.UnitLayer != UnitControl.LayerType.SEA_LEVEL)
            {
                livingUnit.GetComponentInChildren<SpriteRenderer>().enabled = false;
                livingUnit.GetComponent<BoxCollider2D>().enabled = false;
            }

            // TODO - make it so that they are HIDDEN (and cant be clicked on), not full on not active
            else
            {
                livingUnit.GetComponentInChildren<SpriteRenderer>().enabled = true;
                livingUnit.GetComponent<BoxCollider2D>().enabled = true;
            }

        }
    }

    public void UnderwaterButton()
    {
        selectedUnit = null;
        selectionVisual.GetComponent<SpriteRenderer>().enabled = false;

        foreach (var livingUnit in GameManager.Instance.AllLivingUnits)
        {
            if (livingUnit.UnitLayer != UnitControl.LayerType.UNDERWATER)
            {
                livingUnit.GetComponentInChildren<SpriteRenderer>().enabled = false;
                livingUnit.GetComponent<BoxCollider2D>().enabled = false;
            }
            else
            {
                livingUnit.GetComponentInChildren<SpriteRenderer>().enabled = true;
                livingUnit.GetComponent<BoxCollider2D>().enabled = true;
            }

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
        selectionVisual.GetComponent<SpriteRenderer>().enabled = true;
        selectionVisual.position = (Vector3)unit.Position + (Vector3)Vector2.one*.5f;
        if (selectedUnit.Health == 3)
        {
            healthVisual.GetComponent<SpriteRenderer>().enabled = (true);
            healthVisual2.GetComponent<SpriteRenderer>().enabled = (true);
            healthVisual3.GetComponent<SpriteRenderer>().enabled = (true);
        }
        if (selectedUnit.Health == 2)
        {
            healthVisual.GetComponent<SpriteRenderer>().enabled = (true);
            healthVisual2.GetComponent<SpriteRenderer>().enabled = (true);
        }
        if (selectedUnit.Health == 1)
        {
            healthVisual.GetComponent<SpriteRenderer>().enabled = (true);

        }
    }
    public void OnSelectedEnemyUnit(UnitControl unit)
    {
        selectedUnit = unit;
        selectionVisual.GetComponent<SpriteRenderer>().enabled = false;
        if (selectedUnit.Health == 3)
        {
            healthVisual.GetComponent<SpriteRenderer>().enabled = (true);
            healthVisual2.GetComponent<SpriteRenderer>().enabled = (true);
            healthVisual3.GetComponent<SpriteRenderer>().enabled = (true);
        }
        if (selectedUnit.Health == 2)
        {
            healthVisual.GetComponent<SpriteRenderer>().enabled = (true);
            healthVisual2.GetComponent<SpriteRenderer>().enabled = (true);
        }
        if (selectedUnit.Health == 1)
        {
            healthVisual.GetComponent<SpriteRenderer>().enabled = (true);
        }
        selectedUnit = null;
    }

    public void OnDeselectPiece()
    {
        //make button panel disappear
        //buttonPanel.SetActive(false);      only makes the move button dissappear?
        selectionVisual.GetComponent<SpriteRenderer>().enabled = false;
        healthVisual.GetComponent<SpriteRenderer>().enabled = (true);
        healthVisual3.GetComponent<SpriteRenderer>().enabled = (false);
        healthVisual.GetComponent<SpriteRenderer>().enabled = (false);


        selectedUnit = null;

    }
    public void SetVisualsFalse() 
    {
        selectionVisual.GetComponent<SpriteRenderer>().enabled = false;
        healthVisual.GetComponent<SpriteRenderer>().enabled =(false);
        healthVisual3.GetComponent<SpriteRenderer>().enabled = (false);
        healthVisual2.GetComponent<SpriteRenderer>().enabled = (false);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
