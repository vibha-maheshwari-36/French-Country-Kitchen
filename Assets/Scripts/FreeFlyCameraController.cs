using UnityEngine;

// Simple WASD camera/player controller (no physics, no gravity)
public class FreeFlyCameraController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;        // Slow forward/back speed
    public float rotationSpeed = 90f;   // Degrees per second

    Transform playerBody;

    void Start()
    {
        // If camera is parented, rotate/move the parent
        playerBody = transform.parent != null ? transform.parent : transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleCursorToggle();
    }

    void HandleMovement()
    {
        float move = Input.GetAxis("Vertical"); // W / S

        Vector3 movement =
            playerBody.forward * move * moveSpeed * Time.deltaTime;

        playerBody.position += movement;
    }

    void HandleRotation()
    {
        float turn = Input.GetAxis("Horizontal"); // A / D

        float rotation =
            turn * rotationSpeed * Time.deltaTime;

        playerBody.Rotate(0f, rotation, 0f);
    }

    void HandleCursorToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
