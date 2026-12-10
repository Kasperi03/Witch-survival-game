using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] SpriteRenderer _characterBody;
    [SerializeField] float _movementSpeed;
    [SerializeField] Animator _animator;
    [SerializeField] AudioClip _footstep;
    [SerializeField] Player _player;
    InputSystem_Action actions;
    Rigidbody2D _rb;
    Vector2 movement;
    float _nextFootstepAudio = 0f;

    void Awake()
    {
        actions = new InputSystem_Action();
    }

    void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Move.performed += Movement;

        actions.Player.Move.canceled += Movement;
    }

    void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.Move.performed -= Movement;
    }

    void Movement(InputAction.CallbackContext Ctx)
{
    movement = Ctx.ReadValue<Vector2>();
}

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        if (_player._isDeath)
        {
            return;
        }
        HandlePlayerMovement();
    }

    private void HandlePlayerMovement()
    {
        _rb.linearVelocity = movement * _movementSpeed;

        bool characterIsWalking = movement.magnitude > 0f;
        _animator.SetBool("isWalking", characterIsWalking);

        if (characterIsWalking)
        {
            HandleWalkingSounds();
        }

        bool flipSprite = movement.x < 0f;
        _characterBody.flipX = flipSprite;
    }
    void HandleWalkingSounds()
    {
        if (Time.time >= _nextFootstepAudio)
        {
            AudioManager.Instance.PlayAudio(_footstep, AudioManager.SoundType.SFX, 1f, false);

            float audioFrequency = _animator.GetCurrentAnimatorClipInfo(0)[0].clip.length / 2f;
            _nextFootstepAudio = Time.time + audioFrequency;
        }
    }
}