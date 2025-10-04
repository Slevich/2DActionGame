using System;
using UniRx;
using UnityEngine;

public class PlayerIdleState : StateBehaviour
{
    #region Fields
    [Header("References")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;
    #endregion

    #region Methods
    private void Awake()
    {
        AddTransition(States.Move, () => Data.IsGrounded 
                                                        && !MovementIsBlocked(InputHandler.MovementInputDirection.x) 
                                                        && InputHandler.MovementInputDirection.x != 0, priority: 1);
        
        AddTransition(States.Attack, () => Data.IsGrounded 
                                                          && InputHandler.AttackButtonPerformed, priority: 2);
        
        AddTransition(States.Jump, () => Data.IsGrounded 
                                                        && InputHandler.JumpButtonPerformed, priority: 2);
        
        AddTransition(States.Fall, () => !Data.IsGrounded, priority: 3);
        
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
    }
    
    public override void OnEnter()
    {
        base.OnEnter();
        _rigidbody2D.linearVelocity = Vector2.zero;
    }

    public override void Tick()
    {
        _rigidbody2D.linearVelocity = Vector2.zero;
    }

    public override void OnExit()
    {
        base.OnExit();
    }
    #endregion
}