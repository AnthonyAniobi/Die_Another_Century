using UnityEngine;

public class EnemyLookout : MonoBehaviour
{
    private Transform playerEyeLevelTransform;
    private float eyeDistance = 30f; // Distance the enemy can see
    private float viewRadius = 2f; // Radius of the lookout area
    public bool canSeePlayer = false; // Flag to indicate if the enemy can see the player
    public bool canAttackPlayer = false; // Flag to indicate if the enemy can attack the player

    public void Initialize(
        Transform eyeTransform,
        float eyeDistance,
        float viewRadius
    )
    {
        playerEyeLevelTransform = eyeTransform;
        this.eyeDistance = eyeDistance;
        this.viewRadius = viewRadius;
    }

    void Update()
    {
        if(Physics.Raycast(
            playerEyeLevelTransform.position, 
            playerEyeLevelTransform.forward,
            out RaycastHit hit,
            eyeDistance
        ))
        {
            if(hit.collider.CompareTag("Player"))
            {
                canAttackPlayer = true;
                gameObject.GetComponent<EnemyController>().SetPlayerTransform(hit.transform.position);
            }
            else
            {
                canSeePlayer = false;
                canAttackPlayer = false;
            }
            DebugExtension.DrawRay(playerEyeLevelTransform.position, playerEyeLevelTransform.forward * hit.distance, Color.green);
        }
        else
        {
            canSeePlayer = false;
            canAttackPlayer = false;
            DebugExtension.DrawRay(playerEyeLevelTransform.position, playerEyeLevelTransform.forward * eyeDistance, Color.red);
        }
    }

}
