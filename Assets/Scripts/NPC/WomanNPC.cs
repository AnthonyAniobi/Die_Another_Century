using UnityEngine;

public class WomanNPC : MonoBehaviour
{
    [Header("Woman NPC Appearance")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private Transform eyeTransform;

    [Header("Woman NPC Settings")]
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float sprintSpeed = 5.335f;
    [SerializeField] private NpcMissionEnum npcMissionEnum;


    public bool isHatVisible = true;
    public bool isPitchforkVisible = true;

    public void Initialize(
        bool hatVisible = true,
        bool pitchforkVisible = true,
        NpcMissionEnum mission = NpcMissionEnum.Request
    )
    {
        isHatVisible = hatVisible;
        isPitchforkVisible = pitchforkVisible;
        npcMissionEnum = mission;
        canvas.worldCamera = Camera.main;
        GetComponent<HummanoidNpcMoveController>().Initialize(
            moveSpeed: moveSpeed,
            sprintSpeed: sprintSpeed,
            landingAudioClip: GlobalDataManager.Instance.playerLandingClip,
            footstepAudioClips: GlobalDataManager.Instance.playerFootstepClips
        );
        GetComponent<NpcLookout>().Initialize(eyeTransform, 30f, 10f);
    }

    void Start()
    {
        Initialize(isHatVisible, isPitchforkVisible, npcMissionEnum);
    }

    void Update()
    {
        if (canvas != null && Camera.main != null)
        {
            canvas.transform.LookAt(Camera.main.transform);
            canvas.transform.Rotate(0, 180, 0); // Rotate to face the camera correctly
        }
    }

}
