using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class CheckPoint : MonoBehaviour
{
    #region Fields
    [Header("Settings.")]
    [SerializeField]
    private LayerMask _layerMask;
    [SerializeField] 
    private UnityEvent _onActivationEvent;
    [SerializeField] 
    private UnityEvent _onDeactivationEvent;

    private CurrentCheckPoint _currentCheckPoint;
    #endregion

    #region Methods

    private void Awake()
    {
        _currentCheckPoint = CurrentCheckPoint.Instance;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Component infoContainerComponent = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(other.gameObject, typeof(InfoContainer));
        if(infoContainerComponent == null)
            return;
        
        if(((InfoContainer)infoContainerComponent).Tag != ColliderTag.Player)
            return;
        
        if (_currentCheckPoint != null)
        {
            if (_currentCheckPoint.Point == null)
            {
                _currentCheckPoint.Point = this;
                Activate();
            }
            else if (_currentCheckPoint.Point != null && _currentCheckPoint.Point != this)
            {
                _currentCheckPoint.Point.Deactivate();
                _currentCheckPoint.Point = this;
                Activate();
            }
        }
    }

    public void Activate()
    {
        _onActivationEvent?.Invoke();
    }

    public void Deactivate()
    {
        _onDeactivationEvent?.Invoke();
    }
    #endregion
}
