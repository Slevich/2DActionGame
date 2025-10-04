using System;
using UniRx;
using UnityEngine;

public class PlayerMoveState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;

    [Header("Settings.")] 
    [SerializeField, Range(0f, 1000f)]
    private float _speed = 1f;
    private Vector2 _inputDirection = Vector2.zero;
    #endregion
    
    #region Methods
    private void Awake()
    {
        AddTransition(States.Idle, () => Data.IsGrounded
                                                        && (MovementIsBlocked(InputHandler.MovementInputDirection.x)
                                                        || InputHandler.MovementInputDirection.x == 0), priority: 1);
        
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
    }

    public override void Tick()
    {
        if (_rigidbody2D != null)
        {
            _inputDirection = InputHandler.MovementInputDirection;
            _rigidbody2D.linearVelocityX = _inputDirection.normalized.x * _speed * Time.fixedDeltaTime; 
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }
    #endregion
}
