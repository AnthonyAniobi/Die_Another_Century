using UnityEngine;

public class RoamingAnimalNPC : NpcController
{
    public float movementSpeed = 5.0f;
    public float movementTimeLowerRange = 2.0f;
    public float movementTimeUpperRange = 5.0f;
    public float waitTimeLowerRange = 1.0f;
    public float waitTimeUpperRange = 3.0f;
    private RoamingDirection direction = RoamingDirection.Forward; 
    private float movementTime;
    private float currentMovementTime;
    private float waitTime;
    private float currentWaitTime;
    private bool isMoving = true;
    private Animator animator;

    public void Initialize(
        float movementSpeed = 5.0f,
        float movementTimeLowerRange = 2.0f,
        float movementTimeUpperRange = 5.0f,
        float waitTimeLowerRange = 1.0f,
        float waitTimeUpperRange = 3.0f
    )
    {
        this.movementSpeed = movementSpeed;
        this.movementTimeLowerRange = movementTimeLowerRange;
        this.movementTimeUpperRange = movementTimeUpperRange;
        this.waitTimeLowerRange = waitTimeLowerRange;
        this.waitTimeUpperRange = waitTimeUpperRange;
    }

    void Start()
    {
        movementTime = Random.Range(movementTimeLowerRange, movementTimeUpperRange);
        waitTime = Random.Range(waitTimeLowerRange, waitTimeUpperRange);
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(isMoving)
        {
            currentMovementTime += Time.deltaTime;
            if (currentMovementTime >= movementTime)
            {
                isMoving = false;
                currentWaitTime = 0;
                animator.SetBool("IsMoving", false);
            }
        }
        else
        {
            currentWaitTime += Time.deltaTime;
            if (currentWaitTime >= waitTime)
            {
                isMoving = true;
                ChangeDirection();
                animator.SetBool("IsMoving", true);
            }
        }
    }

    void Move()
    {
        Vector3 movement = Vector3.zero;

        switch (direction)
        {
            case RoamingDirection.Forward:
                movement = transform.forward;
                break;
            case RoamingDirection.Back:
                movement = -transform.forward;
                break;
            case RoamingDirection.Left:
                movement = -transform.right;
                break;
            case RoamingDirection.Right:
                movement = transform.right;
                break;
        }

        transform.position += movement * movementSpeed * Time.deltaTime;
    }

    void ChangeDirection()
    {
        direction = (RoamingDirection)Random.Range(0, 4);
        currentMovementTime = 0;
        movementTime = Random.Range(movementTimeLowerRange, movementTimeUpperRange);
        // rotate the rabbit to face the new direction
        switch (direction)
        {
            case RoamingDirection.Forward:
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;
            case RoamingDirection.Back:
                transform.rotation = Quaternion.Euler(0, 180, 0);
                break;
            case RoamingDirection.Left:
                transform.rotation = Quaternion.Euler(0, -90, 0);
                break;
            case RoamingDirection.Right:
                transform.rotation = Quaternion.Euler(0, 90, 0);
                break;
        }
    }

    private enum RoamingDirection
    {
        Forward = 0,
        Back = 1,
        Left = 2,
        Right = 3
    }


    public override void SetPlayerTransform(Transform player)
    {}

    public override void NpcDies()
    {}
}
