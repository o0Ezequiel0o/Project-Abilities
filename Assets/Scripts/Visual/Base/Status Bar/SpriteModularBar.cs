using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;

public class SpriteModularBar : MonoBehaviour
{
    [SerializeField] protected Transform root;
    [SerializeField] protected Transform barsRoot;
    [SerializeField] protected Transform contentTransform;

    [Space]

    [Tooltip("X: Left, Y: Right, Z: Top, W: Bottom")]
    [SerializeField] protected Vector4 padding = new Vector4(0.05f, 0.05f, 0.05f, 0.05f);

    public Transform Root => barsRoot;

    public float CombinedValue => combinedValue;
    public float CombinedMaxValue => combinedMaxValue;

    private float combinedValue = 0f;
    private float combinedMaxValue = 0f;

    private readonly List<BarIDPair> bars = new List<BarIDPair>();

    private Vector2 originalDelta = Vector2.zero;

    public virtual void Clear()
    {
        combinedValue = 0f;
        combinedMaxValue = 0f;

        for (int i = 0; i < bars.Count; i++)
        {
            if (bars[i].bar.transform != null)
            {
                Destroy(bars[i].bar.transform.gameObject);
            }
        }

        bars.Clear();
    }

    public virtual void ResetAllBars()
    {
        combinedValue = 0f;
        combinedMaxValue = 0f;

        for (int i = 0; i < bars.Count; i++)
        {
            Bar bar = bars[i].bar;
            bar.values = new StatusBarValue(0f, 0f);
            bar.transform.gameObject.SetActive(false);
        }
    }

    public virtual void ChangeSize(Vector2 size)
    {
        root.localScale *= size;
        UpdateContentTransformBounds();
    }

    public virtual void ResetValues()
    {
        root.localScale = originalDelta;
        UpdateContentTransformBounds();
    }

    protected virtual void Awake()
    {
        originalDelta = root.localScale;
        UpdateContentTransformBounds();
    }

    protected virtual void OnValidate()
    {
        UpdateContentTransformBounds();
    }

    private void UpdateContentTransformBounds()
    {
        if (contentTransform == null || root == null) return;

        float parentScaleX = root.localScale.x;
        float parentScaleY = root.localScale.y;

        if (Mathf.Approximately(parentScaleX, 0f)) parentScaleX = 1f;
        if (Mathf.Approximately(parentScaleY, 0f)) parentScaleY = 1f;

        float effLeft = padding.x / parentScaleX;
        float effRight = padding.y / parentScaleX;
        float effTop = padding.z / parentScaleY;
        float effBottom = padding.w / parentScaleY;

        float contentWidth = Mathf.Clamp(1.0f - (effLeft + effRight), 0f, 1.0f);
        float contentHeight = Mathf.Clamp(1.0f - (effTop + effBottom), 0f, 1.0f);

        float contentCenterX = (effLeft - effRight) * 0.5f;
        float contentCenterY = (effBottom - effTop) * 0.5f;

        contentTransform.localScale = new Vector2(contentWidth, contentHeight);
        contentTransform.localPosition = new Vector2(contentCenterX, contentCenterY);
    }

    protected class Bar
    {
        public StatusBarValue values;
        public Transform transform;
        public SpriteRenderer spriteRenderer;

        public Bar(StatusBarValue values, Transform transform, SpriteRenderer spriteRenderer)
        {
            this.values = values;
            this.transform = transform;
            this.spriteRenderer = spriteRenderer;
        }
    }

    protected readonly struct BarIDPair
    {
        public readonly HealthType id;
        public readonly Bar bar;

        public BarIDPair(HealthType id, Bar bar)
        {
            this.id = id;
            this.bar = bar;
        }
    }

    protected readonly struct StatusBarValue
    {
        public readonly float value;
        public readonly float maxValue;

        public readonly float Percentage
        {
            get
            {
                float percentage = value / maxValue;
                return IsInfiniteOrUndefined(percentage) ? 0f : percentage;
            }
        }

        public StatusBarValue(float value, float maxValue)
        {
            this.value = value;
            this.maxValue = maxValue;
        }

        private bool IsInfiniteOrUndefined(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value);
        }
    }

    public SpriteModularBar AddBar(HealthType id, Color color, Sprite sprite)
    {
        return AddBar(id, color, 0f, 0f, sprite, true);
    }

    public virtual SpriteModularBar AddBar(HealthType id, Color color, float current, float max, Sprite sprite, bool updateRendering = true)
    {
        if (TryGetBar(id, out Bar existing))
        {
            existing.spriteRenderer.color = color;
            existing.spriteRenderer.sprite = sprite;

            ResetBar(id, current, max, updateRendering);
            return this;
        }

        GameObject go = new GameObject("bar", typeof(SpriteRenderer));
        StatusBarValue values = new StatusBarValue(current, max);

        SpriteRenderer spriteRenderer = go.GetComponent<SpriteRenderer>();
        spriteRenderer.color = color;
        spriteRenderer.sprite = sprite;

        go.transform.SetParent(barsRoot.transform, false);
        go.SetActive(max > 0f);

        Bar bar = new Bar(values, go.transform, spriteRenderer);
        bars.Add(new BarIDPair(id, bar));

        bars.Sort((a, b) => a.id.DamagePriority.CompareTo(b.id.DamagePriority));

        combinedMaxValue += max;
        combinedValue += current;

        if (updateRendering) UpdateBarRendering();

        return this;
    }

    public virtual void SetOrAddBar(HealthType id, Color color, float current, float max, Sprite sprite, bool updateRendering = false)
    {
        if (TryGetBar(id, out Bar existing))
        {
            existing.spriteRenderer.color = color;
            existing.spriteRenderer.sprite = sprite;
            ResetBar(id, current, max, updateRendering);
        }
        else
        {
            AddBar(id, color, current, max, sprite, updateRendering);
        }
    }

    public bool HasBar(HealthType id)
    {
        return TryGetBar(id, out _);
    }

    public virtual void ResetBar(HealthType id, float current, float max)
    {
        ResetBar(id, current, max, true);
    }

    public virtual void ResetBar(HealthType id, float current, float max, bool updateRendering)
    {
        SetBar(id, current, max);
        if (updateRendering) UpdateBarRendering();
    }

    public virtual void UpdateBar(HealthType id, float current, float max)
    {
        SetBar(id, current, max);
        UpdateBarRendering();
    }

    public void UpdateBarRendering()
    {
        if (barsRoot == null || barsRoot.gameObject == null) return;

        float xStartPosition = -0.5f;

        for (int i = 0; i < bars.Count; i++)
        {
            Bar bar = bars[i].bar;
            if (!bar.transform.gameObject.activeSelf) continue;

            float width = combinedMaxValue > 0f
                ? bar.values.Percentage * (bar.values.maxValue / combinedMaxValue)
                : 0f;

            bar.transform.localScale = new Vector2(width, 1f);
            bar.transform.localPosition = new Vector2(xStartPosition + width * 0.5f, 0f);

            xStartPosition += width;
        }
    }

    protected void SetBar(HealthType id, float current, float max)
    {
        if (TryGetBar(id, out Bar bar))
        {
            StatusBarValue oldValues = bar.values;
            bar.values = new StatusBarValue(current, max);

            combinedValue = Mathf.Max(0f, combinedValue + (current - oldValues.value));
            combinedMaxValue = Mathf.Max(0f, combinedMaxValue + (max - oldValues.maxValue));

            bar.transform.gameObject.SetActive(max > 0f);
        }
    }

    protected bool TryGetBar(HealthType id, out Bar bar)
    {
        for (int i = 0; i < bars.Count; i++)
        {
            if (bars[i].id == id)
            {
                bar = bars[i].bar;
                return true;
            }
        }

        bar = null;
        return false;
    }
}