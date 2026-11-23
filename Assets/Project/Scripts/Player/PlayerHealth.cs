// PlayerHealth.cs
using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IHealth
{
    [SerializeField, Min(1)] private int _maxHealth = 3;
    [SerializeField, Min(0f)] private float _invulnerableTime = 0.5f;

    private int _health;
    private float _invulnerableUntil;

    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _health <= 0;

    public event Action<int> HealthChanged; // for UI
    public event Action Died;               // fires once when player is dead

    private void Awake() => _health = _maxHealth;

    /// <summary>Heal the player if there not dead and health is less then maxHealth then Invoke HealthChange</summary>
    public void Heal() {
        if (IsDead || _health >= _maxHealth) return;

        _health++;
        HealthChanged?.Invoke(_health);
    }

    /// <summary>Damage the player, make invulnerable for a time and invoke HealthChange for HUD elements</summary>
    public void Damage() {
        if (IsDead || Time.time < _invulnerableUntil) return;

        _health--;
        _invulnerableUntil = Time.time + _invulnerableTime;
        HealthChanged?.Invoke(_health);

        if (IsDead)
            Died?.Invoke();
    }
}