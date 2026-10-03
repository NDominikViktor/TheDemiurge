using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float gravity = -20f;

    [Header("Mouse")]
    public float mouseSensitivity = 0.1f;
    public Transform cameraTransform;

    private CharacterController controller;
    private float pitch;            // fel-le nézés szöge
    private float verticalVelocity; // esés sebessége
    private Vector3 startPosition;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        LockCursor(true);
    }

    void Update()
    {
        // Esc: egér felszabadítása, kattintás: visszazárás
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            LockCursor(false);
        if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            LockCursor(true);

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        Look();
        Move();
        RespawnIfFallen();
    }

    // Ha leesel a pályáról, visszakerülsz a kezdõpontra
    void RespawnIfFallen()
    {
        if (transform.position.y < -20f)
        {
            controller.enabled = false;
            transform.position = startPosition;
            controller.enabled = true;
            verticalVelocity = 0f;
        }
    }

    void Look()
    {
        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        // Jobbra-balra: a játékos teste forog
        transform.Rotate(0f, delta.x, 0f);

        // Fel-le: csak a kamera dõl
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
        cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Move()
    {
        Keyboard k = Keyboard.current;

        float x = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        float z = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);

        Vector3 move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f) * moveSpeed;

        // Gravitáció
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}