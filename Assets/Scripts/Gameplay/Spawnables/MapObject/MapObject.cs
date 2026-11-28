using UnityEngine;

[CreateAssetMenu(fileName = "Map Object", menuName = "ScriptableObjects/MapObject", order = 1)]
public class MapObject : Spawnable
{
    [field: Header("Area")]
    [field: SerializeField] public Vector2 Area { get; private set; }
}