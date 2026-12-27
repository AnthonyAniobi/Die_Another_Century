using UnityEngine;
using TMPro;

public class PlayerMissionAndMapController : MonoBehaviour
{
    // handle the player's mission and map logic here
    [Header("Map Settings")]
    public GameObject mapGameObject;
    public Transform playerTransform;

    [Header("Mission Settings")]
    public TextMeshProUGUI missionText;
    public GameObject missionArrow;
    public GameObject indicatorDot;

    //
    private float mapObjectHeight;
    private bool isInMission = false;
    // private Vector3 missionLocation = new Vector3(0, 0, 0);

    void Start()
    {
        mapObjectHeight = mapGameObject.transform.position.y;
        SetMissionState(isInMission);
    }

    void Update()
    {
        mapGameObject.transform.position = new Vector3(
            playerTransform.position.x, 
            mapObjectHeight,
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
        missionArrow.SetActive(inMission);
        missionText.gameObject.SetActive(inMission);
        indicatorDot.SetActive(!inMission);
    }
}
