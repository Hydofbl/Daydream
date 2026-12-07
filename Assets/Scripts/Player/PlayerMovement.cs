using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour, IResettable
{
    private Rigidbody2D _rb;
    private CollisionDetect _collDetect;
    private Vector2 _movementDir;

    [Header("Stats")]
    public float MovementSpeed = 12;
    public float JumpForce = 15;
    [Range(0f, 1f)]
    public float JumpHeightModifier = 0.5f;

    // Raised on every jump with the number of heavy items carried
    public event System.Action<int> Jumped;

    [Header("Weight")]
    [Tooltip("Jump height for 0, 1, 2... heavy items carried, as a part of the full jump. The last value is used for more items.")]
    public float[] JumpHeightByHeavyItems = { 1f, 0.667f, 0.333f };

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
    private Vector3 _startScale = Vector3.one;

    private void Start()
    {
        InputManager.Instance.OnMove += OnMove;
        InputManager.Instance.OnJumpButtonPressed += OnJumpButtonPressed;
        InputManager.Instance.OnJumpButtonReleased += OnJumpButtonReleased;

        _rb = GetComponent<Rigidbody2D>();
        _collDetect = GetComponent<CollisionDetect>();
        _startScale = transform.localScale;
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
            _rb.linearVelocity += Vector2.up * JumpForce * WeightJumpMultiplier();

            AudioManager.PlaySfx(JumpSound);
            Jumped?.Invoke(InventoryManager.Instance != null ? InventoryManager.Instance.HeavyCount : 0);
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

    // Jump height grows with the square of the jump speed, so the speed takes the square root
    private float WeightJumpMultiplier()
    {
        if (InventoryManager.Instance == null || JumpHeightByHeavyItems == null || JumpHeightByHeavyItems.Length == 0)
            return 1f;

        int heavy = Mathf.Clamp(InventoryManager.Instance.HeavyCount, 0, JumpHeightByHeavyItems.Length - 1);
        return Mathf.Sqrt(Mathf.Max(0f, JumpHeightByHeavyItems[heavy]));
    }

    // Back in bed: standing still, facing the way the scene placed us
    public void ResetForRun()
    {
        _rb.linearVelocity = Vector2.zero;
        _movementDir = Vector2.zero;
        JumpPressedRemember = 0f;
        GroundedRemember = 0f;
        _wasGrounded = true;
        _fallSpeed = 0f;
        transform.localScale = _startScale;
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
