using UnityEngine;

public enum HitQuality { Miss, Good, Perfect} 

public readonly struct DamageInfo
{
    public readonly float Amount;
    public readonly HitQuality Quality;
    public readonly Transform Source;

    public DamageInfo(float amount, HitQuality quality = HitQuality.Perfect, Transform source = null)
    {
        Amount = amount;
        Quality = quality;
        Source = source;
    }

}

public interface IDamageable
{
    bool IsDead { get; }
    void TakeDamage(in DamageInfo info);
}
