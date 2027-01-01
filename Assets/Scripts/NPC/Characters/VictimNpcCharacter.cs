using UnityEngine;

public class VictimNpcCharacter : MonoBehaviour
{
     [Header("Woman NPC Appearance")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private Transform eyeTransform;

    [Header("Woman NPC Settings")]
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float sprintSpeed = 5.335f;
    

    private MissionData missionData;

    private NpcTypeEnum npcType;

    public void Initialize(
        NpcTypeEnum npcType,
        MissionData mission = null
    )
    {
        this.npcType = npcType;
        missionData = mission;
        canvas.worldCamera = Camera.main;
        GetComponent<HummanoidNpcMoveController>().Initialize(
            moveSpeed: moveSpeed,
            sprintSpeed: sprintSpeed,
            landingAudioClip: GlobalDataManager.Instance.playerLandingClip,
            footstepAudioClips: GlobalDataManager.Instance.playerFootstepClips
        );
        GetComponent<NpcLookout>().Initialize(eyeTransform, 30f, 2f);
    }

    void Start()
    {
        Initialize(npcType, missionData);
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
