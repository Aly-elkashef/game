using UnityEngine;
using UnityEngine.InputSystem;

public class CarCameraRig : MonoBehaviour
{
    [Header("Targets")]
    public Transform player;              // PlayerCar
    public Transform cockpitAnchor;       // PlayerCar/CamAnchor_Cockpit

    [Header("Smoothing")]
    public float posLerp = 10f;
    public float rotLerp = 12f;

    [Header("FOV")]
    public Camera cam;
    public float cockpitFOV = 60f;
    public float chaseFOV = 70f;
    public bool speedBasedFOV = true;
    public float fovSpeedScale = 0.25f;   // adds up to ~+10 FOV at high speed
    public float fovMaxExtra = 10f;

    [Header("Occlusion (optional)")]
    public bool avoidClip = true;
    public float sphereRadius = 0.3f;
    public float clipBuffer = 0.2f;       // keep a bit off the wall
    public LayerMask occlusionMask = ~0;  // everything by default

    enum ViewMode { Cockpit, Chase }
    ViewMode mode = ViewMode.Chase;

    Rigidbody playerRb;
    Transform currentAnchor;
    Vector3 chaseStartPos;
    Quaternion chaseStartRot;

    void Awake()
    {
        if (!cam) cam = GetComponent<Camera>();
        if (player) playerRb = player.GetComponent<Rigidbody>();

        // Save the initial camera position and rotation as the chase view
        chaseStartPos = transform.localPosition;
        chaseStartRot = transform.localRotation;

        // Start in chase view
        SetView(ViewMode.Chase, instant: true);
    }

    void LateUpdate()
    {
        if (!currentAnchor) return;

        Vector3 desiredPos = currentAnchor.position;
        Quaternion desiredRot = currentAnchor.rotation;

        // Occlusion handling (optional, only for chase)
        // if (avoidClip && mode == ViewMode.Chase && player)
        // {
        //     Vector3 origin = player.position + Vector3.up * 1.0f;
        //     Vector3 toCam = desiredPos - origin;
        //     float dist = toCam.magnitude;
        //     if (Physics.SphereCast(origin, sphereRadius, toCam.normalized, out var hit, dist, occlusionMask, QueryTriggerInteraction.Ignore))
        //     {
        //         desiredPos = hit.point - toCam.normalized * clipBuffer;
        //     }
        // }

        // Smooth follow
        transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-posLerp * Time.deltaTime));
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-rotLerp * Time.deltaTime));

        // FOV logic
        float targetFov = (mode == ViewMode.Cockpit) ? cockpitFOV : chaseFOV;
        if (speedBasedFOV && playerRb)
        {
            float extra = Mathf.Clamp(playerRb.linearVelocity.magnitude * fovSpeedScale, 0f, fovMaxExtra);
            targetFov += extra;
        }
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, 1f - Mathf.Exp(-8f * Time.deltaTime));
    }

    void Update()
    {
        // Press C to toggle between views
        if (Input.GetKeyDown(KeyCode.C))
        {
            SetView(mode == ViewMode.Cockpit ? ViewMode.Chase : ViewMode.Cockpit, instant: false);
        }
    }

    void SetView(ViewMode newMode, bool instant)
    {
        mode = newMode;

        if (mode == ViewMode.Cockpit)
        {
            currentAnchor = cockpitAnchor;
        }
        else
        {
            // Use the camera's starting local position & rotation for chase view
            transform.localPosition = chaseStartPos;
            transform.localRotation = chaseStartRot;
            currentAnchor = transform;
        }

        if (instant && currentAnchor)
        {
            transform.position = currentAnchor.position;
            transform.rotation = currentAnchor.rotation;
            cam.fieldOfView = (mode == ViewMode.Cockpit) ? cockpitFOV : chaseFOV;
        }
    }
}
