using UnityEngine;

public class CardReader : MonoBehaviour
{

    private float yValue;
    private float swipeDistance;
    private GameObject keyCard;
    public GameObject lockBar;
    
    public void OnCardEnter()
    {
        keyCard = GameObject.FindWithTag("Key");
        yValue = keyCard.transform.position.y;
    }

    public void OnCardExit()
    {
        swipeDistance = yValue - keyCard.transform.position.y;
    }

    private void Update()
    {
        if(swipeDistance > .4)
        {
            Destroy(lockBar);
        }
    }

}
