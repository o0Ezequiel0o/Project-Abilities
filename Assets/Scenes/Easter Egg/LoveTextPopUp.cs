using PrimeTween;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class LoveTextPopUp : MonoBehaviour
{
    [Header("Pop-In Settings")]
    [SerializeField] private float popDuration = 0.5f;
    [SerializeField] private float startTiltAngle = -15f;
    [SerializeField] private float floatUpDistance = 40f;

    [Header("Idle Float Settings")]
    [SerializeField] private float idleBobAmount = 7f;
    [SerializeField] private float idleFloatDuration = 1.1f;

    [Header("Random Periodic Shake")]
    [SerializeField] private Vector2 shakeIntervalRange = new Vector2(2.5f, 5.5f); // Random seconds between shakes
    [SerializeField] private Vector3 positionShakeStrength = new Vector3(12f, 8f, 0f);
    [SerializeField] private float rotationShakeAngle = 10f;
    [SerializeField] private float shakeDuration = 0.45f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 targetAnchoredPos;
    private Sequence popInSequence;
    private Tween idleBobTween;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        targetAnchoredPos = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        PlayPopup();
    }

    public void PlayPopup()
    {
        StopAllAnimations();

        // 1. Set initial hidden & tilted state
        canvasGroup.alpha = 0f;
        rectTransform.localScale = Vector3.zero;
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, startTiltAngle);
        rectTransform.anchoredPosition = targetAnchoredPos - new Vector2(0f, floatUpDistance);

        // 2. Pop-in animation
        popInSequence = Sequence.Create()
            .Group(Tween.Alpha(canvasGroup, 1f, popDuration * 0.5f, Ease.OutQuad))
            .Group(Tween.Scale(rectTransform, Vector3.one, popDuration, Ease.OutBack))
            .Group(Tween.LocalRotation(rectTransform, Vector3.zero, popDuration, Ease.OutBack))
            .Group(Tween.UIAnchoredPosition(rectTransform, targetAnchoredPos, popDuration, Ease.OutCubic))
            .OnComplete(this, target => target.StartPermanentIdleAndShake());
    }

    private void StartPermanentIdleAndShake()
    {
        // Continuous gentle vertical floating
        idleBobTween = Tween.UIAnchoredPositionY(
            rectTransform,
            endValue: targetAnchoredPos.y + idleBobAmount,
            duration: idleFloatDuration,
            ease: Ease.InOutSine,
            cycles: -1,
            cycleMode: CycleMode.Yoyo
        );

        // Start the random shake timer loop
        shakeRoutine = StartCoroutine(RandomShakeLoop());
    }

    private IEnumerator RandomShakeLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(shakeIntervalRange.x, shakeIntervalRange.y);
            yield return new WaitForSeconds(waitTime);

            TriggerPlayfulShake();
        }
    }

    private void TriggerPlayfulShake()
    {
        // Combines a position shake, rotation wiggle, and a small scale punch
        Tween.ShakeLocalPosition(rectTransform, strength: positionShakeStrength, duration: shakeDuration, frequency: 14);
        Tween.ShakeLocalRotation(rectTransform, strength: new Vector3(0f, 0f, rotationShakeAngle), duration: shakeDuration, frequency: 14);
        Tween.PunchScale(rectTransform, strength: new Vector3(0.15f, 0.15f, 0f), duration: shakeDuration, frequency: 10);
    }

    private void StopAllAnimations()
    {
        popInSequence.Stop();
        idleBobTween.Stop();

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }
    }

    private void OnDisable()
    {
        StopAllAnimations();
    }
}