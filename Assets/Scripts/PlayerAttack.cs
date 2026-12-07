using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] SwordScript sword;
    [SerializeField] float baseDamage = 25f;
    [SerializeField] float range = 5f;
    [SerializeField, Range(0f, 180f)] float arc = 90f;

    public Transform Target { get; set; }

    void OnEnable() => sword.SwingPeaked += OnSwingPeak;
    void OnDisable() => sword.SwingPeaked -= OnSwingPeak;
    void OnSwingPeak() => Attack(HitQuality.Perfect); //temp

    public void Attack(HitQuality quality)
    {
        if (Target == null || quality == HitQuality.Miss) return;

        Vector3 to = Target.position - transform.position;
        to.y = 0f;

        if (to.magnitude > range) return;
        if (Vector3.Angle(transform.forward, to) > arc * 0.5f) return;

        var target = Target.GetComponentInParent<IDamageable>();
        if (target == null || target.IsDead) return;

        float multiplier = quality == HitQuality.Perfect ? 1f : 0.6f;
        target.TakeDamage(new DamageInfo(baseDamage * multiplier, quality, transform));
    }

}
