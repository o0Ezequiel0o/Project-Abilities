using UnityEngine;

public class RunScreenCanvasView : MonoBehaviour, IRunScreenCanvas
{
    [field: SerializeField] public Canvas Canvas { get; private set; }
    [field: SerializeField] public RectTransform Root { get; private set; }
}