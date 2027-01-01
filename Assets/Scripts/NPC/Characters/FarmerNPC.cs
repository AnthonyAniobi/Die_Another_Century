using UnityEngine;

public class FarmerNPC : MonoBehaviour
{
    [Header("Farmer NPC Appearance")]
    [SerializeField] private GameObject hat;
    [SerializeField] private GameObject pitchfork;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Transform eyeTransform;

    [Header("Farmer NPC Settings")]
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float sprintSpeed = 5.335f;


    public bool isHatVisible = true;
    public bool isPitchforkVisible = true;
    internal MissionData missionData;

    public void Initialize(
        bool hatVisible = true,
        bool pitchforkVisible = true,
        MissionData mission = null
    )
    {
        isHatVisible = hatVisible;
        isPitchforkVisible = pitchforkVisible;
        missionData = mission;
        canvas.worldCamera = Camera.main;
        UpdateAppearance();
        GetComponent<HummanoidNpcMoveController>().Initialize(
            moveSpeed: moveSpeed,
            sprintSpeed: sprintSpeed,
            landingAudioClip: GlobalDataManager.Instance.playerLandingClip,
            footstepAudioClips: GlobalDataManager.Instance.playerFootstepClips
        );
        GetComponent<NpcLookout>().Initialize(eyeTransform, 30f, 10f);
        GetComponent<VictimNpcController>().Initialize(
            npcMission: missionData.missionType,
            missionData: missionData
        );
    }

    void Start()
    {
        // Initialize(isHatVisible, isPitchforkVisible, npcMissionEnum);
    }

    void Update()
    {
        if (canvas != null && Camera.main != null)
        {
            canvas.transform.LookAt(Camera.main.transform);
            canvas.transform.Rotate(0, 180, 0); // Rotate to face the camera correctly
        }
    }


    private void UpdateAppearance()
    {
        hat.SetActive(isHatVisible);
        pitchfork.SetActive(isPitchforkVisible);
    }

    public void ToggleMapIcon(bool isVisible)
    {
        HummanoidNpcMoveController moveController = GetComponent<HummanoidNpcMoveController>();
        if (moveController != null)
        {
            moveController.NpcController.ToggleMapIcon(isVisible);
        }
    }
    
}
