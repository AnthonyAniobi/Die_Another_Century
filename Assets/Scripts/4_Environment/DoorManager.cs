using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public Animator doorAnimator;
    
    void Start()
    {
        doorAnimator ??= GetComponent<Animator>();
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
            doorAnimator.SetTrigger("CloseDoor");
        }
    }
}
