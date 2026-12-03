using System.Collections.Generic;
using UnityEngine;
using Zeke.EventSystem;
using Zeke.DamageSystem;
using Zeke.InteractionSystem;
using VContainer;
using VContainer.Unity;

public class BossSpawner : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
{
    [Header("Spawning")]
    [SerializeField] private Transform portalSpawn;
    [SerializeField] private GameObject portalPrefab;

    [Header("Visual")]
    [field: SerializeField] public Sprite InteractOverlay { get; private set; }
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    public string Cost => "No Cost";

    private bool activated = false;

    private RunLevelHandler runLevelHandler;
    private EnemyRegistry enemyRegistry;

    private IObjectResolver resolver;

    private readonly List<Damageable> tracked = new List<Damageable>();

    [Inject]
    public void Construct(IObjectResolver resolver, RunLevelHandler runLevelHandler, EnemyRegistry enemyRegistry)
    {
        this.runLevelHandler = runLevelHandler;
        this.enemyRegistry = enemyRegistry;
        this.resolver = resolver;
    }

    public bool CanInteract(GameObject source) => !activated;
    public bool CanSelect(GameObject source) => !activated;

    public bool Interact(GameObject source)
    {
        activated = true;

        GameLevel level = runLevelHandler.CurrentLevel;
        GameLevelInstance levelInstance = runLevelHandler.CurrentLevelInstance;

        List<Character> filter = new List<Character>(level.BossWhitelist);
        List<Character> whitelist = new List<Character>(level.BossWhitelist);

        if (level.BossWhitelist.Count == 0)
        {
            throw new System.Exception($"Can't spawn boss, {nameof(level.BossWhitelist)} is empty.");
        }

        enemyRegistry.FilterCharacters(whitelist, filter, EnemyRegistry.Filter.Whitelist);

        if (whitelist.Count == 0)
        {
            throw new System.Exception($"Can't spawn boss, {nameof(whitelist)} is empty (before filter: {level.BossWhitelist.Count}).");
        }

        GlobalEventBus.Invoke(new SpawnBossEvent(level, levelInstance, whitelist));

        if (whitelist.Count == 0)
        {
            throw new System.Exception($"Can't spawn boss, {nameof(whitelist)} was emptied after {nameof(SpawnBossEvent)} event.");
        }

        Character character = whitelist[Random.Range(0, whitelist.Count)];
        GameObject boss = resolver.Instantiate(character.Prefab, transform.position, Quaternion.identity);

        if (boss.TryGetComponent(out Damageable damageable))
        {
            damageable.OnDespawn += OnSpawnableDeath;
            tracked.Add(damageable);
        }

        GlobalEventBus.Invoke(new SpawnedBossEvent(level, levelInstance, character, boss));

        return true;
    }

    private void OnSpawnableDeath(Damageable damageable)
    {
        if (!Application.isPlaying) return;

        damageable.OnDespawn -= OnSpawnableDeath;
        tracked.Remove(damageable);

        if (tracked.Count == 0)
        {
            resolver.Instantiate(portalPrefab, portalSpawn.position, Quaternion.identity);
            GlobalEventBus.Invoke(new RunLevelHandler.LevelEndEvent());
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < tracked.Count; i++)
        {
            if (tracked[i] == null) continue;
            tracked[i].OnDespawn -= OnSpawnableDeath;
        }

        tracked.Clear();
    }

    public readonly struct SpawnBossEvent : IGlobalEvent
    {
        public readonly GameLevel level;
        public readonly GameLevelInstance levelInstance;
        public readonly List<Character> whitelistedBosses;

        public SpawnBossEvent(GameLevel level, GameLevelInstance levelInstance, List<Character> whitelistedBosses)
        {
            this.level = level;
            this.levelInstance = levelInstance;
            this.whitelistedBosses = whitelistedBosses;
        }
    }

    public readonly struct SpawnedBossEvent : IGlobalEvent
    {
        public readonly GameLevel level;
        public readonly GameLevelInstance levelInstance;

        public readonly Character character;
        public readonly GameObject characterInstance;

        public SpawnedBossEvent(GameLevel level, GameLevelInstance levelInstance, Character character, GameObject characterInstance)
        {
            this.level = level;
            this.levelInstance = levelInstance;
            this.character = character;
            this.characterInstance = characterInstance;
        }
    }
}