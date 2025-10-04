using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUpdater : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Health _playerHealth;
    [SerializeField]
    private Image _healthBar;
    #endregion

    #region Methods
    private void OnEnable()
    {
        if(_playerHealth != null)
            _playerHealth.OnHealthChanged += (curHealth, maxHealth) => UpdateHealthBar(curHealth, maxHealth);
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if(_healthBar != null)
            _healthBar.fillAmount = (float)Math.Round((float)currentHealth / (float)maxHealth, 2);
    }

    private void OnDisable()
    {
        if(_playerHealth != null)
            _playerHealth.OnHealthChanged -= (curHealth, maxHealth) => UpdateHealthBar(curHealth, maxHealth);
    }
    #endregion
}
