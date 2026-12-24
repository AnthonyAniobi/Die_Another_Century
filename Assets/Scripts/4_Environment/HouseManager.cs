using UnityEngine;

public class HouseManager : MonoBehaviour
{
    public bool keepDoorOpen = false;
    public DoorManager doorManager;
    public GameObject mapUI;
    void Start()
    {
        doorManager.Initialize(keepDoorOpen);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mapUI.SetActive(false);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mapUI.SetActive(true);
        }
    }
}
