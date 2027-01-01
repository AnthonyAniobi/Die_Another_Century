using UnityEngine;

public class RoamingAnimalCharacter : MonoBehaviour
{
    [Header("Roaming Animal Character Settings")]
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
        moveSpeed = npcType.MoveSpeed();
        runSpeed = npcType.RunSpeed();
        rotationSmoothTime = npcType.RotationSmoothTime();
        speedChangeRate = npcType.SpeedChangeRate();
        landingAudioClip = npcType.LandingAudioClip();
        footstepAudioClips = npcType.FootstepAudioClips();
        GetComponent<RoamingAnimalNPC>().Initialize(
            movementSpeed: moveSpeed,
            movementTimeLowerRange: npcType.MovementTimeLowerRange(),
            movementTimeUpperRange: npcType.MovementTimeUpperRange(),
            waitTimeLowerRange: npcType.WaitTimeLowerRange(),
            waitTimeUpperRange: npcType.WaitTimeUpperRange()
        );
        GetComponent<AnimalNpcMoveController>().Initialize(
            moveSpeed:moveSpeed,
            sprintSpeed:runSpeed,
            rotationSmoothTime: rotationSmoothTime,
            speedChangeRate: speedChangeRate,
            landingAudioClip: landingAudioClip,
            footstepAudioClips: footstepAudioClips
        );
    }

    void Start()
    {
        // Initialize(isHatVisible, isPitchforkVisible, npcMissionEnum);
    }

    void Update()
    {
        //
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
 