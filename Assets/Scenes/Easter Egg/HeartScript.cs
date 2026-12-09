using PrimeTween;
using UnityEngine;
using VContainer;
using static PrimeTween.Sequence;

[RequireComponent(typeof(RectTransform))]
public class HeartScript : MonoBehaviour
{
    [Header("Movement & Spread Settings")]
    [SerializeField] private Vector2 speedRange = new Vector2(220f, 480f);
    [SerializeField] private float edgePadding = 40f;
    [SerializeField] private bool randomizeStartPosition = true;
    [SerializeField] private float bounceAngleJitter = 15f; // Adds slight unpredictability to wall bounces

    [Header("PrimeTween Juice (Idle Bounce)")]
    [SerializeField] private Vector3 squashScale = new Vector3(1.2f, 0.85f, 1f);
    [SerializeField] private Vector2 pulseDurationRange = new Vector2(0.35f, 0.65f);
    [SerializeField] private float wobbleAngle = 15f;

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Vector2 velocity;
    private float currentSpeed;
    private Sequence idleSequence;

    private HeartMessageManager heartMessageManager;

    [Inject]
    public void Construct(HeartMessageManager heartMessageManager)
    {
        this.heartMessageManager = heartMessageManager;
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform.parent != null)
        {
            parentRect = rectTransform.parent.GetComponent<RectTransform>();
        }
    }

    private void Start()
    {
        heartMessageManager.RegisterHeart(gameObject);

        // 1. Spread out immediately across the container if enabled
        if (randomizeStartPosition && parentRect != null)
        {
            Rect bounds = parentRect.rect;
            float randomX = Random.Range(bounds.xMin + edgePadding, bounds.xMax - edgePadding);
            float randomY = Random.Range(bounds.yMin + edgePadding, bounds.yMax - edgePadding);
            rectTransform.localPosition = new Vector3(randomX, randomY, 0f);
        }

        // 2. Give each heart its own speed and diagonal direction
        currentSpeed = Random.Range(speedRange.x, speedRange.y);

        // Pick an angle and nudge it away from flat 0/90/180/270 lines so it crosses the screen well
        float randomAngle = Random.Range(0f, 360f);
        if (Mathf.Abs(Mathf.Sin(randomAngle * Mathf.Deg2Rad)) < 0.25f) randomAngle += 25f;
        if (Mathf.Abs(Mathf.Cos(randomAngle * Mathf.Deg2Rad)) < 0.25f) randomAngle += 25f;

        float rad = randomAngle * Mathf.Deg2Rad;
        velocity = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * currentSpeed;

        // 3. Start a unique, desynchronized bouncy animation
        StartBouncyIdleAnimation();
    }

    private void StartBouncyIdleAnimation()
    {
        // Randomize scale slightly per heart for visual depth
        float baseScale = Random.Range(0.85f, 1.15f);
        rectTransform.localScale = Vector3.one * baseScale;

        // Flip starting tilt direction randomly
        float startDir = Random.value > 0.5f ? 1f : -1f;
        float individualWobble = wobbleAngle * Random.Range(0.8f, 1.3f) * startDir;
        float individualDuration = Random.Range(pulseDurationRange.x, pulseDurationRange.y);

        rectTransform.localRotation = Quaternion.Euler(0, 0, -individualWobble);

        Vector3 targetScale = new Vector3(squashScale.x * baseScale, squashScale.y * baseScale, 1f);

        idleSequence = Sequence.Create(cycles: -1, cycleMode: SequenceCycleMode.Yoyo)
            .Group(Tween.Scale(rectTransform, targetScale, individualDuration, Ease.InOutSine))
            .Group(Tween.LocalRotation(rectTransform, new Vector3(0, 0, individualWobble), individualDuration, Ease.InOutSine));
    }

    private void Update()
    {
        if (parentRect == null) return;

        rectTransform.localPosition += (Vector3)(velocity * Time.deltaTime);
        CheckScreenBounds();
    }

    private void CheckScreenBounds()
    {
        Vector3 pos = rectTransform.localPosition;
        Rect bounds = parentRect.rect;

        float minX = bounds.xMin + edgePadding;
        float maxX = bounds.xMax - edgePadding;
        float minY = bounds.yMin + edgePadding;
        float maxY = bounds.yMax - edgePadding;

        bool hitEdge = false;

        if (pos.x <= minX)
        {
            pos.x = minX;
            velocity.x = Mathf.Abs(velocity.x);
            hitEdge = true;
        }
        else if (pos.x >= maxX)
        {
            pos.x = maxX;
            velocity.x = -Mathf.Abs(velocity.x);
            hitEdge = true;
        }

        if (pos.y <= minY)
        {
            pos.y = minY;
            velocity.y = Mathf.Abs(velocity.y);
            hitEdge = true;
        }
        else if (pos.y >= maxY)
        {
            pos.y = maxY;
            velocity.y = -Mathf.Abs(velocity.y);
            hitEdge = true;
        }

        if (hitEdge)
        {
            // Slightly vary the bounce angle so hearts don't get stuck in identical loops
            float jitter = Random.Range(-bounceAngleJitter, bounceAngleJitter);
            velocity = Quaternion.Euler(0, 0, jitter) * velocity.normalized * currentSpeed;

            rectTransform.localPosition = pos;
            TriggerEdgeImpactPunch();
        }
    }

    private void TriggerEdgeImpactPunch()
    {
        Tween.PunchScale(rectTransform, strength: new Vector3(0.35f, 0.35f, 0f), duration: 0.3f, frequency: 8);
    }

    private void OnDestroy()
    {
        idleSequence.Stop();
    }
}