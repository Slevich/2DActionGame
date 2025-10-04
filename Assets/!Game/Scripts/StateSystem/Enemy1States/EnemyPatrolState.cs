using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyPatrolState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;

    [Header("Settings.")]
    [SerializeField, Range(0f, 1000f)]
    private float _speed = 5f;
    [SerializeField, Range(0f, 10f)]
    private float _minMoveTimer = 1f;
    [SerializeField, Range(0f, 10f)]
    private float _maxMoveTimer = 2f;

    private float _timer = 0f;
    private float _randomTimer = 1f;
    private float _direction = 0f;
    private float _playerDirection = 0f;
    #endregion

    #region Methods
    private void OnValidate()
    {
        if (_minMoveTimer >= _maxMoveTimer)
            _minMoveTimer = Mathf.Clamp(_maxMoveTimer, 0f, _maxMoveTimer - 0.1f);
    }

    private void Awake()
    {
        AddTransition(States.Idle, () => Data.IsGrounded && _timer >= _randomTimer, priority: 1);
        AddTransition(States.LeadPlayer, () => Data.IsGrounded && Data.HasTarget && (!MovementIsBlocked(_playerDirection)), priority: 2);
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
        //AddTransition(States.Attack, () => IsGrounded, priority: 2);
        //AddTransition(States.Jump, () => IsGrounded, priority: 2);
        //AddTransition(States.Fall, () => !IsGrounded, priority: 3);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _rigidbody2D.linearVelocity = Vector2.zero;
        _timer = 0f;
        _playerDirection = 0f;
        _randomTimer = 1f;
        _randomTimer = Random.Range(_minMoveTimer, _maxMoveTimer);
        _direction = Random.Range(-1, 2);
        
        if(_direction == 0)
            _direction = 1;
    }

    public override void Tick()
    {
        if ((Data.VoidForward || Data.BlockForward) && _direction > 0)
            _direction *= -1;
        else if((Data.VoidBackward || Data.BlockBackward) && _direction < 0)
            _direction = Math.Abs(_direction);
            
        
        _rigidbody2D.linearVelocityX = _direction * _speed * Time.deltaTime;
        _timer += Time.deltaTime;
        _randomTimer =  Random.Range(_minMoveTimer, _maxMoveTimer);
        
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
