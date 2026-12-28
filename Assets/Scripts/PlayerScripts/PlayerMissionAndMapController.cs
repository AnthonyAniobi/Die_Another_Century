using UnityEngine;
using TMPro;

public class PlayerMissionAndMapController : MonoBehaviour
{
    // handle the player's mission and map logic here
    [Header("Map Settings")]
    public GameObject mapCamera;
    public Transform playerTransform;

    [Header("Mission Settings")]
    public TextMeshProUGUI missionText;

    //
    private float mapCameraHeight; // 48
    private bool isInMission = false;
    // private Vector3 missionLocation = new Vector3(0, 0, 0);

    void Start()
    {
        mapCameraHeight = mapCamera.transform.position.y;
        SetMissionState(isInMission);
    }

    void Update()
    {
        mapCamera.transform.position = new Vector3(
            playerTransform.position.x, 
            mapCameraHeight,
            playerTransform.position.z
        );
        // if(isInMission)
        // {
        //     Vector3 directionToMission = missionLocation - playerTransform.position;
        //     directionToMission.y = 0; // Ignore vertical difference
        //     if (directionToMission != Vector3.zero)
        //     {
        //         missionArrow.transform.rotation = Quaternion.LookRotation(directionToMission);
        //     }
        // }
    }

    private void SetMissionState(bool inMission)
    {
        isInMission = inMission;
        
    }
}
