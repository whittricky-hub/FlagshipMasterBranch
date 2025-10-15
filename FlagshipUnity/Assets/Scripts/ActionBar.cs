using UnityEngine;

public class ActionBar : MonoBehaviour
{
    //Singleton = one instance of actionBar class
    //Purpose: Display health of a piece you've clicked on and show the actions that piece can take : moving and attacking/ sending missile
    //
    public static ActionBar Instance { get; private set; }
    public GameObject buttonPanel;      //
    private Chessman selectedpiece;

    void Start()
    {
        Instance = this;
        
    }

    public void MoveButton()
    {
        selectedpiece.InitiatePieceMovement();

    }

    public void AttackButton()
    {
        selectedpiece.InitiatePieceAttack(); 
    }

    public void OnSelectPiece(Chessman piece)
    {
        //public reference to GameObject - specifically to the buttons
        //Make button Panel visible
        buttonPanel.SetActive(true);
        selectedpiece = piece;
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
