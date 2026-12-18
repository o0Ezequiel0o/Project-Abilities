using UnityEngine;

public class Run : MonoBehaviour
{
    public float RunTimer { get; private set; }

    private void Awake()
    {
        ResetValuesToDefault();
    }

    private void Update()
    {
        RunTimer += Time.deltaTime;
    }

    private void ResetValuesToDefault()
    {
        RunTimer = 0f;
    }
}