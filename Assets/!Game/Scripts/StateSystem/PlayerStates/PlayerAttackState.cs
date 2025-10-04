using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerAttackState : StateBehaviour
{
    #region Fields
    [Header("References")]
    [SerializeField] 
    private Rigidbody2D _rigidbody;
    [Header("Settings.")]
    [SerializeField, Range(0f, 10f)]
    private float _stateDuration = 1f;
    [SerializeField, Range(0f, 10f)]
    private float _attackCheckTime = 0.5f;
    [SerializeField]
    private int _damageAmount = 10;
    
    private float _currentTime = 0f;
    private bool _damageProvided = false;
    #endregion
    
    #region Methods
    private void OnValidate()
    {
        if (_attackCheckTime > _stateDuration)
            _attackCheckTime = _stateDuration / 2;
    }

    private void Awake()
    {
        AddTransition(States.Idle, () => Data.IsGrounded 
                                                        && _currentTime >= _stateDuration 
                                                        && InputHandler.MovementInputDirection.x == 0, priority: 1);
        
        AddTransition(States.Move, () => Data.IsGrounded 
                                                        && !MovementIsBlocked(InputHandler.MovementInputDirection.x) 
                                                        && _currentTime >= _stateDuration && InputHandler.MovementInputDirection.x != 0, priority: 1);
        
        AddTransition(States.Jump, () => Data.IsGrounded 
                                                        && InputHandler.JumpButtonPerformed, priority: 2);
        
        AddTransition(States.Fall, () => !Data.IsGrounded, priority: 3);
        
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
    }
    
    public override void OnEnter()
    {
        base.OnEnter();
        _rigidbody.linearVelocityX = 0f;
    }

    public override void Tick()
    {
        if(_currentTime >= _stateDuration)
            return;

        if (!_damageProvided)
        {
            if (_currentTime >= _attackCheckTime)
            {
                if (Data.Target != null)
                {
                    if (((Data.Target.transform.position.x > _rigidbody.transform.position.x) && Data.IsLookForward)
                        || ((Data.Target.transform.position.x < _rigidbody.transform.position.x) && !Data.IsLookForward))
                    {
                        Component infoContainerComponent = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(Data.Target.gameObject, typeof(InfoContainer));

                        if (infoContainerComponent != null)
                        {
                            Health health = ((InfoContainer)infoContainerComponent).Health;

                            if (health != null && !health.IsDead)
                            {
                                health.CauseDamage(_damageAmount);
                            
                                Component animation = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(Data.Target.gameObject, typeof(SpriteFlashAnimation));
                    
                                if(animation != null)
                                    ((SpriteFlashAnimation)animation).PlayAnimation();
                            }
                        }
                    }
                }
                
                _damageProvided = true;
            }
        }
        
        _currentTime += Time.deltaTime;
    }

    public override void OnExit()
    {
        _currentTime = 0f;
        _damageProvided = false;
        base.OnExit();
    }
    #endregion
}
