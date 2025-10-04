using System;
using UnityEngine;

public interface IDamageable
{
    Action<int, int> OnHealthChanged { get; set; }
    void CauseDamage(int DamageAmount);
}
