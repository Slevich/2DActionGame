using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

public abstract class StateBehaviour : MonoBehaviour, IState
{
    #region Fields
    [Header("Base settings.")]
    [SerializeField] 
    private States _stateId;
    
    protected List<StateTransition> _transitions = new List<StateTransition>();
    #endregion

    #region Properties
    public States ID => _stateId;
    public StatesDataUpdater Data { get; set; }
    #endregion

    #region Methods
    public virtual void OnEnter() { enabled = true; }
    public virtual void OnExit() { enabled = false; }
    public virtual void Tick() { }
    public List<StateTransition> GetTransitions() => _transitions;
    
    protected void AddTransition(States target, System.Func<bool> condition, int priority = 0)
    {
        _transitions.Add(new StateTransition(target, condition, priority));
    }
    
    protected bool MovementIsBlocked(float direction)
    {
        if(direction == 0)
            return false;

        if (direction > 0)
            return Data.BlockForward;
        else if(direction < 0)
            return Data.BlockBackward;
        
        return false;
    }

    protected bool MovementIsVoid(float direction)
    {
        if(direction == 0)
            return false;

        if (direction > 0)
            return Data.VoidForward;
        else if(direction < 0)
            return Data.VoidBackward;
        
        return false;
    }
    #endregion
}