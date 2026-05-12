using UnityEngine;


public class TouchButton : MonoBehaviour
{

    public int value;
    public DisplayPanel display;

    public void OnHover()
    {
        display.Display(value);
    }
}
