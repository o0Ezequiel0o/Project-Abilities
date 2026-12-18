using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

[RequireComponent(typeof(Camera))]
public class PlayerCameraController : MonoBehaviour, IPlayerCamera
{
    [Header("Panning")]
    [SerializeField] private Vector2 threshold;

    [Header("Zooming")]
    [SerializeField] private float minZoom = 0.5f;
    [SerializeField] private float maxZoom = 2f;

    public GameObject Source { get; private set; }

    public Camera Camera => camera;

    private Vector3 mouseWorldPosition = Vector3.zero;

    private Transform target = null;

    private bool HasTarget => target != null && target.gameObject.activeInHierarchy;

    public float Zoom
    {
        get
        {
            return zoom;
        }
        set
        {
            zoom = Mathf.Clamp(value, minZoom, maxZoom);
            camera.orthographicSize = defaultSize * zoom;
        }
    }

    private float zoom = 1f;
    private float defaultSize;

    private Camera camera;
    private GameTimeHandler gameTimeHandler;

    [Inject]
    public void Construct(GameTimeHandler gameTimeHandler)
    {
        this.gameTimeHandler = gameTimeHandler;
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
        Source = target.gameObject;
    }

    private void Awake()
    {
        camera = GetComponent<Camera>();
        defaultSize = camera.orthographicSize;
    }

    private void Update()
    {
        if (HasTarget && camera != null && !gameTimeHandler.IsPaused)
        {
            UpdateMouseWorldPosition();
            Follow();
        }
    }

    private void UpdateMouseWorldPosition()
    {
        mouseWorldPosition = camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPosition.z = 0;
    }

    private void Follow()
    {
        Vector3 targetPos = (target.position + mouseWorldPosition) / 2;

        targetPos.x = Mathf.Clamp(targetPos.x, -threshold.x + target.position.x, threshold.x + target.position.x);
        targetPos.y = Mathf.Clamp(targetPos.y, -threshold.y + target.position.y, threshold.y + target.position.y);
        targetPos.z = camera.transform.position.z;

        transform.position = targetPos;
    }
}