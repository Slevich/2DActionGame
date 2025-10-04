using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyIdleState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;

    [Header("Settings.")]
    [SerializeField, Range(0f, 10f)]
    private float _minWaitTimer = 1f;
    [SerializeField, Range(0f, 10f)]
    private float _maxWaitTimer = 2f;

    private float _timer = 0f;
    private float _randomTimer = 1f;
    private float _playerDirection = 0f;
    #endregion

    #region Methods

    private void OnValidate()
    {
        if (_minWaitTimer >= _maxWaitTimer)
            _minWaitTimer = Mathf.Clamp(_maxWaitTimer, 0f, _maxWaitTimer - 0.1f);
    }

    private void Awake()
    {
        AddTransition(States.Patrol, () => Data.IsGrounded 
                                                          && _timer >= _randomTimer, priority: 1);
        
        AddTransition(States.Attack, () => Data.IsGrounded 
                                                          && _timer >= _randomTimer
                                                          && Data.HasTarget 
                                                          && (MovementIsBlocked(_playerDirection)), priority: 2);
        
        AddTransition(States.LeadPlayer, () => Data.IsGrounded 
                                                              && Data.HasTarget 
                                                              && (!MovementIsBlocked(_playerDirection)), priority: 2);
        
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _rigidbody2D.linearVelocity = Vector2.zero;
        _playerDirection = 0f;
        _timer = 0f;
        _randomTimer = 1f;
        _randomTimer = Random.Range(_minWaitTimer, _maxWaitTimer);
    }

    public override void Tick()
    {
        _rigidbody2D.linearVelocity = Vector2.zero;
        _timer += Time.deltaTime;
        _randomTimer = Random.Range(_minWaitTimer, _maxWaitTimer);
        
        if(Data.HasTarget)
            _playerDirection = Data.Target.transform.position.x - _rigidbody2D.position.x;
    }

    public override void OnExit()
    {
        _timer = 0f;
        _randomTimer = 1f;
        base.OnExit();
    }
    #endregion
}
