using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyDeath : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] string dieTrigger = "Die";
    [SerializeField] float destroyDelay = 4f;

    Health health;

    void Awake() => health = GetComponent<Health>();
    void OnEnable() => health.Died += OnDied;
    void OnDisable() => health.Died -= OnDied;

    void OnDied()
    {
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        gameObject.tag = "Untagged";
        if (animator) animator.SetTrigger(dieTrigger);
        Destroy(gameObject, destroyDelay);
    }
 
}
