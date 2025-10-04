using System;
using UnityEngine;

public class PlayerDeathState : StateBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Transform _playerBody;
    [SerializeField]
    private Health _playerHealth;
    [Header("Settings.")] 
    [SerializeField] 
    private float _teleportationDelay = 1.5f;

    private ActionTimer _timer;
    private bool _ended = false;
    #endregion
    
    #region Methods

    private void Awake()
    {
        AddTransition(States.Idle, () => _ended, priority: 1);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _ended = false;
        
        if (_timer == null)
            _timer = new ActionTimer();

        Action timerAction = delegate
        {
            if (CurrentCheckPoint.Instance != null && CurrentCheckPoint.Instance.Point != null)
            {
                if (_playerBody != null)
                {
                    _playerBody.position = CurrentCheckPoint.Instance.Point.transform.position;
                }

                if (_playerHealth != null)
                {
                    _playerHealth.ResetHealth();
                }
            }
            
            _ended = true;
        };
        
        _timer.StartTimerAndAction(_teleportationDelay, timerAction);
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    private void OnDisable()
    {
        if(_timer != null)
            _timer.StopTimer();
    }
    #endregion
}
