using PrimeTween;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zeke.EventSystem;
using Zeke.Items;
using Zeke.DamageSystem;
using Zeke.InteractionSystem;
using VContainer;
using VContainer.Unity;

public class CombatShrine : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
{
    [SerializeField] protected ItemGeneratorDrops drops;

    [Header("Visual - Object")]
    [field: SerializeField] public Sprite InteractOverlay { get; private set; }

    [field: Header("Visual - Tooltip UI")]
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    [Header("Settings")]
    [SerializeField] private int maxSpawnables = 10;
    [SerializeField] private int combatPoints = 50;
    [SerializeField] private List<Character> blacklist;

    [Header("Spawning")]
    [SerializeField] private float minSpawnRadius;
    [SerializeField] private float maxSpawnRadius;

    [Space]

    [SerializeField] private bool useSpawnableWeight = false;

    public string Cost => "Free";

    private bool used = false;
    private bool ignoreSpawnedDeaths = false;

    private List<Character> enemies;
    private Coroutine spawnCoroutine;

    private GameObject spawnedItem;

    private IObjectResolver resolver;

    private Run run;
    private RunLevelHandler runLevelHandler;
    private RunItemRegistry itemRegistry;
    private EnemyRegistry enemyRegistry;

    private readonly List<Damageable> spawnedCharacters = new List<Damageable>();

    [Inject]
    public void Construct(IObjectResolver resolver, Run run, RunLevelHandler runLevelHandler, RunItemRegistry itemRegistry, EnemyRegistry enemyRegistry)
    {
        this.resolver = resolver;

        this.run = run;
        this.runLevelHandler = runLevelHandler;
        this.itemRegistry = itemRegistry;
        this.enemyRegistry = enemyRegistry;
    }

    public bool CanInteract(GameObject source) => !used;

    public bool CanSelect(GameObject source) => !used;

    public bool Interact(GameObject source)
    {
        used = true;

        enemies = enemyRegistry.FilterCharacters(blacklist, EnemyRegistry.Filter.Blacklist);

        if (enemies.Count == 0)
        {
            Debug.LogWarning($"No avaible spawnables after applying filter for combat shrine", this);
        }
        else
        {
            spawnCoroutine = StartCoroutine(Spawning(CreateEnemySpawnList(enemies)));
        }

        return true;
    }

    private void Start()
    {
        if (maxSpawnRadius < minSpawnRadius)
        {
            throw new System.Exception($"{nameof(maxSpawnRadius)} can't be smaller than {nameof(minSpawnRadius)}.");
        }

        runLevelHandler.OnUnloadLevel += OnUnloadLevel;
    }

    private void OnUnloadLevel(RunLevelHandler.LevelUnloadEvent _) => ignoreSpawnedDeaths = true;

    private List<Character> CreateEnemySpawnList(List<Character> available)
    {
        int spawned = 0;
        RandomMode randomMode = useSpawnableWeight ? RandomMode.Weighted : RandomMode.Normal;
        int points = Mathf.CeilToInt(combatPoints * (1f + run.Difficulty));

        List<Character> spawnList = new List<Character>();
        FilterUnaffordableSpawnables(available, points);

        while (available.Count > 0 && spawned < maxSpawnables)
        {
            int spawnAmountCap = maxSpawnables - spawned;

            Character highestCostSpawnable = GetHighestCostCharacter(available);
            bool mustUseHighestCost = points > highestCostSpawnable.Cost * spawnAmountCap;

            Character spawnable = mustUseHighestCost ? highestCostSpawnable : GetRandomCharacter(available, randomMode);

            spawnList.Add(spawnable);
            points -= spawnable.Cost;

            FilterUnaffordableSpawnables(available, points);
        }

        return spawnList;
    }

    private enum RandomMode
    {
        Normal,
        Weighted
    }

    private Character GetRandomCharacter(List<Character> characters, RandomMode randomMode)
    {
        return randomMode switch
        {
            RandomMode.Normal => characters[Random.Range(0, characters.Count - 1)],
            RandomMode.Weighted => WeightedSelect.SelectElement(characters),
            _ => null,
        };
    }

    private void FilterUnaffordableSpawnables(List<Character> characters, int points)
    {
        for (int i = characters.Count - 1; i >= 0; i--)
        {
            if (characters[i].Cost > points)
            {
                characters.RemoveAt(i);
            }
        }
    }

    private Character GetHighestCostCharacter(List<Character> characters)
    {
        Character highestCostSpawnable = null;
        int cost = int.MinValue;

        for (int i = 0; i < characters.Count; i++)
        {
            if (characters[i].Cost > cost)
            {
                highestCostSpawnable = characters[i];
            }
        }

        return highestCostSpawnable;
    }

    private IEnumerator Spawning(List<Character> characters)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            Vector2 spawnPosition = new Vector2(
                transform.position.x + Random.Range(minSpawnRadius, maxSpawnRadius),
                transform.position.y + Random.Range(minSpawnRadius, maxSpawnRadius)
                );

            GameObject enemy = resolver.Instantiate(characters[i].Prefab, spawnPosition, Quaternion.identity);

            if (!enemy.TryGetComponent(out DestroyEventTracker destroyEventTracker))
            {
                destroyEventTracker = enemy.AddComponent<DestroyEventTracker>();
            }

            GlobalEventBus.Invoke(new SpawnableSpawnedEvent(enemy));
            destroyEventTracker.OnDestroyed += (_) => GlobalEventBus.Invoke(new SpawnableDestroyEvent(enemy));

            if (enemy.TryGetComponent(out Damageable damageable))
            {
                spawnedCharacters.Add(damageable);
                damageable.OnDespawn += OnSpawnedEntityDeath;
            }

            yield return null;
        }

        if (spawnedCharacters.Count == 0)
        {
            Disappear();
        }
    }

    private void OnSpawnedEntityDeath(Damageable damageable)
    {
        if (run == null || ignoreSpawnedDeaths) return;

        spawnedCharacters.Remove(damageable);

        if (spawnedCharacters.Count == 0)
        {
            DropItem();
            Disappear();
        }
    }

    private void DropItem()
    {
        ItemRarity rarity = WeightedSelect.SelectElement(drops.RaritySlots).rarity;
        ItemData randomItem = itemRegistry.GetRandomItem(rarity, drops.Blacklist);

        spawnedItem = randomItem.CreateInWorld(transform.position, Quaternion.identity);
    }

    private void OnDestroy()
    {
        runLevelHandler.OnUnloadLevel -= OnUnloadLevel;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }

        if (spawnedItem != null)
        {
            Destroy(spawnedItem);
        }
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