using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.VFX;

[VFXType(VFXTypeAttribute.Usage.GraphicsBuffer)]
[StructLayout(LayoutKind.Sequential)]
public struct EnergyImpactData
{
    public Vector3 Position;
    public Vector4 Color;
    public float Scale;
}