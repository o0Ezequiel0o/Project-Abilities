using System.Collections.Generic;
using UnityEngine;
using Zeke.Items;
using Zeke.SoundSystem;

[CreateAssetMenu(fileName = "Item Generator Cue Player Settings", menuName = "Objects/Item Generator/New Cue Player Settings", order = 1)]
public class ItemGeneratorCuePlayerSettings : ScriptableObject
{
    [Header("Sounds")]
    [SerializeField] private AudioCue buildupCue;
    [SerializeField] private Dictionary<ItemRarity, AudioCue> rewardCue;

    public AudioCue BuildupCue => buildupCue;
    public IReadOnlyDictionary<ItemRarity, AudioCue> RewardCue => rewardCue;
}