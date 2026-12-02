using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float _speed = 5;
    [SerializeField] float _jumpForce = 4;

    private Vector2 _move;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private Animator _animator;
    private float _gravity;                 

    private bool _isWalking;
    private bool _isJumping;
    private bool _isClimbing;
    private bool grounded;
    private bool climbing;
    private readonly Collider2D[] overlaps = new Collider2D[4];

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _gravity = rb.gravityScale;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(_move.x * _speed, rb.linearVelocity.y);

        if (climbing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, _move.y * _speed);
        }
        rb.gravityScale = climbing ? 0f : _gravity;
    }

    private void Update()
    {
        if (!grounded) _move.x = 0;
        CheckCollision();
        _isJumping = !grounded && !climbing;
        if (_animator) _animator.SetBool("IsJumping", _isJumping);
        _isClimbing =  climbing;
        if (_animator) _animator.SetBool("IsClimbing", _isClimbing);
        _isWalking = _move.x != 0;
        spriteRenderer.flipX = _move.x < 0;
        if (_animator)_animator.SetBool("IsWalking",_isWalking );
        
    }

    private void CheckCollision()
    {
        grounded = false;
        climbing = false;

        float skinWidth = 0.1f;

        Vector2 size = boxCollider.bounds.size;
        size.y += skinWidth;
        size.x /= 2f;

        int amount = Physics2D.OverlapBoxNonAlloc(transform.position, size, 0f, overlaps);

        for (int i = 0; i < amount; i++)
        {
            if (overlaps[i] == boxCollider) continue;

            GameObject hit = overlaps[i].gameObject;

            if (hit.layer == LayerMask.NameToLayer("Ground"))
            {
                bool isBelow = overlaps[i].bounds.max.y <= boxCollider.bounds.min.y + skinWidth;

                if (isBelow) grounded = true;

                Physics2D.IgnoreCollision(overlaps[i], boxCollider, !isBelow);
            }
            else if (hit.layer == LayerMask.NameToLayer("Ladder"))
            {
                climbing = true;
            }
        }
    }

    private void OnMove(InputValue value)
    {
        _move = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed && grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, _jumpForce);


        }
    }
    
}
