using System;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class EnemyDeathState : StateBehaviour
{
    #region Fields
    [Header("References.")] 
    [SerializeField]
    private GameObject _parent;
    [SerializeField]
    private Collider2D _collider;
    [SerializeField]
    private Rigidbody2D _rigidbody2D;
    [Header("Settings.")] 
    [SerializeField] 
    private float _destroyDelay = 1.5f;

    private ActionTimer _timer;
    #endregion
    
    #region Methods
    public override void OnEnter()
    {
        base.OnEnter();

        if (_timer == null)
            _timer = new ActionTimer();
        
        if(_collider != null)
            _collider.enabled = false;

        if(_rigidbody2D != null)
            _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        
        Action timerAction = delegate
        {
            Destroy(_parent.gameObject);
        };
        
        _timer.StartTimerAndAction(_destroyDelay, timerAction);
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
