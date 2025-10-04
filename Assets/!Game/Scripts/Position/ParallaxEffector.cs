using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ParallaxEffector : MonoBehaviour
{
    #region Fields
    [SerializeField]
    private ParallaxTarget[] _parallaxTargets = Array.Empty<ParallaxTarget>();
    
    private Camera _mainCamera;
    private Vector3 _lastCameraPosition = Vector3.zero;
    private ActionUpdate _update;
    private Action _updateAction;
    #endregion
    
    #region Methods
    private void Awake()
    {
        _mainCamera = Camera.main;
        _lastCameraPosition = _mainCamera.transform.position;
        _update = new ActionUpdate();
        _updateAction = ApplyParallaxEffectAsync;
    }

    private void ApplyParallaxEffectAsync()
    {
        Vector3 delta = _mainCamera.transform.position - _lastCameraPosition;

        foreach (ParallaxTarget target in _parallaxTargets)
        {
            if(target.Targets.Count == 0)
                continue;
            
            target.Targets.ForEach((t) =>
            {
                if(t != null)
                    t.position += -delta * target.ParallaxFactor * Time.deltaTime;
            });
        }
        
        _lastCameraPosition = _mainCamera.transform.position;
    }

    private void OnEnable() => _update.StartUpdate(_updateAction);
    private void OnDisable() => _update.StopUpdate();
    #endregion
}

[System.Serializable]
public class ParallaxTarget
{
    [field: SerializeField]
    public string Name { get; set; } = "ParallaxTarget";
    
    [field: Tooltip("Transform moves with this parallax factor."), SerializeField]
    public List<Transform> Targets { get; set; } = new List<Transform>();

    [field: Tooltip("Parallax speed modifier."), SerializeField, Range(0f, 100f)]
    public float ParallaxFactor { get; set; } = 0.5f;
}