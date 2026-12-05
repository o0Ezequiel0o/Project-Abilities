using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class PlayerCameraTarget : MonoBehaviour
{
    [SerializeField] private InputActionReference zoomInput;
    [SerializeField] private float zoomAmount = 0.1f;

    private IPlayerCamera playerCamera;

    [Inject]
    public void Construct(IPlayerCamera playerCamera)
    {
        this.playerCamera = playerCamera;
    }

    private void Start()
    {
        playerCamera.SetTarget(transform);
    }

    private void OnEnable()
    {
        if (zoomInput == null) return;
        zoomInput.action.performed += OnZoomInput;
    }

    private void OnDisable()
    {
        if (zoomInput == null) return;
        zoomInput.action.performed -= OnZoomInput;
    }

    private void OnZoomInput(InputAction.CallbackContext ctx)
    {
        if (playerCamera == null) return;

        Vector2 value = ctx.ReadValue<Vector2>();
        playerCamera.Zoom += -value.y * zoomAmount;
    }
}