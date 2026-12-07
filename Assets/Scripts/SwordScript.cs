using UnityEngine;
using UnityEngine.InputSystem;

public class SwordScript : MonoBehaviour
{
    [SerializeField] InputActionReference attack;
    [SerializeField] Transform restPose;
    [SerializeField] Vector2 reach = new Vector2(0.35f, 0.25f);
    [SerializeField] float maxRoll = 35f;
    [SerializeField] float maxPitch = 20f;
    [SerializeField] float smoothing = 20f;

    [Header("Attack Parameters")]
    [SerializeField] public float attackSpeed = 1f;
    [SerializeField] public float maxSwordSwing = 90f;
    [SerializeField] AnimationCurve swingCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f));

    public bool Following; //synonymous to lockedOn
    Quaternion followRot;
    float attackProgress;
    bool attacking;

    public event System.Action SwingPeaked;
    bool peakFired;

    void Start() => followRot = transform.localRotation;

    private void LateUpdate()
    {
        Vector2 normalized = Vector2.zero;
        if (Following)
        {
            Vector2 position = Mouse.current.position.ReadValue();
            normalized = new Vector2(position.x / Screen.width, position.y / Screen.height) * 2f - Vector2.one;
            normalized = Vector2.ClampMagnitude(normalized, 1f);

        }

        Vector3 targetPos = restPose.localPosition + new Vector3(normalized.x * reach.x, normalized.y * reach.y, 0f);
        Quaternion targetRot = restPose.localRotation * Quaternion.Euler(normalized.y * maxPitch, 0f, -normalized.x * maxRoll);

        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, t);
        followRot = Quaternion.Slerp(followRot, targetRot, t);

        if (!attacking && Mouse.current.leftButton.wasPressedThisFrame)
        {
            attacking = true;
            peakFired = false;
            attackProgress = 0f;
        }

        float swing = 0f;
        if (attacking)
        {
            attackProgress += Time.deltaTime * attackSpeed;
            swing = maxSwordSwing * swingCurve.Evaluate(Mathf.Clamp01(attackProgress));
            if(!peakFired && attackProgress >= 0.3f) { peakFired = true; SwingPeaked?.Invoke(); }
            if (attackProgress >= 1f) attacking = false;
        }

        transform.localRotation = Quaternion.Euler(swing, 0f, 0f) * followRot;

    }

}
