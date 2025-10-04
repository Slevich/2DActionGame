using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class StateMachineController : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private StatesDataUpdater _dataUpdater;
    [SerializeField] 
    private StateBehaviour[] _stateBehaviours;
    
    [Header("Display.")]
    [SerializeField]
    private string _currentStateName = String.Empty;
    
    private StateMachine _stateMachine;
    private ActionUpdate _update;
    private Action _updateAction;
    private StateBehaviour _currentStateBehaviour;
    private States _lastState = States.Idle;
    #endregion

    #region Properties
    public UnityEvent<StateBehaviour> OnCurrentStateTickEvent { get; set; } = new UnityEvent<StateBehaviour>();
    public UnityEvent<States> OnCurrentStateChangedEvent { get; set; } = new UnityEvent<States>();
    #endregion
    
    #region Methods
    private void Awake()
    {
        if(_stateBehaviours.Length == 0)
            FindChildStates();
        
        _stateMachine = new StateMachine();
        foreach (StateBehaviour stateBehaviour in _stateBehaviours)
        {
            _stateMachine.AddState(stateBehaviour);
            stateBehaviour.enabled = false;
            stateBehaviour.Data = _dataUpdater;
        }
        _stateMachine.ChangeState(States.Idle);
        _lastState = States.Idle;
        
        _update = new ActionUpdate();
        _updateAction = delegate
        {
            _currentStateName = _stateMachine.CurrentState.ID.ToString();
            _currentStateBehaviour = (StateBehaviour)_stateMachine.CurrentState;
            OnCurrentStateTickEvent?.Invoke(_currentStateBehaviour);
            _stateMachine.Tick();

            if(_stateMachine.CurrentState.ID != _lastState)
                OnCurrentStateChangedEvent?.Invoke(_stateMachine.CurrentState.ID);
            
            _lastState = _stateMachine.CurrentState.ID;
        };
    }

    private void OnEnable() => _update.StartUpdate(_updateAction);

    private void OnDisable() => _update.StopUpdate();

    [ExecuteInEditMode]
    public void FindChildStates()
    {
        _stateBehaviours = new StateBehaviour[0];
        
        Component[] components = ComponentsSearcher.GetComponentsOfTypeFromObjectAndAllChildren(gameObject, typeof(StateBehaviour));

        if (components.Length > 0)
        {
            _stateBehaviours = new StateBehaviour[components.Length];

            for (int i = 0; i < components.Length; i++)
            {
                _stateBehaviours[i] = (StateBehaviour)components[i];
            }
        }
    }
    #endregion
}

#if UNITY_EDITOR
[CustomEditor(typeof(StateMachineController))]
public class StateMachineRunnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        serializedObject.Update();
        
        GUILayout.Space(15);
        if(GUILayout.Button("Find states!"))
            ((StateMachineController)target).FindChildStates();
        
        serializedObject.ApplyModifiedProperties();
    }
}
#endif