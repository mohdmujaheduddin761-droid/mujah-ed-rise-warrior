using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 12f;
    public float gravity = -20f;
    public Transform cameraTransform;
    CharacterController controller;
    Vector3 verticalVelocity;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 input = new Vector3(x, 0, z);
        Vector3 direction = input;
        if (cameraTransform)
        {
            Vector3 forward = cameraTransform.forward; forward.y = 0;
            Vector3 right = cameraTransform.right; right.y = 0;
            direction = (forward.normalized * z + right.normalized * x).normalized;
        }
        controller.Move(direction * moveSpeed * Time.deltaTime);
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
