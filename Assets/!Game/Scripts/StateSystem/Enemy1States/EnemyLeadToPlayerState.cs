using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyLeadToPlayerState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;

    [Header("Settings.")]
    [SerializeField, Range(0f, 1000f)]
    private float _speed = 5f;
    
    private float _direction = 0f;
    #endregion
    
    #region Methods

    private void Awake()
    {
        AddTransition(States.Idle, () => Data.IsGrounded 
                                                        && (MovementIsBlocked(_direction) || MovementIsVoid(_direction) || !Data.HasTarget), priority: 1);
        
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _rigidbody2D.linearVelocity = Vector2.zero;
    }

    public override void Tick()
    {
        if(Data.Target == null)
            return;
        
        _direction = (Data.Target.position - _rigidbody2D.transform.position).normalized.x;
        _rigidbody2D.linearVelocityX = _direction * _speed * Time.deltaTime;
    }

    public override void OnExit()
    {
        base.OnExit();
    }
    #endregion
}
