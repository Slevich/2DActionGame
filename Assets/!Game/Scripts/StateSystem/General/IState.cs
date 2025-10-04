using System.Collections.Generic;
using UnityEngine;

public interface IState
{
    #region Properties
    States ID { get; }
    #endregion
    
    #region Methods
    void OnEnter();
    void OnExit();
    void Tick();
    List<StateTransition> GetTransitions();
    #endregion
}

public enum States
{
    Idle,
    Move,
    Jump,
    Fall,
    Climb,
    Attack,
    Death,
    Patrol,
    LeadPlayer
}