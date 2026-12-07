using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Image fill;

    void OnEnable() => health.Changed += Refresh;
    void OnDisable() => health.Changed -= Refresh;
    void Start() => Refresh(health.Current, health.Max);

    void Refresh(float current, float max) => fill.fillAmount = current / max;
}
