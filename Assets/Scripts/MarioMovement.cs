using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class MarioMovement : MonoBehaviour
{
    public bool canMove = true;
    public float walkSpeed = 1.6f;
    public float runSpeed = 2.4f;
    public float acceleration = 0.1f;
    public float deceleration = 0.1f;

    public float jumpForce = 5f;
    public int maxJumpFrames = 15;
    private int jumpCounter = 0;

    public float checkRadius = 0.1f;
    public LayerMask groundLayer;
    private bool _isGrounded;

    private Rigidbody2D _rb;
    private float _targetSpeed;
    private float _currentVelocityX;
    private CapsuleCollider2D _collider;

    [SerializeField]private SpriteAnimator2D[] _anims;
    [SerializeField] Timer _timer;
    private State _state;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<CapsuleCollider2D>();
        _anims = GetComponentsInChildren<SpriteAnimator2D>();
        _state = GetComponent<State>();

    }

    void Update()
    {
        if (_state.previousState == MarioState.Small && _state.currentState == MarioState.Large) {
            canMove = false;
            _state.previousState = _state.currentState;
            StartCoroutine(TransformToLarge());
        }

        if (!canMove)
        {
            _rb.constraints = RigidbodyConstraints2D.FreezeAll;
            return;
        } else
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        ;

        if (!_isGrounded)
        {
            foreach (SpriteAnimator2D anim in _anims)
            {
                if (_state.currentState == MarioState.Small) anim.Play("Jump");
                else if (_state.currentState == MarioState.Large || _state.currentState == MarioState.Flower)
                    anim.Play("JumpLarge");
                else if (_state.currentState == MarioState.Invincible)
                {
                    if (_state.previousState == MarioState.Small) anim.Play("Jump");
                    else if (_state.previousState == MarioState.Large || _state.previousState == MarioState.Flower)
                        anim.Play("JumpLarge");
                }
            }
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        
        bool isRunning = Input.GetButton("Fire1");
        _targetSpeed = inputX * (isRunning ? runSpeed : walkSpeed);

        MovementTest(inputX);

        if (_isGrounded && Input.GetButtonDown("Jump"))
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            jumpCounter = 0;
        }
        else if (Input.GetButton("Jump") && jumpCounter < maxJumpFrames)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            jumpCounter++;
        }

        _rb.linearVelocity = new Vector2(_currentVelocityX, _rb.linearVelocity.y);

        float speed = Mathf.Abs(_rb.linearVelocity.x);

        if (speed < 0.1f)
        {
            if (!_isGrounded) return;
            foreach (SpriteAnimator2D anim in _anims)
            {
                if (_state.currentState == MarioState.Small) anim.Play("Idle");
                else if (_state.currentState == MarioState.Large || _state.currentState == MarioState.Flower)
                    anim.Play("IdleLarge");
                else if (_state.currentState == MarioState.Invincible)
                {
                    if (_state.previousState == MarioState.Small) anim.Play("Idle");
                    else if (_state.previousState == MarioState.Large || _state.previousState == MarioState.Flower)
                        anim.Play("IdleLarge");
                }
            }
        }
        else
        {
            if (!_isGrounded) return;
            foreach (SpriteAnimator2D anim in _anims)
            {
                if (_state.currentState == MarioState.Small) anim.Play("Run");
                else if (_state.currentState == MarioState.Large || _state.currentState == MarioState.Flower)
                    anim.Play("RunLarge");
                else if (_state.currentState == MarioState.Invincible)
                {
                    if (_state.previousState == MarioState.Small) anim.Play("Run");
                    else if (_state.previousState == MarioState.Large || _state.previousState == MarioState.Flower)
                        anim.Play("RunLarge");
                }
            }
        }

        if (isRunning)
        {
            foreach (SpriteAnimator2D anim in _anims)
            {
                anim.SetFrameRate(15);
            }
        }
        else
        {
            foreach (SpriteAnimator2D anim in _anims)
            {
                anim.SetFrameRate(10);
            }
        }

        if (inputX > 0 && _isGrounded)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (inputX < 0 && _isGrounded)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    void FixedUpdate()
    {
        Vector2 rayOrigin = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y);
        _isGrounded = Physics2D.Raycast(rayOrigin, Vector2.down, checkRadius, groundLayer);
        Debug.DrawRay(rayOrigin, Vector2.down * checkRadius, Color.red);
    }

    void MovementTest(float input)
    {
        if (_isGrounded)
        {
            _currentVelocityX = Mathf.MoveTowards(_currentVelocityX, _targetSpeed, (Mathf.Abs(_targetSpeed) > 0.01f) ? acceleration : deceleration);
        }
        else
        {
            if (Mathf.Abs(input) > 0.01f) {
                _currentVelocityX = Mathf.MoveTowards(_currentVelocityX, _targetSpeed, acceleration);
            }
        }
    }

    IEnumerator TransformToLarge()
    {
        _timer.freezeCount = true;
        float timer = 0f;

        foreach (SpriteAnimator2D anim in _anims)
        {
            anim.Play("Grow");
        }

        while (timer < 1f)
        {
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }
        canMove = true;
        _timer.freezeCount = false;
    }
}
