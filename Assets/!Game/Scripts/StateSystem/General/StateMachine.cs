using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StateMachine
{
    #region Fields
    private IState _currentState;
    private List<IState> _states = new List<IState>();
    #endregion
    
    #region Properties
    public IState CurrentState => _currentState;
    #endregion
    
    #region Methods
    public void AddState(IState state)
    {
        if (!_states.Contains(state))
            _states.Add(state);
    }
    
    public void ChangeState(States stateId)
    {
        var newState = _states.FirstOrDefault(state => state.ID == stateId);
        
        if (newState == null || _currentState == newState)
            return;

        _currentState?.OnExit();
        _currentState = newState;
        _currentState?.OnEnter();
    }

    public void Tick()
    {
        if (_currentState == null) 
            return;
        
        List<StateTransition> transitions = _currentState.GetTransitions();
        StateTransition validTransition = transitions
            .Where(trans => trans.Condition())
            .OrderByDescending(trans => trans.Priority) // приоритет
            .FirstOrDefault();
        
        if (validTransition != null)
            ChangeState(validTransition.TargetState);
        
        _currentState?.Tick();
    }
    #endregion
}
