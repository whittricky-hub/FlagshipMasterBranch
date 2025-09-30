using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DropDown : MonoBehaviour
{
    public TextMeshProUGUI output;

    public void HandleInputData(int val)
    {
        if(val == 0)    //Move
        {
            output.text = "This is a test for the second option"; // There is no output - no designated spot for this to go to
                                                                  //I want it so that after you click on a piece, you then have to choose from the dropdown
                                                                  //menu what you want to do. Only after you choose *move* will the move plates spawn

        }
        if (val == 1) // Attack
        {
            output.text = "This is a test for the second option";    
            
        }
        
    }
    
}
