using UnityEngine;

public class DoorHandle : MonoBehaviour
{
    public GameObject door;
    private Rigidbody rb;
    private float force;
    private bool isSelected = false;

    private GameObject selectHand;
    public GameObject leftHand;
    public GameObject rightHand; 

    private Vector3 handPOS;
    private float distanceMultiplier;

    void Start()
    {
        rb = door.GetComponent<Rigidbody>();   
    }

    void Update()
    {
        if(isSelected)
        {
            handPOS = selectHand.transform.position;
            distanceMultiplier = transform.position.z - handPOS.z;

            force = .5f * distanceMultiplier;

            rb.linearVelocity = new Vector3(0, 0, -force);
        }
    }

    public void Entered()
    {
        isSelected = true;
    }

    public void Exited()
    {
        isSelected = false;
        rb.linearVelocity = new Vector3(0, 0, 0);
    }

    public void LeftHand()
    {
        selectHand = leftHand;
    }

    public void RightHand()
    {
        selectHand = rightHand;
    }
}
