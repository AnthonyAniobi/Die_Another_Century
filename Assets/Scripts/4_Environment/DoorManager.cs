using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public Animator doorAnimator;
    public bool keepDoorOpen = false;
    
    public void Initialize(bool keepDoorOpen)
    {
        this.keepDoorOpen = keepDoorOpen;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered the safe house.");
            doorAnimator.SetTrigger("OpenDoor");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!keepDoorOpen)
            {
                doorAnimator.SetTrigger("CloseDoor");
            }
        }
    }
}
