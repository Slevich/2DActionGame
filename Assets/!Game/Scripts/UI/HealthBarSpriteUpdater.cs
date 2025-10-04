using System;
using UnityEngine;

public class HealthBarSpriteUpdater : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Health _health;

    private Vector3 _startScale = Vector3.one;
    #endregion
    
    #region Methods

    private void Awake()
    {
        _startScale = transform.localScale;
    }

    private void UpdateBar(float currentHealth, float maxHealth)
    {
        Vector3 newScale = _startScale;
        newScale.x = _startScale.x * (currentHealth / maxHealth);
        transform.localScale = newScale;
    }
    
    private void OnEnable()
    {
        if (_health != null)
            _health.OnHealthChanged += (cur, max) => UpdateBar(cur, max);
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnHealthChanged -= (cur, max) => UpdateBar(cur, max);
    }
    #endregion
}
