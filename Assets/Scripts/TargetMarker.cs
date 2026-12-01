//using System.Numerics;
using System.Drawing;
using UnityEngine;

public class TargetMarker : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] RectTransform dot;
    [SerializeField] float dotSmoothing = 18f;

    Transform target;

    public void SetTarget(Transform t) => target = t;

    void LateUpdate()
    {
        Vector3 desired = new Vector3(Screen.width / 2, Screen.height / 2, 0f); //screenCenter obv

        if (target != null)
        {
            Vector3 point = cam.WorldToScreenPoint(target.position);
           //bool inFront = point.z > 0f;
            dot.position = new Vector3(point.x, point.y, point.z);
            return;
        }


        float t = 1f - Mathf.Exp(-dotSmoothing * Time.deltaTime);
        dot.position = Vector3.Lerp(dot.position, desired, t);
    }
}
