using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "ScriptableObjects/Character", order = 1)]
public class Character : Spawnable
{
    [field: Header("Character Ratings")]
    [field: SerializeField, Range(0, 100)] public int DurabilityRating { get; private set; }
    [field: SerializeField, Range(0, 100)] public int OffensiveRating { get; private set; }
    [field: SerializeField, Range(0, 100)] public int DefensiveRating { get; private set; }
    [field: SerializeField, Range(0, 100)] public int MobilityRating { get; private set; }
    [field: SerializeField, Range(0, 100)] public int AoeRating { get; private set; }
    [field: SerializeField, Range(0, 100)] public int EffectRating { get; private set; }

    [field: Header("Character Settings")]
    [field: SerializeField] public bool IsBoss { get; private set; } = false;
}