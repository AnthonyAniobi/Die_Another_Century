using UnityEngine;

public class DeadlyAnimalNPC : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float runSpeed = 5f;
    public float rotationSmoothTime = 0.12f;
    public float speedChangeRate = 10f;

    public void Initialize()
    {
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
    }
    void Start()
    {
        Initialize();
    }

    public void ToggleMapIcon(bool isVisible)
    {
        AnimalNpcMoveController moveController = GetComponent<AnimalNpcMoveController>();
        if (moveController != null)
        {
            moveController.NpcController.ToggleMapIcon(isVisible);
        }
    }
}
