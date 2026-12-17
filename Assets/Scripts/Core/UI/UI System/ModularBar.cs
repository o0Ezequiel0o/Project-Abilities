using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zeke.DamageSystem;

public class ModularBar : MonoBehaviour
{
    [SerializeField] protected RectTransform root;
    [SerializeField] protected RectTransform barsRoot;

    public RectTransform Root => barsRoot;

    public float CombinedValue => combinedValue;
    public float CombinedMaxValue => combinedMaxValue;

    private float combinedValue = 0f;
    private float combinedMaxValue = 0f;

    private readonly List<BarIDPair> bars = new List<BarIDPair>();

    private Vector2 originalDelta = Vector2.zero;

    private bool isDirty = false;

    public void ResetValues()
    {
        root.sizeDelta = originalDelta;
        isDirty = true;
    }

    protected virtual void Awake()
    {
        originalDelta = root.sizeDelta;
    }

    protected virtual void LateUpdate()
    {
        if (isDirty) UpdateBarRendering();
    }

    protected class Bar
    {
        public StatusBarValue values;
        public RectTransform rectTransform;

        public Bar(StatusBarValue values, RectTransform rectTransform)
        {
            this.values = values;
            this.rectTransform = rectTransform;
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

    public ModularBar AddBar(HealthType id, Color color)
    {
        return AddBar(id, color, 0f, 0f, null);
    }

    public ModularBar AddBar(HealthType id, Color color, Sprite sprite)
    {
        return AddBar(id, color, 0f, 0f, sprite);
    }

    public virtual ModularBar AddBar(HealthType id, Color color, float current, float max, Sprite sprite)
    {
        GameObject go = new GameObject("bar", typeof(CanvasRenderer), typeof(Image));
        StatusBarValue values = new StatusBarValue(current, max);

        RectTransform rectTransform = go.GetComponent<RectTransform>();

        Image image = go.GetComponent<Image>();

        image.color = color;
        image.sprite = sprite;

        rectTransform.SetParent(barsRoot.transform, false);

        Bar bar = new Bar(values, rectTransform);
        bars.Add(new BarIDPair(id, bar));

        bars.Sort((a, b) => a.id.DamagePriority.CompareTo(b.id.DamagePriority));

        combinedMaxValue += max;
        combinedValue += current;

        isDirty = true;

        LayoutRebuilder.ForceRebuildLayoutImmediate(barsRoot);
        UpdateBarRendering();

        return this;
    }

    public virtual void UpdateBar(HealthType id, float current, float max)
    {
        if (TryGetBar(id, out Bar bar))
        {
            StatusBarValue oldValues = bar.values;
            bar.values = new StatusBarValue(current, max);

            float currentDifference = current - oldValues.value;
            float maxDifference = max - oldValues.maxValue;

            combinedValue += currentDifference;
            combinedMaxValue += maxDifference;

            isDirty = true;
        }
    }

    protected bool TryGetBar(HealthType id, out Bar bar)
    {
        for (int i = 0; i <  bars.Count; i++)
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

    protected virtual void UpdateBarRendering()
    {
        if (!isDirty || barsRoot == null || barsRoot.gameObject == null) return;

        float xStartPosition = -barsRoot.rect.width * 0.5f;

        for (int i = 0; i < bars.Count; i++)
        {
            if (bars[i].bar.rectTransform == null) continue;

            float width;

            if (combinedMaxValue > 0f)
            {
                width = barsRoot.rect.width * bars[i].bar.values.Percentage * (bars[i].bar.values.maxValue / combinedMaxValue);
            }
            else
            {
                width = 0f;
            }

            bars[i].bar.rectTransform.sizeDelta = new Vector2(width, barsRoot.rect.height);
            bars[i].bar.rectTransform.localPosition = new Vector2(xStartPosition + width * 0.5f, 0f);

            xStartPosition += width;
        }

        isDirty = false;
    }
}