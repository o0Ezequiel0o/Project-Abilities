using UnityEngine;
using VContainer;
using Zeke.Items;
using Zeke.SoundSystem;

public class ItemGeneratorCuePlayer : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private ItemGenerator itemGenerator;
    [SerializeField] private ItemGeneratorCuePlayerSettings cueSettings;

    private ICuePlayer cuePlayer;

    private int activeReveals = 0;
    private ItemRarity highestRarity;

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
            cuePlayer.Play(new CueStartEvent(cueSettings.BuildupCue, gameObject));
        }

        if (rarity > highestRarity)
        {
            highestRarity = rarity;
        }

        activeReveals += 1;
    }

    private void OnRevealEnd(ItemRarity rarity)
    {
        activeReveals = Mathf.Max(0, activeReveals - 1);

        if (activeReveals == 0)
        {
            OnStopReveal();
        }
    }

    private void OnStopReveal()
    {
        cuePlayer.Stop(new CueStopEvent(cueSettings.BuildupCue, gameObject));
        cuePlayer.PlayOneShot(new CueTriggerEvent(cueSettings.RewardCue[highestRarity], transform.position));
    }
}