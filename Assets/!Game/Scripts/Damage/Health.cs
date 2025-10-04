using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    #region Fields
    [Header("Settings.")] 
    [SerializeField]
    private int _currentHealth = 100;
    
    private int _maxHealth = 100;
    private bool _isDead = false;
    #endregion
    
    #region Properties
    public Action<int, int> OnHealthChanged { get; set; }
    public bool IsDead => _isDead;
    #endregion
    
    #region Methods
    private void Awake()
    {
        _maxHealth = _currentHealth;
    }

    public void CauseDamage(int DamageAmount)
    {
        if(_isDead)
            return;
        
        if(DamageAmount <= 0)
            return;
        
        _currentHealth = Mathf.Clamp(_currentHealth - DamageAmount, 0, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        _isDead = _currentHealth <= 0;
    }

    public void ResetHealth()
    {
        _currentHealth = _maxHealth;
        _isDead = false;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
    #endregion
}
