using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using PrimeTween;

[RequireComponent(typeof(Button))]
public class BouncyButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Hover & Click Scales")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressScale = 0.90f;
    [SerializeField] private float tweenDuration = 0.15f;

    [Header("Click Punch Juice")]
    [SerializeField] private Vector3 clickPunchStrength = new Vector3(0.2f, -0.2f, 0f);
    [SerializeField] private float clickPunchDuration = 0.35f;

    [Header("Optional Idle Attention Pulse")]
    [SerializeField] private bool enableIdlePulse = true;
    [SerializeField] private float idlePulseScale = 1.04f;
    [SerializeField] private float idlePulseDuration = 0.8f;

    private Button button;
    private Vector3 defaultScale;
    private Tween scaleTween;
    private Tween idleTween;
    private bool isHovered;

    private void Awake()
    {
        button = GetComponent<Button>();
        defaultScale = transform.localScale;
    }

    private void OnEnable()
    {
        StartIdlePulse();
    }

    private void OnDisable()
    {
        StopAllTweens();
        transform.localScale = defaultScale;
    }

    private void StartIdlePulse()
    {
        if (!enableIdlePulse || isHovered) return;

        idleTween.Stop();
        idleTween = Tween.Scale(
            transform,
            endValue: defaultScale * idlePulseScale,
            duration: idlePulseDuration,
            ease: Ease.InOutSine,
            cycles: -1,
            cycleMode: CycleMode.Yoyo
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;

        isHovered = true;
        idleTween.Stop();
        scaleTween.Stop();

        scaleTween = Tween.Scale(transform, defaultScale * hoverScale, tweenDuration, Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        scaleTween.Stop();

        scaleTween = Tween.Scale(transform, defaultScale, tweenDuration, Ease.OutQuad)
            .OnComplete(this, target => target.StartIdlePulse());
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;

        idleTween.Stop();
        scaleTween.Stop();

        // Squash down quickly on press
        scaleTween = Tween.Scale(transform, defaultScale * pressScale, tweenDuration * 0.7f, Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!button.interactable) return;

        scaleTween.Stop();

        // Snap back to hover or default scale, then add a rubbery jelly punch
        Vector3 targetScale = isHovered ? defaultScale * hoverScale : defaultScale;
        scaleTween = Tween.Scale(transform, targetScale, tweenDuration, Ease.OutBack)
            .OnComplete(this, target =>
            {
                Tween.PunchScale(target.transform, target.clickPunchStrength, target.clickPunchDuration, frequency: 10);
                if (!target.isHovered) target.StartIdlePulse();
            });
    }

    private void StopAllTweens()
    {
        scaleTween.Stop();
        idleTween.Stop();
    }
}