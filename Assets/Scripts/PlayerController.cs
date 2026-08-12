using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] SpriteRenderer _characterBody;
    [SerializeField] float _movementSpeed;
    [SerializeField] Animator _animator;
    InputSystem_Action actions;
    Rigidbody2D _rb;
    Vector2 movement;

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
        HandlePlayerMovement();
    }

    private void HandlePlayerMovement()
    {
        _rb.linearVelocity = movement * _movementSpeed;

        bool characterIsWalking = movement.magnitude > 0f;
        _animator.SetBool("isWalking", characterIsWalking);

        bool flipSprite = movement.x < 0f;
        _characterBody.flipX = flipSprite;
    }
}