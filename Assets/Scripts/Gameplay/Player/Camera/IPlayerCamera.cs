using UnityEngine;

public interface IPlayerCamera
{
    public Camera Camera { get; }
    public float Zoom { get; set; }
    public GameObject Source { get; }

    public void SetTarget(Transform target);
}