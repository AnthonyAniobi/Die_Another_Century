using UnityEngine;

public class RequestRescueCharacter : MonoBehaviour
{
    [Header("Request Rescue Character Appearance")]
    [SerializeField] private GameObject hat;
    [SerializeField] private GameObject pitchfork;

    public Canvas canvas;
    public Transform eyeTransform;

    private float moveSpeed;
    private float runSpeed;
    private float rotationSmoothTime;
    private float speedChangeRate;
    private AudioClip landingAudioClip;
    private AudioClip[] footstepAudioClips;

    public NpcTypeEnum npcType;

    internal MissionData missionData;


    public void Initialize(
        NpcTypeEnum npcType,
        MissionData mission = null
    )
    {
        this.npcType = npcType;
        missionData = mission;
        UpdateAppearance();
        moveSpeed = npcType.MoveSpeed();
        runSpeed = npcType.RunSpeed();
        rotationSmoothTime = npcType.RotationSmoothTime();
        speedChangeRate = npcType.SpeedChangeRate();
        landingAudioClip = npcType.LandingAudioClip();
        footstepAudioClips = npcType.FootstepAudioClips();
        canvas.worldCamera = Camera.main;
        if (npcType.IsAnimalType())
        {
            GetComponent<AnimalNpcMoveController>().Initialize(
                moveSpeed:moveSpeed,
                sprintSpeed:runSpeed,
                rotationSmoothTime: rotationSmoothTime,
                speedChangeRate: speedChangeRate,
                landingAudioClip: landingAudioClip,
                footstepAudioClips: footstepAudioClips
            );
        }else
        {
            GetComponent<HummanoidNpcMoveController>().Initialize(
                moveSpeed: moveSpeed,
                sprintSpeed: runSpeed,
                rotationSmoothTime: rotationSmoothTime,
                speedChangeRate: speedChangeRate,
                landingAudioClip: landingAudioClip,
                footstepAudioClips: footstepAudioClips
            );
        }
        
        GetComponent<NpcLookout>().Initialize(eyeTransform, 30f, 10f);
        GetComponent<VictimNpcController>().Initialize(
            npcMission: missionData == null ? NpcMissionEnum.Request : missionData.missionType,
            missionData: missionData
        );
        // if user is to be rescued show the map icon for the npc
        // if(missionData == null && npc)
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

    public void ToggleMapIcon(bool isVisible)
    {
        HummanoidNpcMoveController moveController = GetComponent<HummanoidNpcMoveController>();
        if (moveController != null)
        {
            moveController.NpcController.ToggleMapIcon(isVisible);
        }
    }

    private void UpdateAppearance()
    {
        if (hat != null)
        {
            hat.SetActive(npcType == NpcTypeEnum.Farmer || npcType == NpcTypeEnum.Villager);
        }
        if (pitchfork != null)
        {
            pitchfork.SetActive(npcType == NpcTypeEnum.Farmer);
        }
    }
}
