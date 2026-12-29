using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AnimalNpcMoveController : MonoBehaviour
{
    [Header("Animal NPC Move Controller")]
    
    private float MoveSpeed;

    private float SprintSpeed;

    private float RotationSmoothTime;

    private float SpeedChangeRate;

    private AudioClip LandingAudioClip;
    private AudioClip[] FootstepAudioClips;
    [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

    // player
    private float _speed;
    private float _animationBlend;
    private float _targetRotation = 0.0f;
    private float _rotationVelocity;

    // animation IDs
    private int _animIDSpeed;
    private int _animIDMotionSpeed;
    
    private Animator _animator;
    private Rigidbody _rigidbody;
    private bool _hasAnimator;
    private NpcController _npcController;
    public NpcController NpcController => _npcController;

    public void Initialize(
        float moveSpeed = 2.0f,
        float sprintSpeed = 5.335f,
        float rotationSmoothTime = 0.12f,
        float speedChangeRate = 10.0f,
        AudioClip landingAudioClip = null,
        AudioClip[] footstepAudioClips = null
    )
    {
        MoveSpeed = moveSpeed;
        SprintSpeed = sprintSpeed;
        RotationSmoothTime = rotationSmoothTime;
        SpeedChangeRate = speedChangeRate;
        LandingAudioClip = landingAudioClip;
        FootstepAudioClips = footstepAudioClips;
        _hasAnimator = TryGetComponent(out _animator);
        _rigidbody = GetComponent<Rigidbody>();
        _npcController = GetComponent<NpcController>();
        AssignAnimationIDs();
    }

    private void Start()
    {
        Initialize();
    }

    private void Update()
    {
        _hasAnimator = TryGetComponent(out _animator);
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
    }

    private void Move()
    {
        // set target speed based on move speed, sprint speed and if sprint is pressed
        float targetSpeed = _npcController.sprinting ? SprintSpeed : MoveSpeed;

        // a simplistic acceleration and deceleration designed to be easy to remove, replace, or iterate upon

        // note: Vector2's == operator uses approximation so is not floating point error prone, and is cheaper than magnitude
        // if there is no input, set the target speed to 0
        if (_npcController.move == Vector2.zero) targetSpeed = 0.0f;

        // a reference to the players current horizontal velocity
        Vector3 velocity = _rigidbody.linearVelocity;
        float currentHorizontalSpeed = new Vector3(velocity.x, 0.0f, velocity.z).magnitude;

        float speedOffset = 0.1f;
        float inputMagnitude = _npcController.move.magnitude;
        

        // accelerate or decelerate to target speed
        if (currentHorizontalSpeed < targetSpeed - speedOffset ||
            currentHorizontalSpeed > targetSpeed + speedOffset)
        {
            // creates curved result rather than a linear one giving a more organic speed change
            // note T in Lerp is clamped, so we don't need to clamp our speed
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                Time.fixedDeltaTime * SpeedChangeRate);

            // round speed to 3 decimal places
            _speed = Mathf.Round(_speed * 1000f) / 1000f;
        }
        else
        {
            _speed = targetSpeed;
        }
        
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.fixedDeltaTime * SpeedChangeRate);
        if (_animationBlend < 0.01f) _animationBlend = 0f;

        // normalise input direction
        Vector3 inputDirection = new Vector3(_npcController.move.x, 0.0f, _npcController.move.y).normalized;

        // note: Vector2's != operator uses approximation so is not floating point error prone, and is cheaper than magnitude
        // if there is a move input rotate player when the player is moving
        if (_npcController.move != Vector2.zero)
        {
            _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg;// +
                                //_mainCamera.transform.eulerAngles.y;
            float rotation = Mathf.SmoothDampAngle(_rigidbody.rotation.eulerAngles.y, _targetRotation,
                ref _rotationVelocity, RotationSmoothTime, Mathf.Infinity, Time.fixedDeltaTime);

            // rotate to face input direction relative to camera position
            _rigidbody.MoveRotation(Quaternion.Euler(0.0f, rotation, 0.0f));
        }

        Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;
        _rigidbody.linearVelocity = targetDirection.normalized * _speed + Vector3.up * velocity.y;

        // update animator if using character
        if (_hasAnimator)
        {
            _animator.SetFloat(_animIDSpeed, _animationBlend);
            _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
        }
    }

    private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    private void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            if (FootstepAudioClips.Length > 0)
            {
                var index = Random.Range(0, FootstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(FootstepAudioClips[index], _rigidbody.worldCenterOfMass, FootstepAudioVolume);
            }
        }
    }

    private void OnLand(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            AudioSource.PlayClipAtPoint(LandingAudioClip, _rigidbody.worldCenterOfMass, FootstepAudioVolume);
        }
    }
}
