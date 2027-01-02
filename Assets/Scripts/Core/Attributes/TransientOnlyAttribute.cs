using System;

[AttributeUsage(AttributeTargets.Interface, Inherited = true)]
public sealed class TransientOnlyAttribute : Attribute { }