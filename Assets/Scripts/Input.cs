using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

[RequireComponent(typeof(CharacterController))]
public class Input : MonoBehaviour
{

    [Header("Input")]
    [SerializeField] InputActionReference moveRef;
    [SerializeField] InputActionReference lookRef;
    [SerializeField] InputActionReference jumpRef;
    [SerializeField] InputActionReference sprintRef;
    [SerializeField] InputActionReference TargetLockRef;
    

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float sprintSpeed = 9f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Look")]
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float maxLookAngle = 85f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] Health lockedHealth;

    [Header("Target Lock")]
    [SerializeField] private float lockRange = 5f;
    [SerializeField] private float lockTurnSpeed = 10f;
    [SerializeField] TargetMarker marker;


    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] SwordScript sword;
    [SerializeField] PlayerAttack attack;
    static readonly int speedHash = Animator.StringToHash("speed");



    private CharacterController cc;
    //enemy camera lock
    private GameObject LockedEnemy;
    private Transform lockPoint;
    private bool TargetLocked;
    float pitch;
    float verticalVelocity;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        moveRef.action.Enable();
        lookRef.action.Enable();
        jumpRef.action.Enable();
        sprintRef.action.Enable();
        TargetLockRef.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        if (lockedHealth != null) lockedHealth.Died -= ReleaseLock;

        moveRef.action.Disable();
        lookRef.action.Disable();
        jumpRef.action.Disable();
        sprintRef.action.Disable();
        TargetLockRef.action.Disable();
    }

    void Update()
    {

        if (Keyboard.current == null) return;

        if (TargetLocked && LockedEnemy == null) ReleaseLock();

        Look();
        Move();

        if (Keyboard.current.eKey.wasPressedThisFrame) TargetLock();
    }

    void Look()
    {
        if (!TargetLocked)
        {
            Vector2 look = lookRef.action.ReadValue<Vector2>() * lookSensitivity;

            transform.Rotate(0f, look.x, 0f); //yaw say no ahah
            pitch = Mathf.Clamp(pitch - look.y, -30f, maxLookAngle);
            cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f); //camera only
        }
        else //target locked
        {

            Vector3 to = lockPoint.position - cameraHolder.position;
            Vector3 flat = new Vector3(to.x, 0f, to.z);
            float k = 1f - Mathf.Exp(-lockTurnSpeed * Time.deltaTime);

            if (flat.sqrMagnitude > 0.0001f) //correct at slightest deviation
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), k);
            }

            float targetPitch = Mathf.Atan2(-to.y, flat.magnitude) * Mathf.Rad2Deg;
            pitch = Mathf.Lerp(pitch, Mathf.Clamp(targetPitch, minPitch, maxLookAngle), k);
            cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    void Move()
    {
        Vector2 input = moveRef.action.ReadValue<Vector2>();
        float speed = sprintRef.action.IsPressed() ? sprintSpeed : walkSpeed;
        Vector3 horizontal = (transform.right * input.x + transform.forward * input.y) * speed;

        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (cc.isGrounded && jumpRef.action.WasPressedThisFrame()) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);


        verticalVelocity += gravity * Time.deltaTime;
        cc.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);

        float planarSpeed = new Vector3(horizontal.x, 0f, horizontal.z).magnitude;
        animator.SetFloat("Speed", planarSpeed, 0.1f, Time.deltaTime);
    }

    void TargetLock()
    {
        if (TargetLocked) { 
            TargetLocked = false;
            sword.Following = false;
            marker.SetTarget(null);
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Debug.Log("pressed E");
            Collider[] hits = Physics.OverlapSphere(transform.position, 5f);

            foreach (Collider hit in hits)
            {
                Debug.Log("RAN COLLIDER CHECK");

                if (hit.CompareTag("Enemy"))
                {
                    Debug.Log("FOUND ENEMY");
                    LockedEnemy = hit.gameObject;
                    lockedHealth = hit.GetComponentInParent<Health>();
                    if (lockedHealth != null) lockedHealth.Died += ReleaseLock;
                    attack.Target = hit.transform;

                    TargetLocked = true;
                    sword.Following = true;
                    lockPoint = hit.transform.Find("LockOnPoint");
                    marker.SetTarget(lockPoint != null ? lockPoint : hit.transform);
                    Cursor.lockState = CursorLockMode.None;
                    break;
                }

            }
        }
    }

    void ReleaseLock()
    {
        if (lockedHealth != null) lockedHealth.Died -= ReleaseLock;
        lockedHealth = null;
        LockedEnemy = null;
        attack.Target = null;
        

        TargetLocked = false;
        sword.Following = false;
        marker.SetTarget(null);
        Cursor.lockState = CursorLockMode.Locked;
    }

}