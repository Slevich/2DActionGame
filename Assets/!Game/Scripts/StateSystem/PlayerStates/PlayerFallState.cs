using UnityEngine;

public class PlayerFallState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Rigidbody2D _rigidbody2D;
    #endregion
    
    #region Methods
    private void Awake()
    {
        AddTransition(States.Idle, () => Data.IsGrounded 
                                                        && InputHandler.MovementInputDirection.x == 0, priority: 1);
        
        AddTransition(States.Move, () => Data.IsGrounded 
                                                        && !MovementIsBlocked(InputHandler.MovementInputDirection.x) 
                                                        && InputHandler.MovementInputDirection.x != 0, priority: 1);
        
        AddTransition(States.Death, () => Data.IsDead, priority: 10);
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }
    
    public override void OnExit()
    {
        base.OnExit();
    }
    #endregion
}
