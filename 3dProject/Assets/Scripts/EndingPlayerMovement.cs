
using UnityEngine;

public class EndingPlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 4f;
    public float gravity = -19.62f;
    public float jumpHeight = 3f;

    private float verticalVelocity;

    void Update()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Quaternion yawRotation = Quaternion.Euler(
            0f, transform.eulerAngles.y, 0f);

        Vector3 forward = yawRotation * Vector3.forward;
        Vector3 right = yawRotation * Vector3.right;

        Vector3 move = right * x + forward * z;
        move = Vector3.ClampMagnitude(move, 1f);

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = move * speed;
        movement.y = verticalVelocity;

        CollisionFlags flags = controller.Move(
            movement * Time.deltaTime);

        if ((flags & CollisionFlags.Below) != 0 &&
            verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
    }
}
