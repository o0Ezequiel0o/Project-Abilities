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
    [SerializeField] private AudioCue rewardCue;

    private ICuePlayer cuePlayer;

    private int activeBuildups;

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
        itemGenerator.SlotAnimator.OnRevealStart += PlayRevealSound;
        itemGenerator.SlotAnimator.OnRevealEnd += StopRevealSound;
        itemGenerator.SlotAnimator.OnRevealEnd += PlayRewardSound;
    }

    private void OnDestroy()
    {
        if (cuePlayer == null) return;

        itemGenerator.SlotAnimator.OnRevealStart -= PlayRevealSound;
        itemGenerator.SlotAnimator.OnRevealEnd -= StopRevealSound;
        itemGenerator.SlotAnimator.OnRevealEnd -= PlayRewardSound;
    }

    private void PlayRevealSound(ItemRarity rarity)
    {
        if (activeBuildups == 0)
        {
            cuePlayer.Play(new CueStartEvent(buildupCue, gameObject));
        }

        activeBuildups += 1;
    }

    private void StopRevealSound(ItemRarity rarity)
    {
        activeBuildups = Mathf.Max(0, activeBuildups - 1);

        if (activeBuildups == 0)
        {
            cuePlayer.Stop(new CueStopEvent(buildupCue, gameObject));
        }
    }

    private void PlayRewardSound(ItemRarity rarity)
    {
        cuePlayer.PlayOneShot(new CueTriggerEvent(rewardCue, transform.position));
    }
}