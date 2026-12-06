using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    private int _currentState;

    public Animator Anim;
    public Rigidbody2D Rb;

    private void Update()
    {
        var state = GetState();

        if (state == _currentState)
            return;

        Anim.CrossFade(state, 0, 0);
        _currentState = state;
    }

    private int GetState()
    {
        if (CollisionDetect.Instance.onGround)
            return Rb.linearVelocity.x == 0 ? Idle : Walk;

        return Jump;
    }

    private static readonly int Idle = Animator.StringToHash("CharacterIdleAnim");
    private static readonly int Walk = Animator.StringToHash("CharacterWalkAnim");
    private static readonly int Jump = Animator.StringToHash("CharacterJumpAnim");
}
