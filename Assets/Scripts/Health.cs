using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] int MaxHealth = 25;
    [SerializeField] int CurrentHealth;

    public event Action OnDamage;
    public event Action OnDeath;

   

    private void Start()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        if(CurrentHealth <= 0) return;

        CurrentHealth = CurrentHealth - damage;
        OnDamage?.Invoke();

        if(CurrentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }

  
}
