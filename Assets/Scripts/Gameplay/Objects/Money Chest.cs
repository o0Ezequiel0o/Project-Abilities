using PrimeTween;
using UnityEngine;
using UnityEngine.Localization;
using VContainer;
using Zeke.Entities;
using Zeke.InteractionSystem;

public class MoneyChest : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
{
    [Header("Settings")]
    [SerializeField] private int baseReward;

    [field: Header("Visual - Tooltip UI")]
    [field: SerializeField] public Sprite InteractOverlay { get; private set; }
    [SerializeField] private LocalizedString objectName;
    [field: SerializeField] public Sprite Icon { get; private set; }

    [Header("Despawn")]
    [SerializeField] private float fadeAwaySeconds;

    public string Name => objectName.GetLocalizedString();

    public string Cost => "No Cost";

    private int reward = 0;
    private bool used = false;

    private RunDifficultyHandler runDifficultyHandler;

    [Inject]
    public void Construct(RunDifficultyHandler runDifficultyHandler)
    {
        this.runDifficultyHandler = runDifficultyHandler;
    }

    public bool CanInteract(GameObject source)
    {
        return source.TryGetComponent(out MoneyHandler wallet) && !used;
    }

    public bool CanSelect(GameObject source)
    {
        return !used;
    }

    public bool Interact(GameObject source)
    {
        if (used) return false;

        if (CanInteract(source) && source.TryGetComponent(out MoneyHandler wallet))
        {
            GiveRewards(source, wallet);
            used = true;
            Disappear();

            return true;
        }

        return false;
    }

    private void Awake()
    {
        int newValue = Mathf.FloorToInt(baseReward * runDifficultyHandler.PriceMultiplier);

        if (baseReward >= 1 && newValue <= 0)
        {
            newValue = 0;
        }

        reward = newValue;
    }

    private void GiveRewards(GameObject source, MoneyHandler wallet)
    {
        wallet.GiveMoney(reward);
    }

    private void Disappear()
    {
        SpriteRenderer[] spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        Sequence sequence = Sequence.Create();

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            sequence.Insert(0f, Tween.Alpha(spriteRenderers[i], endValue: 0f, duration: 1f));
        }

        DisableColliders();
    }

    protected void DisableColliders()
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }
    }

    protected void DestroyObject()
    {
        Destroy(gameObject);
    }
}