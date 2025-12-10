using System;
using UnityEngine;

public abstract class BaseCharacter : MonoBehaviour, IDamageable
{
    public BaseData data;

    [field: Header("Extra Polish Refrences")]
    [SerializeField] public SpriteFlash flash;
    [SerializeField] public HealthBar healthBar;
    public ImpactForce impactForce;
    [field: Header("Basic Properites")]

    // [field: SerializeField] public float MoveSpeed { get; set; } = 7;
    [field: Header("Health Properties")]

    //public event Action<BaseCharacter> OnDeath;
    [field: SerializeField] public int CurrentHealth { get; set; }
    // [field: SerializeField] public int MaxHealth { get; set; } = 5;

    public event Action<IDamageable> OnDeathNew;
    public Transform Transform => transform;

    public virtual void InitializeCharacter()
    {
        CurrentHealth = data.MaxHealth;
        flash = GetComponent<SpriteFlash>();
        impactForce = GetComponent<ImpactForce>();
        
        healthBar.SetToFull();
        
    }
    

    public virtual void TakeDamage(int damage)
    {

        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            Die();
        }

        flash.Flash();
    }

    public virtual void Heal(int heal)
    {
        
        if (heal > 0)
        {
            CurrentHealth += heal;
            if (CurrentHealth > data.MaxHealth)
            {
                CurrentHealth = data.MaxHealth;
            }
        }
    }

    public virtual void Die()
    {
        OnDeathNew?.Invoke(this);
    }
    
    
}



