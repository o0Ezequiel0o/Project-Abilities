using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class LevelEnemySpawnDirector : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private SpawnDirectorGlobalSettings settings;
    [SerializeField] private GameLevelInstance gameLevelInstance;

    [Space]

    [SerializeField] private List<Character> whitelist = new List<Character>();

    public int CurrentSpawned => aliveCharacters.Count;

    private readonly List<Character> characters = new List<Character>();
    private readonly HashSet<Character> cachedCharactersRef = new HashSet<Character>();

    private readonly List<CachedCharacterData> cachedCharacters = new List<CachedCharacterData>();
    private readonly List<GameObject> aliveCharacters = new List<GameObject>();

    private readonly List<Spawnpoint> tempSpawnpoints = new List<Spawnpoint>();
    private List<Spawnpoint> spawnpoints = new List<Spawnpoint>();

    private bool processingSpawnpoints = false;
    private float currentPoints = 0;

    private EnemyRegistry enemyRegistry;

    private RunDifficultyHandler runDifficultyHandler;
    private RunLevelHandler runLevelHandler;

    private bool spawn = false;

    [Inject]
    public void Construct(EnemyRegistry enemyRegistry, RunLevelHandler runLevelHandler, RunDifficultyHandler runDifficultyHandler)
    {
        this.enemyRegistry = enemyRegistry;
        this.runLevelHandler = runLevelHandler;
        this.runDifficultyHandler = runDifficultyHandler;
    }

    public void WhitelistSpawnable(Character character)
    {
        if (!whitelist.Contains(character))
        {
            whitelist.Add(character);
            enemyRegistry.FilterCharacters(characters, whitelist, EnemyRegistry.Filter.Whitelist);
        }
    }

    public void WhitelistSpawnables(List<Character> characters)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            if (!whitelist.Contains(characters[i]))
            {
                whitelist.Add(characters[i]);
            }
        }

        enemyRegistry.FilterCharacters(this.characters, whitelist, EnemyRegistry.Filter.Whitelist);
    }

    private void Reset()
    {
        gameLevelInstance = GetComponentInParent<GameLevelInstance>();
    }

    private void Start()
    {
        SubscribeToEvents();

        enemyRegistry.FilterCharacters(characters, whitelist, EnemyRegistry.Filter.Whitelist);
        spawnpoints = new List<Spawnpoint>(gameLevelInstance.Spawnpoints);
        currentPoints = settings.StartingPoints;

        spawn = true;
    }

    private void OnDestroy()
    {
        tempSpawnpoints.Clear();

        spawn = false;
        processingSpawnpoints = false;

        UnsubscribeFromEvents();
        DestroyAllSpawnedCharacters();
    }

    private void Update()
    {
        if (spawn)
        {
            UpdatePoints();
            UpdateSpawning();
        }
    }

    private void SubscribeToEvents()
    {
        runLevelHandler.OnLevelEnd += OnLevelEnd;
        runLevelHandler.OnUnloadLevel += OnUnloadLevel;
    }

    private void UnsubscribeFromEvents()
    {
        if (runLevelHandler != null)
        {
            runLevelHandler.OnLevelEnd -= OnLevelEnd;
            runLevelHandler.OnUnloadLevel -= OnUnloadLevel;
        }
    }

    private void OnLevelEnd(RunLevelHandler.LevelEndEvent @event)
    {
        spawn = false;
    }

    private void OnUnloadLevel(RunLevelHandler.LevelUnloadEvent @event)
    {
        DestroyAllSpawnedCharacters();
        spawn = false;
    }

    private void UpdatePoints()
    {
        float points = (settings.BasePointGeneration + settings.PointGenerationDifficultyRatio * runDifficultyHandler.Difficulty) * Time.deltaTime;
        currentPoints += points;
    }

    private void UpdateSpawning()
    {
        if (processingSpawnpoints) return;
        if (aliveCharacters.Count >= settings.MaxAliveSpawnables) return;

        float debt = Mathf.Max(currentPoints * -1f, 0f);

        if (debt > 0f) return;

        UpdateCachedCharactersByDifficulty();

        if (cachedCharacters.Count <= 0)
        {
            if (characters.Count > 0)
            {
                Debug.LogWarning("No valid spawnables");
            }

            return;
        }

        SpawnCharacter(WeightedSelect.SelectElement(cachedCharacters));
    }

    private void SpawnCharacter(CachedCharacterData cachedCharacter)
    {
        processingSpawnpoints = true;

        tempSpawnpoints.Clear();
        tempSpawnpoints.AddRange(cachedCharacter.Spawnpoints);

        ProcessNextSpawnpoint(cachedCharacter);
    }

    private void ProcessNextSpawnpoint(CachedCharacterData cachedCharacter)
    {
        Spawnpoint spawnpoint = WeightedSelect.SelectElement(tempSpawnpoints);

        if (spawnpoint == null)
        {
            Debug.LogWarning("There are no avaible spawnpoints");
            processingSpawnpoints = false;
        }
        else
        {
            spawnpoint.ProcessBlockedState((blocked) => OnSpawnPointProcessed(cachedCharacter, spawnpoint, blocked));
        }
    }

    private void OnSpawnPointProcessed(CachedCharacterData cachedCharacter, Spawnpoint spawnpoint, bool blocked)
    {
        if (this == null || !spawn)
        {
            processingSpawnpoints = false;
            tempSpawnpoints.Clear();
            return;
        }

        tempSpawnpoints.Remove(spawnpoint);

        if (blocked)
        {
            if (tempSpawnpoints.Count <= 0)
            {
                processingSpawnpoints = false;
                Debug.LogWarning("All avaible spawnpoints are blocked, consider adding more or the map might be full...");
            }
            else
            {
                ProcessNextSpawnpoint(cachedCharacter);
            }
        }
        else
        {
            SpawnSpawnable(cachedCharacter, spawnpoint);
            processingSpawnpoints = false;
        }
    }

    private void SpawnSpawnable(CachedCharacterData cachedCharacter, Spawnpoint spawnpoint)
    {
        GameObject characterInstance = spawnpoint.Spawn(cachedCharacter.Prefab, spawnpoint.transform);

        if (!characterInstance.TryGetComponent(out DestroyEventTracker destroyEventTracker))
        {
            destroyEventTracker = characterInstance.AddComponent<DestroyEventTracker>();
        }

        destroyEventTracker.OnDestroyed += OnSpawnableDeath;
        aliveCharacters.Add(characterInstance);
        currentPoints -= cachedCharacter.Cost;
    }

    private void OnSpawnableDeath(GameObject spawnableInstance)
    {
        if (spawnableInstance != null && spawnableInstance.TryGetComponent(out DestroyEventTracker tracker))
        {
            tracker.OnDestroyed -= OnSpawnableDeath;
        }

        aliveCharacters.Remove(spawnableInstance);
    }

    private void UpdateCachedCharactersByDifficulty()
    {
        float difficulty = runDifficultyHandler.Difficulty;

        for (int i = cachedCharacters.Count - 1; i >= 0; i--)
        {
            if (difficulty < cachedCharacters[i].MinDifficulty || difficulty >= cachedCharacters[i].MaxDifficulty)
            {
                RemoveCachedCharacter(cachedCharacters[i]);
            }
        }

        int oldIndex = characters.Count;

        for (int i = 0; i < oldIndex; i++)
        {
            if (difficulty >= characters[i].MinDifficulty && difficulty < characters[i].MaxDifficulty)
            {
                if (!cachedCharactersRef.Contains(characters[i]))
                {
                    CreateCachedCharacter(characters[i]);
                }
            }
        }
    }

    private void CreateCachedCharacter(Character character)
    {
        List<Spawnpoint> availableSpawnpoints = new List<Spawnpoint>();

        for (int i = 0; i < spawnpoints.Count; i++)
        {
            if (spawnpoints[i].Includes(character))
            {
                availableSpawnpoints.Add(spawnpoints[i]);
            }
        }

        if (availableSpawnpoints.Count <= 0) return;

        CachedCharacterData cachedCharacter = new CachedCharacterData(character, availableSpawnpoints);
        cachedCharactersRef.Add(character);
        cachedCharacters.Add(cachedCharacter);
    }

    private void RemoveCachedCharacter(CachedCharacterData cachedSpawnable)
    {
        cachedCharactersRef.Remove(cachedSpawnable.Character);
        cachedCharacters.Remove(cachedSpawnable);
    }

    private void DestroyAllSpawnedCharacters()
    {
        for (int i = aliveCharacters.Count - 1; i >= 0; i--)
        {
            GameObject instance = aliveCharacters[i];
            if (instance == null) continue;

            if (instance.TryGetComponent(out DestroyEventTracker tracker))
            {
                tracker.OnDestroyed -= OnSpawnableDeath;
            }

            Destroy(instance);
        }

        aliveCharacters.Clear();
    }

    private class CachedCharacterData : IWeighted
    {
        public IReadOnlyList<Spawnpoint> Spawnpoints => spawnpoints;
        public GameObject Prefab => character.Prefab;

        public int Weight => character.Weight;
        public int Cost => character.Cost;

        public float MinDifficulty => character.MinDifficulty;
        public float MaxDifficulty => character.MaxDifficulty;

        public Character Character => character;

        private readonly List<Spawnpoint> spawnpoints;

        private readonly Character character;

        public CachedCharacterData(Character character, List<Spawnpoint> spawnpoints)
        {
            this.character = character;
            this.spawnpoints = spawnpoints;
        }
    }
}