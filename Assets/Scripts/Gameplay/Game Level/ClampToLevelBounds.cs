using UnityEngine;
using VContainer;

[RequireComponent(typeof(Physics))]
public class ClampToLevelBounds : MonoBehaviour
{
    [SerializeField] private Physics physics;

    private GameLevelInstance levelInstance;
    private RunLevelHandler runLevelHandler;

    [Inject]
    public void Construct(RunLevelHandler runLevelHandler)
    {
        this.runLevelHandler = runLevelHandler;
    }

    private void Reset()
    {
        physics = GetComponent<Physics>();
    }

    private void Start()
    {
        runLevelHandler.OnLoadedLevel += OnLevelLoaded;

        if (levelInstance == null)
        {
            levelInstance = runLevelHandler.CurrentLevelInstance;
        }
    }

    private void OnDestroy()
    {
        if (runLevelHandler != null)
        {
            runLevelHandler.OnLoadedLevel -= OnLevelLoaded;
        }
    }

    private void FixedUpdate()
    {
        if (levelInstance == null || levelInstance.BoundsCollider == null) return;

        Vector2 position = physics.Position;
        Bounds bounds = levelInstance.BoundsCollider.bounds;

        float clampedX = Mathf.Clamp(position.x, bounds.min.x, bounds.max.x);
        float clampedY = Mathf.Clamp(position.y, bounds.min.y, bounds.max.y);

        bool outOfBounds = clampedX != position.x || clampedY != position.y;
        if (outOfBounds) physics.MovePosition(new Vector2(clampedX, clampedY));

        if (position.x <= bounds.min.x) physics.BlockDirection(Vector2.right);
        else if (position.x >= bounds.max.x) physics.BlockDirection(Vector2.left);

        if (position.y <= bounds.min.y) physics.BlockDirection(Vector2.up);
        else if (position.y >= bounds.max.y) physics.BlockDirection(Vector2.down);
    }

    private void OnLevelLoaded(RunLevelHandler.LevelLoadedEvent @event)
    {
        levelInstance = @event.levelInstance;
    }
}