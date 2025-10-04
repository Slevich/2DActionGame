using UnityEngine;

public class PlayerJumpState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;
    [Header("Settings.")]
    [SerializeField, Range(0f, 100f)]
    private float _jumpForce = 5f;
    #endregion

    #region Properties
    
    #endregion
    
    #region Methods
    private void Awake()
    {
        AddTransition(States.Fall, () => !Data.IsGrounded 
                                                        && _rigidbody2D.linearVelocityY <= 0f, priority: 1);
        
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
    }

    public override void OnEnter()
    {
        base.OnEnter();

        if (_rigidbody2D != null)
        {
            _rigidbody2D.linearVelocityY = _jumpForce;
            
            if(_rigidbody2D.linearVelocityX == 0)
                _rigidbody2D.linearVelocityX = InputHandler.MovementInputDirection.x * _jumpForce;
        }
    }

    public override void Tick()
    {
        if (_rigidbody2D != null)
        {
            _rigidbody2D.linearVelocityX = InputHandler.MovementInputDirection.x * (_jumpForce / 2);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }
    #endregion
}
