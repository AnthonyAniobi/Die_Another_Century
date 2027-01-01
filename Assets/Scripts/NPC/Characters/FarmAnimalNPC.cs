using UnityEngine;

public class FarmAnimalNPC : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float runSpeed = 5f;
    public float rotationSmoothTime = 0.12f;
    public float speedChangeRate = 10f;
    public Transform eyeTransform; // Assign your map icon prefab in the inspector
    public MissionData mission;
    
    public void Initialize(MissionData mission)
    {
        this.mission = mission;
        AudioClip landingAudioClip = GlobalDataManager.Instance.playerLandingClip; // Assign your landing audio clip here
        AudioClip[] footstepAudioClips = GlobalDataManager.Instance.playerFootstepClips; // Assign your footstep audio clips
        GetComponent<AnimalNpcMoveController>().Initialize(
            moveSpeed,
            runSpeed,
            rotationSmoothTime,
            speedChangeRate,
            landingAudioClip,
            footstepAudioClips
        );
        GetComponent<NpcLookout>().Initialize(eyeTransform, 30f, 2f);
    }
    public void ToggleMapIcon(bool isVisible)
    {
        AnimalNpcMoveController moveController = GetComponent<AnimalNpcMoveController>();
        if (moveController != null)
        {
            moveController.NpcController.ToggleMapIcon(isVisible);
        }
    }
    void Start()
    {
        Initialize(mission);
    }

}
