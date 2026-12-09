using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using VContainer;
using VContainer.Unity;
using Zeke.DamageSystem;
using Zeke.EventSystem;
using Zeke.InteractionSystem;

public class BossSpawner : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
{
    [Header("Spawning")]
    [SerializeField] private Transform portalSpawn;
    [SerializeField] private GameObject portalPrefab;

    [Header("Visual")]
    [field: SerializeField] public Sprite InteractOverlay { get; private set; }
    [SerializeField] private LocalizedString objectName;
    [field: SerializeField] public Sprite Icon { get; private set; }

    public string Name => objectName.GetLocalizedString();

    public string Cost => "No Cost";

    private bool activated = false;

    private RunLevelHandler runLevelHandler;
    private RunEventBus runEventBus;

    private EnemyRegistry enemyRegistry;
    private IObjectResolver resolver;

    private readonly List<Damageable> tracked = new List<Damageable>();

    [Inject]
    public void Construct(IObjectResolver resolver, RunLevelHandler runLevelHandler, RunEventBus runEventBus, EnemyRegistry enemyRegistry)
    {
        this.runLevelHandler = runLevelHandler;
        this.runEventBus = runEventBus;

        this.enemyRegistry = enemyRegistry;
        this.resolver = resolver;
    }

    public bool CanInteract(GameObject source) => !activated;
    public bool CanSelect(GameObject source) => !activated;

    public bool Interact(GameObject source)
    {
        activated = true;

        GameLevel level = runLevelHandler.CurrentGameLevel;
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

        runEventBus.Invoke(new BossSpawnEvent(runLevelHandler.CurrentGameLevel, runLevelHandler.CurrentLevelInstance, runLevelHandler.CurrentLevel, whitelist));

        if (whitelist.Count == 0)
        {
            throw new System.Exception($"Can't spawn boss, {nameof(whitelist)} is empty after event '{nameof(BossSpawnEvent)}' (before event: {level.BossWhitelist.Count}).");
        }

        Character character = whitelist[Random.Range(0, whitelist.Count)];
        GameObject boss = resolver.Instantiate(character.Prefab, transform.position, Quaternion.identity);

        if (boss.TryGetComponent(out Damageable damageable))
        {
            damageable.OnDespawn += OnSpawnableDeath;
            tracked.Add(damageable);
        }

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
            runLevelHandler.EndLevel();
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

    private readonly struct BossSpawnEvent : IEvent
    {
        public readonly GameLevel gameLevel;
        public readonly GameLevelInstance levelInstance;

        public readonly int level;
        public readonly List<Character> whitelist;

        public BossSpawnEvent(GameLevel gameLevel, GameLevelInstance levelInstance, int level, List<Character> whitelist)
        {
            this.gameLevel = gameLevel;
            this.levelInstance = levelInstance;
            this.level = level;

            this.whitelist = whitelist;
        }
    }
}