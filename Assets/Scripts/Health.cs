using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] float maxHealth = 100f;

    public float Max => maxHealth;
    public float Current {get; private set;}
    public bool IsDead => Current <= 0f;

    public event System.Action<float, float> Changed; //current and max health
    public event System.Action<DamageInfo> Damaged;
    public event System.Action Died;

    void Awake() => Current = maxHealth; //init

    public void TakeDamage(in DamageInfo info)
    {
        if (IsDead || info.Amount <= 0f) return;

        Current = Mathf.Max(0f, Current - info.Amount);
        Damaged?.Invoke(info);
        Changed?.Invoke(Current, maxHealth);

        if (IsDead) Died?.Invoke();

        Debug.Log(Current);
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        Current = Mathf.Min(maxHealth, Current + amount);
        Changed?.Invoke(Current, maxHealth);
    }

    [ContextMenu("Test Damage 25")]
    void TestDamage() => TakeDamage(new DamageInfo(25f));
}
