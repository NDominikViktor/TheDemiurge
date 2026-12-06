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
    private bool wasGrounded;
    private float stepTimer;

    [Header("Special")]
    public bool respawnEnabled = true; // ha igaz, leesés után visszarakja a játékost
    public bool introFlash = false;    // jelenet elején villanás (pl. zuhanós érkezés)

    void Start()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        LockCursor(true);

        if (introFlash && SwapEffect.Instance != null)
            SwapEffect.Instance.Flash(1f);
    }

    void Update()
    {
        // Kattintásra visszazáródik az egér (a szünetet a PauseMenu kezeli)
        if (Time.timeScale != 0f && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            LockCursor(true);

        if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked)
            return;

        Look();
        Move();
        RespawnIfFallen();
    }

    // Ha leesel a pályáról, visszakerülsz a kezdõpontra
    void RespawnIfFallen()
    {
        if (respawnEnabled && transform.position.y < -20f)
        {
            controller.enabled = false;
            transform.position = startPosition;
            controller.enabled = true;
            verticalVelocity = 0f;
        }
    }

    void Look()
    {
        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity * GameSettings.SensitivityScale;

        // Jobbra-balra: a játékos teste forog
        transform.Rotate(0f, delta.x, 0f);

        // Fel-le: csak a kamera dõl
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
        cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Move()
    {
        // Kemény földetérés: nagy sebességgel értünk talajt
        bool groundedNow = controller.isGrounded;
        if (groundedNow && !wasGrounded && verticalVelocity < -12f)
            OnHardLanding();
        wasGrounded = groundedNow;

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

        // Lépéshang
        if (controller.isGrounded && (x != 0f || z != 0f))
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                stepTimer = 0.45f;
                if (GameAudio.Instance != null)
                    GameAudio.Instance.PlayStep();
            }
        }
        else
        {
            stepTimer = 0.1f;
        }
    }

    void OnHardLanding()
    {
        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(0.45f);
        if (SwapEffect.Instance != null)
            SwapEffect.Instance.Flash(0.6f);
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDrop();
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}