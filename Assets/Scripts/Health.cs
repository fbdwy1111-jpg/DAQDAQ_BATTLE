using UnityEngine;
using UnityEngine.Events;

// Basic health component for player and bots.
public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float CurrentHealth { get; private set; }
    public UnityEvent onDied;

    void Awake() { CurrentHealth = maxHealth; }

    public void TakeDamage(float amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (CurrentHealth <= 0) onDied?.Invoke();
    }

    public void Heal(float amount)
    {
        if (amount > 0 && CurrentHealth > 0)
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }
}
