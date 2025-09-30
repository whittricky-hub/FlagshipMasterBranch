using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DropDown : MonoBehaviour
{
    public TextMeshProUGUI output;

    public void HandleInputData(int val)
    {
        if(val == 0)
        {
            output.text = "This is a test for the first option";
        }
        if (val == 1)
        {
            output.text = "This is a test for the second option";
        }
    }
    
}
