using System;
using UnityEngine;

public class StateTransition
{
    #region Properties
    public States TargetState { get; }
    public Func<bool> Condition { get; }
    public int Priority { get; }
    #endregion

    #region Constructor
    public StateTransition(States targetState, Func<bool> condition, int priority = 0)
    {
        TargetState = targetState;
        Condition = condition;
        Priority = priority;
    }
    #endregion

}
