using UnityEngine;

public class FootStepAudio : MonoBehaviour
{
    [Header("References")]
    public CharacterController controller;
    public AudioSource footstepSource;

    [Header("Footstep Settings")]
    public float minimumSpeed = 0.1f;

    private Vector3 lastPosition;

    void Start()
    {
        if (controller == null || footstepSource == null)
            return;

        lastPosition = controller.transform.position;

        footstepSource.playOnAwake = false;
        footstepSource.loop = true;
        footstepSource.Stop();
    }

    void LateUpdate()
    {
        if (controller == null || footstepSource == null)
            return;

        Vector3 currentPosition = controller.transform.position;

        Vector3 movement = currentPosition - lastPosition;
        movement.y = 0f;

        float horizontalSpeed = movement.magnitude /
            Mathf.Max(Time.deltaTime, 0.0001f);

        bool isWalking =
            controller.enabled &&
            controller.isGrounded &&
            horizontalSpeed > minimumSpeed;

        if (isWalking)
        {
            if (!footstepSource.isPlaying)
            {
                footstepSource.Play();
            }
        }
        else
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }

        lastPosition = currentPosition;
    }

    void OnDisable()
    {
        if (footstepSource != null)
        {
            footstepSource.Stop();
        }
    }
}
