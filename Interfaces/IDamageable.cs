using UnityEngine;
using System;

public interface IDamageable : IBaseMonobehaviourInterface
{
    int CurrentHealth { get; set; }
    //int MaxHealth { get; }
    void TakeDamage(int damageAmount);
    void Heal(int healAmount);
    void Die();

    public event Action<IDamageable> OnDeathNew;
}
// public interface IDamageable<T> : IDamageable where T : MonoBehaviour
// {
//     event Action<T> OnDeath;
// }