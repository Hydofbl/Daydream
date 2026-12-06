using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private CollisionDetect _collDetect;
    private Vector2 _movementDir;

    [Header("Stats")]
    public float MovementSpeed = 12;
    public float JumpForce = 15;
    [Range(0f, 1f)]
    public float JumpHeightModifier = 0.5f;

    [Space]
    [Header("Booleands")]
    public bool CanJump;

    [Space]
    [Header("Jumping")]
    [Header("Jump Buffering")]
    public float JumpPressedRemember = 0f;
    public float JumpPressedRememberTime = 0.2f;
    [Header("Coyote Time")]
    public float GroundedRemember = 0f;
    public float GroundedRememberTime = 0.2f;

    [Header("Sounds")]
    public AudioClip JumpSound;
    public AudioClip StepSound;
    public float StepInterval = 0.28f;
    private float _stepTimer;

    [Header("Landing")]
    [Tooltip("Falling faster than this shakes the camera on landing (a normal jump lands at about 15)")]
    public float HardLandingSpeed = 18f;
    public AudioClip LandSound;
    [Tooltip("Landing slower than this makes no sound (walking off a small step)")]
    public float SoftLandingSpeed = 8f;
    private bool _wasGrounded = true;
    private float _fallSpeed;

    private void Start()
    {
        InputManager.Instance.OnMove += OnMove;
        InputManager.Instance.OnJumpButtonPressed += OnJumpButtonPressed;
        InputManager.Instance.OnJumpButtonReleased += OnJumpButtonReleased;

        _rb = GetComponent<Rigidbody2D>();
        _collDetect = GetComponent<CollisionDetect>();
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnMove -= OnMove;
        InputManager.Instance.OnJumpButtonPressed -= OnJumpButtonPressed;
        InputManager.Instance.OnJumpButtonReleased -= OnJumpButtonReleased;
    }

    private void Update()
    {
        JumpPressedRemember -= Time.deltaTime;
        GroundedRemember -= Time.deltaTime;

        if(_collDetect.onGround)
        {
            GroundedRemember = GroundedRememberTime;
        }

        UpdateLanding();

        if ((GroundedRemember > 0f) && (JumpPressedRemember > 0f))
        {
            JumpPressedRemember = 0;
            GroundedRemember = 0;

            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0);
            _rb.linearVelocity += Vector2.up * JumpForce;

            AudioManager.PlaySfx(JumpSound);
        }

        // Footsteps while walking on the ground
        if (_collDetect.onGround && _movementDir.x != 0f)
        {
            _stepTimer -= Time.deltaTime;
            if (_stepTimer <= 0f)
            {
                AudioManager.PlaySfx(StepSound);
                _stepTimer = StepInterval;
            }
        }
        else
        {
            _stepTimer = 0f;
        }

        _rb.linearVelocity = new Vector2(_movementDir.x * MovementSpeed, _rb.linearVelocity.y);
    }

    // Shake the camera a little after a long fall, harder the faster we hit the ground
    private void UpdateLanding()
    {
        if (!_collDetect.onGround)
        {
            _fallSpeed = Mathf.Min(_fallSpeed, _rb.linearVelocity.y);
        }
        else if (!_wasGrounded && -_fallSpeed > SoftLandingSpeed)
        {
            bool hard = -_fallSpeed > HardLandingSpeed;
            AudioManager.PlaySfx(LandSound, hard ? 1f : 0.6f);

            if (hard)
            {
                float strength = Mathf.InverseLerp(HardLandingSpeed, HardLandingSpeed * 2f, -_fallSpeed);
                CameraShake.Shake(Mathf.Lerp(0.06f, 0.16f, strength), 0.2f);
            }
        }

        if (_collDetect.onGround) _fallSpeed = 0f;
        _wasGrounded = _collDetect.onGround;
    }

    #region Movement
    private void OnMove(Vector2 dir)
    {
        _movementDir = dir;

        UpdateFacing(dir);
    }

    // Facing
    private void UpdateFacing(Vector2 dir)
    {
        if (dir.x != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(dir.x) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
    #endregion

    #region Jumping
    private void OnJumpButtonPressed()
    {
        JumpPressedRemember = JumpPressedRememberTime;
    }

    // Variable Height Jump
    private void OnJumpButtonReleased()
    {
        if(_rb.linearVelocity.y > 0)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * JumpHeightModifier);
        }
    }
    #endregion
}
