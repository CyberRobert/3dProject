using UnityEngine;

public class shadowPeek : MonoBehaviour
{
    [Header("Player")]
    public Camera playerCamera;

    [Header("Model")]
    public Transform shadowVisual;

    [Header("Rotation Settings")]
    public bool facePlayer = true;

    [Header("Peripheral Vision")]
    [Range(0.05f, 0.45f)]
    public float peripheralWidth = 0.3f;

    public float disappearDelay = 0.2f;

    [Header("Fast Mouse Movement")]
    public float fastTurnThreshold = 120f;

    [Header("Reappearance")]
    public float reappearDelay = 5f;

    [Header("Obstacle Detection")]
    public LayerMask obstacleLayers;

    [Header("Body Part Detection")]
    public Transform[] visibilityPoints;

    private Renderer[] rends;

    private bool isHidden = false;

    private float peripheralTimer = 0f;
    private float hiddenTimer = 0f;

    private Vector3 localVisualCenter;
    private Quaternion previousCameraRotation;

    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        rends = GetComponentsInChildren<Renderer>();

        // Calculate center of the complete model
        if (rends.Length > 0)
        {
            Bounds bounds = rends[0].bounds;

            foreach (Renderer rend in rends)
            {
                bounds.Encapsulate(rend.bounds);
            }

            localVisualCenter =
                transform.InverseTransformPoint(bounds.center);
        }
        else
        {
            localVisualCenter = Vector3.zero;
        }

        ShowShadow();

        if (playerCamera != null)
        {
            FacePlayer();

            previousCameraRotation =
                playerCamera.transform.rotation;
        }
    }

    void Update()
    {
        if (playerCamera == null)
            return;

        // Rotate only if Face Player is enabled
        FacePlayer();

        bool peripheral = IsAnyPointPeripheral();

        // Calculate camera turning speed
        float turnAngle = Quaternion.Angle(
            previousCameraRotation,
            playerCamera.transform.rotation
        );

        float turnSpeed =
            turnAngle / Mathf.Max(Time.deltaTime, 0.0001f);

        bool turningFast =
            turnSpeed >= fastTurnThreshold;

        // Detect fast mouse flicks
        bool sweptAcross =
            turningFast &&
            CameraSweptAcrossShadow();

        if (!isHidden)
        {
            // FAST MOUSE MOVEMENT
            if (sweptAcross)
            {
                HideShadow();
            }
            else
            {
                // NORMAL PERIPHERAL DETECTION

                // FIX: No longer requires isWatching
                if (peripheral)
                {
                    peripheralTimer += Time.deltaTime;

                    if (peripheralTimer >= disappearDelay)
                    {
                        HideShadow();
                    }
                }
                else
                {
                    peripheralTimer = 0f;
                }
            }
        }
        else
        {
            // REAPPEARANCE

            hiddenTimer += Time.deltaTime;

            // Only reappear when player looks away
            bool playerLookingAway =
                !IsAnyPointOnScreen();

            if (hiddenTimer >= reappearDelay &&
                playerLookingAway)
            {
                ShowShadow();
            }
        }

        previousCameraRotation =
            playerCamera.transform.rotation;
    }

    // -----------------------------------
    // MODEL CENTER
    // -----------------------------------

    Vector3 GetVisualCenter()
    {
        return transform.TransformPoint(localVisualCenter);
    }

    // -----------------------------------
    // CHECK IF POINT IS ON SCREEN
    // -----------------------------------

    bool IsPointOnScreen(Vector3 point)
    {
        Vector3 viewport =
            playerCamera.WorldToViewportPoint(point);

        if (viewport.z <= 0f)
            return false;

        return viewport.x >= 0f &&
               viewport.x <= 1f &&
               viewport.y >= 0f &&
               viewport.y <= 1f;
    }

    // -----------------------------------
    // CHECK IF POINT IS PERIPHERAL
    // -----------------------------------

    bool IsPointPeripheral(Vector3 point)
    {
        Vector3 viewport =
            playerCamera.WorldToViewportPoint(point);

        if (!IsPointOnScreen(point))
            return false;

        return viewport.x < peripheralWidth ||
               viewport.x > 1f - peripheralWidth;
    }

    // -----------------------------------
    // CHECK LINE OF SIGHT
    // -----------------------------------

    bool HasClearLineOfSight(Vector3 target)
    {
        Vector3 direction =
            target - playerCamera.transform.position;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return true;

        RaycastHit[] hits = Physics.RaycastAll(
            playerCamera.transform.position,
            direction.normalized,
            distance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            // Ignore this Shadow Person's colliders
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
            {
                continue;
            }

            // An obstacle blocks the view
            return false;
        }

        return true;
    }

    // -----------------------------------
    // CHECK IF ANY BODY PART IS VISIBLE
    // -----------------------------------

    bool IsAnyPointVisible()
    {
        if (visibilityPoints == null ||
            visibilityPoints.Length == 0)
        {
            Vector3 center = GetVisualCenter();

            return IsPointOnScreen(center) &&
                   HasClearLineOfSight(center);
        }

        foreach (Transform point in visibilityPoints)
        {
            if (point == null)
                continue;

            if (IsPointOnScreen(point.position) &&
                HasClearLineOfSight(point.position))
            {
                return true;
            }
        }

        return false;
    }

    // -----------------------------------
    // CHECK PERIPHERAL BODY PARTS
    // -----------------------------------

    bool IsAnyPointPeripheral()
    {
        if (visibilityPoints == null ||
            visibilityPoints.Length == 0)
        {
            Vector3 center = GetVisualCenter();

            return IsPointPeripheral(center) &&
                   HasClearLineOfSight(center);
        }

        foreach (Transform point in visibilityPoints)
        {
            if (point == null)
                continue;

            if (IsPointPeripheral(point.position) &&
                HasClearLineOfSight(point.position))
            {
                return true;
            }
        }

        return false;
    }

    // -----------------------------------
    // CHECK IF ANY BODY PART IS ON SCREEN
    // -----------------------------------

    bool IsAnyPointOnScreen()
    {
        if (visibilityPoints == null ||
            visibilityPoints.Length == 0)
        {
            return IsPointOnScreen(GetVisualCenter());
        }

        foreach (Transform point in visibilityPoints)
        {
            if (point == null)
                continue;

            if (IsPointOnScreen(point.position))
            {
                return true;
            }
        }

        return false;
    }

    // -----------------------------------
    // FAST CAMERA MOVEMENT
    // -----------------------------------

    bool CameraSweptAcrossShadow()
    {
        Quaternion currentRotation =
            playerCamera.transform.rotation;

        float rotationAngle = Quaternion.Angle(
            previousCameraRotation,
            currentRotation
        );

        int steps = Mathf.Clamp(
            Mathf.CeilToInt(rotationAngle / 2f),
            1,
            180
        );

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;

            Quaternion sampledRotation =
                Quaternion.Slerp(
                    previousCameraRotation,
                    currentRotation,
                    t
                );

            if (visibilityPoints == null ||
                visibilityPoints.Length == 0)
            {
                if (CheckSweepPoint(
                    GetVisualCenter(),
                    sampledRotation))
                {
                    return true;
                }
            }
            else
            {
                foreach (Transform point in visibilityPoints)
                {
                    if (point == null)
                        continue;

                    if (CheckSweepPoint(
                        point.position,
                        sampledRotation))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    bool CheckSweepPoint(
        Vector3 point,
        Quaternion sampledRotation)
    {
        Vector3 direction =
            point - playerCamera.transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return false;

        direction.Normalize();

        Vector3 sampledForward =
            sampledRotation * Vector3.forward;

        float angle = Vector3.Angle(
            sampledForward,
            direction
        );

        float cameraHalfFOV =
            playerCamera.fieldOfView * 0.5f;

        if (angle <= cameraHalfFOV)
        {
            return HasClearLineOfSight(point);
        }

        return false;
    }

    // -----------------------------------
    // HIDE SHADOW PERSON
    // -----------------------------------

    void HideShadow()
    {
        isHidden = true;

        hiddenTimer = 0f;
        peripheralTimer = 0f;

        foreach (Renderer rend in rends)
        {
            if (rend != null)
            {
                rend.enabled = false;
            }
        }
    }

    // -----------------------------------
    // SHOW SHADOW PERSON
    // -----------------------------------

    void ShowShadow()
    {
        isHidden = false;

        hiddenTimer = 0f;
        peripheralTimer = 0f;

        foreach (Renderer rend in rends)
        {
            if (rend != null)
            {
                rend.enabled = true;
            }
        }
    }

    // -----------------------------------
    // FACE PLAYER
    // -----------------------------------

    void FacePlayer()
    {
        // Preserve manually assigned rotation
        if (!facePlayer)
            return;

        if (playerCamera == null)
            return;

        Vector3 direction =
            playerCamera.transform.position -
            transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }
}