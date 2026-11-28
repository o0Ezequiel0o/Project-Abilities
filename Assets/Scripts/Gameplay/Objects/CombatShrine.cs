using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zeke.GlobalEventsBus;

public class CombatShrine : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
{
    [Header("Visual - Object")]
    [field: SerializeField] public Sprite InteractOverlay { get; private set; }

    [field: Header("Visual - Tooltip UI")]
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    [Header("Settings")]
    [SerializeField] private int maxSpawnables = 10;
    [SerializeField] private int combatPoints = 50;
    [SerializeField] private List<Spawnable> blacklist;

    [Header("Spawning")]
    [SerializeField] private float minSpawnRadius;
    [SerializeField] private float maxSpawnRadius;

    [Space]

    [SerializeField] private bool useSpawnableWeight = false;

    public string Cost => "Free";

    private bool used = false;

    private List<Spawnable> enemies;
    private Coroutine spawnCoroutine;

    public bool CanInteract(GameObject source) => !used;

    public bool CanSelect(GameObject source) => !used;

    public bool Interact(GameObject source)
    {
        used = true;

        enemies = EnemyRegistry.Instance.FilterSpawnables(blacklist, EnemyRegistry.Filter.Blacklist);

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

    private void Awake()
    {
        if (maxSpawnRadius < minSpawnRadius)
        {
            throw new System.Exception($"{nameof(maxSpawnRadius)} can't be smaller than {nameof(minSpawnRadius)}.");
        }
    }

    private List<Spawnable> CreateEnemySpawnList(List<Spawnable> available)
    {
        int spawned = 0;
        RandomMode randomMode = useSpawnableWeight ? RandomMode.Weighted : RandomMode.Normal;
        int points = Mathf.CeilToInt(combatPoints * (1f + Run.Instance.Difficulty));

        List<Spawnable> spawnList = new List<Spawnable>();
        FilterUnaffordableSpawnables(available, points);

        while (available.Count > 0 && spawned < maxSpawnables)
        {
            int spawnAmountCap = maxSpawnables - spawned;

            Spawnable highestCostSpawnable = GetHighestCostSpawnable(available);
            bool mustUseHighestCost = points > highestCostSpawnable.Cost * spawnAmountCap;

            Spawnable spawnable = mustUseHighestCost ? highestCostSpawnable : GetRandomSpawnable(available, randomMode);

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

    private Spawnable GetRandomSpawnable(List<Spawnable> spawnables, RandomMode randomMode)
    {
        return randomMode switch
        {
            RandomMode.Normal => spawnables[Random.Range(0, spawnables.Count - 1)],
            RandomMode.Weighted => WeightedSelect.SelectElement(spawnables),
            _ => null,
        };
    }

    private void FilterUnaffordableSpawnables(List<Spawnable> spawnables, int points)
    {
        for (int i = spawnables.Count - 1; i >= 0; i--)
        {
            if (spawnables[i].Cost > points)
            {
                spawnables.RemoveAt(i);
            }
        }
    }

    private Spawnable GetHighestCostSpawnable(List<Spawnable> spawnables)
    {
        Spawnable highestCostSpawnable = null;
        int cost = int.MinValue;

        for (int i = 0; i < spawnables.Count; i++)
        {
            if (spawnables[i].Cost > cost)
            {
                highestCostSpawnable = spawnables[i];
            }
        }

        return highestCostSpawnable;
    }

    private IEnumerator Spawning(List<Spawnable> spawnables)
    {
        for (int i = 0; i < spawnables.Count; i++)
        {
            Vector2 spawnPosition = new Vector2(
                transform.position.x + Random.Range(minSpawnRadius, maxSpawnRadius),
                transform.position.y + Random.Range(minSpawnRadius, maxSpawnRadius)
                );

            GameObject enemy = Instantiate(spawnables[i].Prefab, spawnPosition, Quaternion.identity);

            if (!enemy.TryGetComponent(out DestroyEventTracker destroyEventTracker))
            {
                destroyEventTracker = enemy.AddComponent<DestroyEventTracker>();
            }

            GlobalEventBus.Invoke(new SpawnableSpawnedEvent(enemy));
            destroyEventTracker.onDestroy += (_) => GlobalEventBus.Invoke(new SpawnableDestroyEvent(enemy));

            yield return null;
        }
    }

    private void OnDestroy()
    {
        StopCoroutine(spawnCoroutine);
    }
}