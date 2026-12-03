using UnityEngine;

public class RunWorldCanvasView : MonoBehaviour, IRunWorldCanvas
{
    [field: SerializeField] public Canvas Canvas { get; private set; }
    [field: SerializeField] public RectTransform Root { get; private set; }
}