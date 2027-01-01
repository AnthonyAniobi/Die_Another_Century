using UnityEngine;

public class BanditNPC : MonoBehaviour
{
    public EnemyTypeEnum enemyType;

    [SerializeField] private GameObject bruteObject;
    [SerializeField] private GameObject ninjaObject;
    [SerializeField] private Avatar bruteAvatar;
    [SerializeField] private Avatar ninjaAvatar;
    [SerializeField] private Transform bruteEyeLevelTransform; // Reference to the player's eye level
    [SerializeField] private Transform ninjaEyeLevelTransform; // Reference to the player's eye level

    void Start()
    {
    //    Initialize(enemyType); 
    }

    public void Initialize(
        EnemyTypeEnum type,
        Vector2 patrolTime
    )
    {
        enemyType = type;
        SetAvatar();
        SetActiveEnemyObject();
        GetComponent<EnemyController>().Initialize(true,
        patrolTimeX: patrolTime.x,
        patrolTimeZ: patrolTime.y
        );
        GetComponent<HealthController>().Initialize(enemyType.GetMaxHealth(), HealthTypeEnum.Enemy);
        GetComponent<NpcLookout>().Initialize(
            enemyType == EnemyTypeEnum.Brute ? bruteEyeLevelTransform : ninjaEyeLevelTransform,
            eyeDistance, // eyeDistance
            viewRadius   // viewRadius
        );
        GetComponent<EnemyAttack>().Initialize(enemyType);
    }


    private void SetActiveEnemyObject()
    {
        switch (enemyType)
        {
            case EnemyTypeEnum.Brute:
                bruteObject.SetActive(true);
                ninjaObject.SetActive(false);
                // Destroy(ninjaObject); // Destroy the ninja object to free up resources
                break;
            case EnemyTypeEnum.Ninja:
                bruteObject.SetActive(false);
                ninjaObject.SetActive(true);
                // Destroy(bruteObject); // Destroy the brute object to free up resources
                break;
            default:
                Debug.LogWarning("Unknown enemy type: " + enemyType);
                break;
        }
    }

    private void SetAvatar()
    {
        Animator animator = GetComponent<Animator>();
        switch (enemyType)
        {
            case EnemyTypeEnum.Brute:
                animator.avatar = bruteAvatar;
                break;
            case EnemyTypeEnum.Ninja:
                animator.avatar = ninjaAvatar;
                break;
            default:
                Debug.LogWarning("Unknown enemy type: " + enemyType);
                break;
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

    

    private float eyeDistance = 30f; // Distance the enemy can see
    private float viewRadius = 2f; // Radius of the lookout area
}
