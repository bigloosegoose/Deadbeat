using UnityEngine;
using UnityEngine.InputSystem;

public class SwordScript : MonoBehaviour
{
    [SerializeField] Transform restPose;
    [SerializeField] Vector2 reach = new Vector2(0.35f, 0.25f);
    [SerializeField] float maxRoll = 35f;
    [SerializeField] float maxPitch = 20f;
    [SerializeField] float smoothing = 20f;

    public bool Following; //synonymous to lockedOn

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
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, t);

    }

}
