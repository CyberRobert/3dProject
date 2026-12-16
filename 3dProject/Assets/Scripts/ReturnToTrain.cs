using UnityEngine;
using System.Collections;

public class ReturnToTrain : MonoBehaviour
{
    public CharacterController characterController;

    [Header("Movement")]
    public float returnSpeed = 3f;
    public float waypointDistance = 0.15f;

    [Header("Safe Path Back to Train")]
    public Transform[] returnWaypoints;

    [Header("Player Movement Script")]
    public MouseMovement mouseMovement;
    public PlayerMovement playerMovement;

    public ExplorationManager explorationManager;

    public Transform finalFacingPoint;
    public Transform playerHead;

    private int currentWaypoint = 0;
    private bool turning = false;
    private bool returning = false;

    public void BeginReturn()
    {
        if (returning || turning)
            return;

        if (returnWaypoints.Length == 0)
        {
            Debug.LogError("No return waypoints have been assigned.");
            return;
        }

        currentWaypoint = 0;
        turning = true;

        if (mouseMovement != null)
        {
            mouseMovement.enabled = false;
        }

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        StartCoroutine(TurnThenWalk());
    }

    private IEnumerator TurnThenWalk()
    {
        Transform firstWaypoint = returnWaypoints[0];

        Vector3 direction = firstWaypoint.position - transform.position;

        // Ignore height so the player only turns left or right.
        Vector3 flatDirection = new Vector3(
            direction.x,
            0f,
            direction.z
        );

        if (flatDirection != Vector3.zero)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(flatDirection);

            // Finish rotating completely before walking.
            while (Quaternion.Angle(
                transform.rotation,
                targetRotation) > 0.5f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    180f * Time.deltaTime
                );

                yield return null;
            }

            transform.rotation = targetRotation;
        }

        turning = false;
        returning = true;

        Debug.Log("Player finished turning and is now walking.");
    }

    private void Update()
    {
        if (!returning)
            return;

        if (currentWaypoint >= returnWaypoints.Length)
        {
            returning = false;

            if (finalFacingPoint != null)
            {
                transform.rotation = Quaternion.Euler(
                    0f,
                    finalFacingPoint.eulerAngles.y,
                    0f
                );
            }

            if (playerHead != null)
            {
                playerHead.localRotation = Quaternion.identity;
            }

            if (explorationManager != null)
            {
                explorationManager.PlayerReachedTrain();
            }

            return;
        }

        Transform target = returnWaypoints[currentWaypoint];

        Vector3 direction = target.position - transform.position;

        if (direction.magnitude <= waypointDistance)
        {
            currentWaypoint++;
            return;
        }

        Vector3 movement =
            direction.normalized * returnSpeed * Time.deltaTime;

        characterController.Move(movement);
    }
}
