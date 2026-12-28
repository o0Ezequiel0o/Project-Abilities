using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Items;
using Zeke.SoundSystem;

public class ItemGeneratorCuePlayer : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private ItemGenerator itemGenerator;

    [Header("Sounds")]
    [SerializeField] private AudioCue buildupCue;
    [SerializeField] private Dictionary<ItemRarity, AudioCue> rewardCue;

    private ICuePlayer cuePlayer;

    private int activeReveals;

    [Inject]
    public void Construct(ICuePlayer cuePlayer)
    {
        this.cuePlayer = cuePlayer;
    }

    private void Reset()
    {
        itemGenerator = GetComponentInChildren<ItemGenerator>();
    }

    private void Awake()
    {
        itemGenerator.SlotAnimator.OnRevealStart += OnRevealStart;
        itemGenerator.SlotAnimator.OnRevealEnd += OnRevealEnd;
    }

    private void OnDestroy()
    {
        if (cuePlayer == null) return;

        itemGenerator.SlotAnimator.OnRevealStart -= OnRevealStart;
        itemGenerator.SlotAnimator.OnRevealEnd -= OnRevealEnd;
    }

    private void OnRevealStart(ItemRarity rarity)
    {
        if (activeReveals == 0)
        {
            cuePlayer.Play(new CueStartEvent(buildupCue, gameObject));
        }

        activeReveals += 1;
    }

    private void OnRevealEnd(ItemRarity rarity)
    {
        activeReveals = Mathf.Max(0, activeReveals - 1);

        if (activeReveals == 0)
        {
            OnStopReveal(rarity);
        }
    }

    private void OnStopReveal(ItemRarity rarity)
    {
        cuePlayer.Stop(new CueStopEvent(buildupCue, gameObject));
        cuePlayer.PlayOneShot(new CueTriggerEvent(rewardCue[rarity], transform.position));
    }
}