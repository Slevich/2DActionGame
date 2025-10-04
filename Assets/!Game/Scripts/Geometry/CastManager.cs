using System;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class CastManager : MonoBehaviour
{
    #region Fields
    [Header("Box casts.")]
    [SerializeField]
    private Box2DCast[] _boxesCasts = Array.Empty<Box2DCast>();
    [Header("Line casts.")]
    [SerializeField]
    private Line2DCast[] _lineCasts = Array.Empty<Line2DCast>();
    
    private ActionUpdate _update;
    private Action _updateAction;
    #endregion

    #region Properties
    public Subject<CastHit[]> OnCastHits { get; set; }
    #endregion
    
    #region Methods
    private void Awake()
    {
        _update = new ActionUpdate();
        OnCastHits = new Subject<CastHit[]>();
        _updateAction = CastAll;
    }

    private void CastAll()
    {
        List<CastHit> hits = new List<CastHit>();
        
        if (_boxesCasts.Length > 0)
        {
            foreach (Box2DCast boxCast in _boxesCasts)
            {
                boxCast.Hits = Physics2D.BoxCastAll(boxCast.Box.Center, boxCast.Box.Size, 0, Vector3.zero, 0, boxCast.Layer);
                if(boxCast.Hits.Length > 0)
                {
                    foreach (RaycastHit2D hit in boxCast.Hits)
                    {
                        hits.Add(new CastHit(boxCast.Type, hit));
                    }
                }
            }
        }
        
        if (_lineCasts.Length > 0)
        {
            foreach (Line2DCast lineCast in _lineCasts)
            {
                lineCast.Hits = Physics2D.LinecastAll(lineCast.Line.Origin, lineCast.Line.End, lineCast.Layer);
                if(lineCast.Hits.Length > 0)
                {
                    foreach (RaycastHit2D hit in lineCast.Hits)
                    {
                        hits.Add(new CastHit(lineCast.Type, hit));
                    }
                }
            }
        }
        
        OnCastHits.OnNext(hits.ToArray());
    }
    
    private void OnEnable() => _update.StartUpdate(_updateAction);
    private void OnDisable() => _update.StopUpdate();
    #endregion
}

public class CastHit
{
    public CastType CastType { get; private set; } = CastType.Ground;
    public RaycastHit2D Hit { get; private set; }

    public CastHit(CastType Type, RaycastHit2D RaycastHit)
    {
        CastType = Type;
        Hit = RaycastHit;
    }
}

[Serializable]
public class Box2DCast
{
    [field: SerializeField] 
    public CastType Type { get; set; } = CastType.Ground;

    [field: SerializeField]
    public Box2D Box { get; set; }

    [field: SerializeField] 
    public LayerMask Layer { get; set; } = 0;
    
    public RaycastHit2D[] Hits { get; set; } = Array.Empty<RaycastHit2D>();
}

[Serializable]
public class Line2DCast
{
    [field: SerializeField] 
    public CastType Type { get; set; } = CastType.Ground;

    [field: SerializeField]
    public Line2D Line { get; set; }

    [field: SerializeField] 
    public LayerMask Layer { get; set; } = 0;
    
    public RaycastHit2D[] Hits { get; set; } = Array.Empty<RaycastHit2D>();
}

public enum CastType
{
    Ground,
    Void,
    Stop,
    Target
}