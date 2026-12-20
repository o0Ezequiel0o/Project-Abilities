using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverElement : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform target;

    [Space]

    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float hoverLiftY = 8f;
    [SerializeField] private float duration = 0.12f;

    private bool pointerInside;
    private bool interactable;
    private bool isHovered;

    private Vector2 baseAnchoredPos;

    private Tween scaleTween;
    private Tween moveTween;

    private void Awake()
    {
        if (target != null)
        {
            baseAnchoredPos = target.anchoredPosition;
        }
    }

    public void SetInteractable(bool enabled)
    {
        interactable = enabled;

        if (enabled && pointerInside && !isHovered && target != null)
        {
            isHovered = true;
            AnimateState(hovered: true);
        }
        else if (!enabled && isHovered)
        {
            isHovered = false;
            AnimateState(hovered: false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerInside = true;

        if (!interactable || target == null) return;

        isHovered = true;
        AnimateState(hovered: true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;

        if (!isHovered || target == null) return;

        isHovered = false;
        AnimateState(hovered: false);
    }

    private void AnimateState(bool hovered)
    {
        scaleTween.Stop();
        moveTween.Stop();

        Vector3 endScale = hovered ? Vector3.one * hoverScale : Vector3.one;
        Vector2 endPos = hovered ? baseAnchoredPos + new Vector2(0f, hoverLiftY) : baseAnchoredPos;
        Ease ease = hovered ? Ease.OutQuad : Ease.OutSine;

        if ((target.localScale - endScale).sqrMagnitude > 0.000001f)
        {
            scaleTween = Tween.Scale(target, endScale, duration, ease, useUnscaledTime: true);
        }

        if ((target.anchoredPosition - endPos).sqrMagnitude > 0.0001f)
        {
            moveTween = Tween.UIAnchoredPosition(target, endPos, duration, ease, useUnscaledTime: true);
        }
    }

    private void OnDisable()
    {
        pointerInside = false;
        isHovered = false;
        scaleTween.Stop();
        moveTween.Stop();
    }
}