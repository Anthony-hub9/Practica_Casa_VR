using UnityEngine;

public class BathroomMirror : MonoBehaviour
{
    [Header("Configuracion del Espejo")]
    [SerializeField] private int textureSize = 512;
    [SerializeField] private float maxActiveDistance = 7f;
    [SerializeField] private float fieldOfView = 62f;

    private Camera mirrorCamera;
    private RenderTexture renderTexture;
    private Camera playerCamera;

    private void Start()
    {
        playerCamera = Camera.main;

        renderTexture = new RenderTexture(textureSize, textureSize, 16, RenderTextureFormat.ARGB32)
        {
            name = "EspejoBano_RT",
            antiAliasing = 2
        };
        renderTexture.Create();

        var camObj = new GameObject("MirrorReflectionCamera");
        camObj.transform.SetParent(transform, false);
        mirrorCamera = camObj.AddComponent<Camera>();
        mirrorCamera.targetTexture = renderTexture;
        mirrorCamera.fieldOfView = fieldOfView;
        mirrorCamera.nearClipPlane = 0.1f;
        mirrorCamera.farClipPlane = 20f;
        mirrorCamera.allowHDR = false;
        mirrorCamera.enabled = false; // Renderizamos manualmente en LateUpdate

        var rend = GetComponent<Renderer>();
        if (rend != null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(shader);
            mat.SetTexture("_BaseMap", renderTexture);
            mat.SetColor("_BaseColor", new Color(0.93f, 0.96f, 0.98f, 1f));
            // Invertir horizontalmente para efecto espejo real
            mat.SetTextureScale("_BaseMap", new Vector2(-1f, 1f));
            mat.SetTextureOffset("_BaseMap", new Vector2(1f, 0f));
            rend.material = mat;
        }
    }

    private void LateUpdate()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            if (playerCamera == null) return;
        }
        if (mirrorCamera == null || renderTexture == null) return;

        // En un Quad de Unity, la cara visible apunta hacia -transform.forward
        Vector3 mirrorCenter = transform.position;
        Vector3 mirrorNormal = -transform.forward;

        Vector3 toPlayer = playerCamera.transform.position - mirrorCenter;
        float distToPlane = Vector3.Dot(toPlayer, mirrorNormal);

        // Solo renderizar cuando el jugador esta frente al espejo y cerca
        if (distToPlane <= 0.05f || toPlayer.magnitude > maxActiveDistance)
            return;

        // Posicion reflejada detras del espejo
        Vector3 reflectedPos = playerCamera.transform.position - 2f * distToPlane * mirrorNormal;
        Vector3 lookDir = (mirrorCenter - reflectedPos).normalized;

        mirrorCamera.transform.position = reflectedPos;
        mirrorCamera.transform.rotation = Quaternion.LookRotation(lookDir, Vector3.up);

        // Near clip justo en el plano del espejo para recortar el muro trasero
        mirrorCamera.nearClipPlane = Mathf.Max(0.05f, distToPlane + 0.03f);

        mirrorCamera.Render();
    }

    private void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);
        }
    }
}
