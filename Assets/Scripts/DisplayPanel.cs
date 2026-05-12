using UnityEngine;
using TMPro;

public class DisplayPanel : MonoBehaviour
{
    private int digitsEntered = 0;
    private int current;
    public TMP_Text displayText;
    private bool keySpawned = false;
    public GameObject keyCard;

    void Update()
    {
        if(digitsEntered == 4 && current != 5284)
        {
            current = 0;
            digitsEntered = 0;
            displayText.SetText("INCORRECT");
        }
        else if(current == 5284 && keySpawned == false)
        {
            Instantiate(keyCard, new Vector3(0.142181337f,1.39600003f,0.363400012f), Quaternion.identity);
            keySpawned = true;
        }
    }

    public void Display(int value)
    {
        if(digitsEntered == 0)
        {
            value = value * 1000;
        }
        else if(digitsEntered == 1)
        {
            value = value * 100;
        }
        else if(digitsEntered == 2)
        {
            value = value * 10;
        }
        else if(digitsEntered > 3)
        {
            value = 0;
        }
        current = current + value;

        displayText.SetText(current.ToString());
        digitsEntered += 1;
    }

} 

