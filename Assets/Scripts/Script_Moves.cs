using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Script_Moves : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveValues; // Asigna movimientos/Moves
    [SerializeField] private InputActionReference lookValues; // Asigna movimientos/Look

    [Header("Movimiento")]
    [SerializeField] private float speed = 1f;
    [SerializeField] private float sprintSpeed = 2.2f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Cámara (Mouse)")]
    [SerializeField] private Transform cameraTransform; // Arrastra aquí tu Main Camera
    [SerializeField] private float mouseSensitivity = 0.15f;

    private CharacterController characterController;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float verticalRotation = 0f;
    private float verticalVelocity = 0f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        // Si olvidaste arrastrar la cámara en el Inspector, busca la cámara principal automáticamente
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // Esconde y bloquea el cursor en el centro de la pantalla (presiona ESC en Unity para liberarlo)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (moveValues != null)
        {
            moveValues.action.Enable();
            moveValues.action.performed += OnMove;
            moveValues.action.canceled += OnMove;
        }

        if (lookValues != null)
        {
            lookValues.action.Enable();
            lookValues.action.performed += OnLook;
            lookValues.action.canceled += OnLook;
        }
    }

    private void OnDisable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed -= OnMove;
            moveValues.action.canceled -= OnMove;
            moveValues.action.Disable();
        }

        if (lookValues != null)
        {
            lookValues.action.performed -= OnLook;
            lookValues.action.canceled -= OnLook;
            lookValues.action.Disable();
        }
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        RotarCamara();
        MoverCapsula();
    }

    private void RotarCamara()
    {
        if (lookInput == Vector2.zero) return;

        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // 1. Rotar la CÁPSULA de izquierda a derecha (eje Y)
        transform.Rotate(Vector3.up * mouseX);

        // 2. Rotar la CÁMARA de arriba a abajo (eje X) con límite para no dar la vuelta completa
        if (cameraTransform != null)
        {
            verticalRotation -= mouseY;
            verticalRotation = Mathf.Clamp(verticalRotation, -85f, 85f);
            cameraTransform.localEulerAngles = new Vector3(verticalRotation, 0f, 0f);
        }
    }

    private void MoverCapsula()
    {
        bool isSprinting = Keyboard.current != null &&
            (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
        float currentSpeed = isSprinting ? sprintSpeed : speed;

        // Mueve la cápsula hacia donde está mirando (adelante/atrás y lados)
        Vector3 horizontal = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
        if (horizontal.sqrMagnitude > 1f) horizontal.Normalize();

        // Aplicar gravedad básica para que no quede flotando
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = horizontal * currentSpeed;
        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);
    }
}