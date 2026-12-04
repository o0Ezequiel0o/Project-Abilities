using UnityEngine;

public class ApplicationSettings : MonoBehaviour
{
    [Header("Application Settings")]
    [SerializeField, Min(1)] private float minCodeFrameRate = 60;

    private void Awake()
    {
        Time.maximumDeltaTime = 1f / minCodeFrameRate;
    }
}