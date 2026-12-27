using UnityEngine;

public class RabbitController : MonoBehaviour
{
    public float movementSpeed = 5.0f;
    public float movementTimeLowerRange = 2.0f;
    public float movementTimeUpperRange = 5.0f;
    public float waitTimeLowerRange = 1.0f;
    public float waitTimeUpperRange = 3.0f;
    private RabbitDirection direction = RabbitDirection.Forward; 
    private float movementTime;
    private float currentMovementTime;
    private float waitTime;
    private float currentWaitTime;
    private bool isMoving = true;
    private Animator animator;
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
            case RabbitDirection.Forward:
                movement = transform.forward;
                break;
            case RabbitDirection.Back:
                movement = -transform.forward;
                break;
            case RabbitDirection.Left:
                movement = -transform.right;
                break;
            case RabbitDirection.Right:
                movement = transform.right;
                break;
        }

        transform.position += movement * movementSpeed * Time.deltaTime;
    }

    void ChangeDirection()
    {
        direction = (RabbitDirection)Random.Range(0, 4);
        currentMovementTime = 0;
        movementTime = Random.Range(movementTimeLowerRange, movementTimeUpperRange);
        // rotate the rabbit to face the new direction
        switch (direction)
        {
            case RabbitDirection.Forward:
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;
            case RabbitDirection.Back:
                transform.rotation = Quaternion.Euler(0, 180, 0);
                break;
            case RabbitDirection.Left:
                transform.rotation = Quaternion.Euler(0, -90, 0);
                break;
            case RabbitDirection.Right:
                transform.rotation = Quaternion.Euler(0, 90, 0);
                break;
        }
    }

    private enum RabbitDirection
    {
        Forward = 0,
        Back = 1,
        Left = 2,
        Right = 3
    }
}


