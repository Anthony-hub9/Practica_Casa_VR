using UnityEngine;
using UnityEngine.InputSystem;

public class SwitchInteractor : MonoBehaviour
{
    [Header("Interaccion")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3.2f;

    private LightSwitch hoveredSwitch;
    private GUIStyle promptStyle;
    private GUIStyle dotStyle;

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        if (playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        hoveredSwitch = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            hoveredSwitch = hit.collider.GetComponentInParent<LightSwitch>();
        }

        if (hoveredSwitch == null) return;

        bool pressedE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        bool pressedClick = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        if (pressedE || pressedClick)
        {
            hoveredSwitch.Toggle();
        }
    }

    private void OnGUI()
    {
        if (dotStyle == null)
        {
            dotStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
        }

        // Punto central (mira)
        dotStyle.normal.textColor = hoveredSwitch != null ? new Color(1f, 0.9f, 0.25f) : new Color(1f, 1f, 1f, 0.65f);
        GUI.Label(new Rect(Screen.width * 0.5f - 10f, Screen.height * 0.5f - 12f, 20f, 24f), "•", dotStyle);

        if (hoveredSwitch == null) return;

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };
            promptStyle.normal.textColor = Color.white;
        }

        string action = hoveredSwitch.IsOn ? "Apagar" : "Encender";
        string text = $"[E] o Clic  —  {action} luz de {hoveredSwitch.roomName}";
        float w = 380f;
        float h = 38f;
        GUI.Box(new Rect((Screen.width - w) * 0.5f, Screen.height * 0.5f + 26f, w, h), text, promptStyle);
    }
}
