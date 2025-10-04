using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UniRx;

public class StatesDataUpdater : MonoBehaviour, IDirection
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private StateMachineController _stateMachineController;
    [SerializeField]
    private CastManager _castManager;
    [SerializeField] 
    private Transform _body;
    [SerializeField] 
    private Rigidbody2D _rigidbody;
    [SerializeField]
    private Health _health;

    private IDirection _directionImplementation;

    #endregion

    #region Properties
    public bool IsGrounded { get; private set; } = true;
    public bool VoidForward { get; private set; } = false;
    public bool VoidBackward { get; private set; } = false;
    public bool BlockForward { get; private set; } = false;
    public bool BlockBackward { get; private set; } = false;
    public bool HasTarget { get; private set; } = false;
    public Transform Target { get; private set; } = null;
    public float Velocity { get; private set; } = 0f; 
    public float MoveDirection { get; private set; } = 0f;
    public bool IsDead { get; private set; } = false;
    public bool IsLookForward { get; private set; } = true;
    
    public Action<Direction> OnDirectionChangeCallback { get; set; }
    #endregion
    
    #region Methods
    private void Start()
    {
        if(_castManager == null)
            return;
        
        _castManager.OnCastHits.Subscribe(hits => UpdateStatesValues(hits)).AddTo(this);
    }
    
    protected void UpdateStatesValues(CastHit[] hits)
    {
        if (_rigidbody != null)
        {
            Velocity = Math.Abs(_rigidbody.linearVelocityX);
            float linearVelocityX = _rigidbody.linearVelocityX;

            if (linearVelocityX < 0.1 && linearVelocityX > -0.1)
                MoveDirection = 0;
            else
                MoveDirection = MathF.Sign(linearVelocityX);

            if (MoveDirection > 0)
            {
                OnDirectionChangeCallback?.Invoke(Direction.Right);
                IsLookForward = true;
            }
            else if (MoveDirection < 0)
            {
                OnDirectionChangeCallback?.Invoke(Direction.Left);
                IsLookForward = false;
            }
        }
        
        if(_health != null)
            IsDead = _health.IsDead;
        
        if (hits.Length == 0)
        {
            IsGrounded = false;
            VoidBackward = true;
            VoidForward = true;
            BlockForward = false;
            BlockBackward = false;
            HasTarget = false;
            Target = null;
            return;
        }

        IEnumerable<CastHit> groundHits = hits.Where(hit => hit.CastType == CastType.Ground);
        IsGrounded = groundHits.Count() > 0;
        
        IEnumerable<CastHit> voidHits = hits.Where(hit => hit.CastType == CastType.Void);
        if (voidHits.Count() > 0)
        {
            voidHits = voidHits.OrderByDescending(hit => hit.Hit.point.x);
            VoidForward = !(voidHits.First().Hit.point.x > _body.position.x);
            VoidBackward = !(voidHits.Last().Hit.point.x < _body.position.x);
        }
        else
        {
            VoidBackward = true;
            VoidForward = true;
        }
        
        IEnumerable<CastHit> stopHits = hits.Where(hit => hit.CastType == CastType.Stop);
        if (stopHits.Count() > 0)
        {
            stopHits = stopHits.OrderByDescending(hit => hit.Hit.point.x);
            BlockForward = stopHits.First().Hit.point.x > _body.position.x;
            BlockBackward = stopHits.Last().Hit.point.x < _body.position.x;
        }
        else
        {
            BlockForward = false;
            BlockBackward = false;
        }
        
        IEnumerable<CastHit> targetHits = hits.Where(hit => hit.CastType == CastType.Target);
        if (targetHits.Count() > 0)
        {
            HasTarget = true;
            Target = targetHits.First().Hit.collider.transform;
        }
        else
        {
            HasTarget = false;
            Target = null;
        }
    }
    #endregion
}
