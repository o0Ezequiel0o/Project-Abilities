using UnityEngine;
using System;

[Serializable]
public struct Limits
{
    [SerializeField] private float min = float.NegativeInfinity;
    [SerializeField] private float max = float.PositiveInfinity;

    public readonly float Min => min;
    public readonly float Max => max;

    public static Limits Zero => new Limits(0f, 0f);

    public Limits() { }

    public Limits(float min, float max)
    {
        this.min = min;
        this.max = max;
    }

    public static float Clamp(float value, Limits limits)
    {
        return Mathf.Clamp(value, limits.Min, limits.Max);
    }

    public readonly float Clamp(float value)
    {
        return Mathf.Clamp(value, Min, Max);
    }
}