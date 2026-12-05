using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.EventSystem;

public class EnemySpawnDirector : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float startingPoints = 1f;

    [Header("Points per Second")]
    [SerializeField] private float basePointGeneration = 1f;
    [SerializeField] private float pointGenerationDifficultyRatio = 0f;

    [Header("Spawning")]
    [SerializeField] private int maxAliveSpawnables = 1000;

    [Space]

    [SerializeField] private List<Character> whitelist;

    private readonly List<Character> characters = new List<Character>();

    private readonly Dictionary<CachedCharacterData, Character> cachedCharactersRef = new Dictionary<CachedCharacterData, Character>();
    private readonly List<CachedCharacterData> cachedCharacters = new List<CachedCharacterData>();
    private readonly List<GameObject> aliveCharacters = new List<GameObject>();

    private readonly List<Spawnpoint> tempSpawnpoints = new List<Spawnpoint>();
    private List<Spawnpoint> spawnpoints = new List<Spawnpoint>();

    private bool processingSpawnpoints = false;
    private float currentPoints = 0;

    private Run run;
    private RunLevelHandler runLevelHandler;
    private EnemyRegistry enemyRegistry;

    private bool spawn = false;

    [Inject]
    public void Construct(Run run, RunLevelHandler runLevelHandler, EnemyRegistry enemyRegistry)
    {
        this.run = run;
        this.runLevelHandler = runLevelHandler;
        this.enemyRegistry = enemyRegistry;
    }

    public void WhitelistSpawnable(Character character)
    {
        whitelist.Add(character);
        enemyRegistry.FilterCharacters(characters, whitelist, EnemyRegistry.Filter.Whitelist);
    }

    public void WhitelistSpawnables(List<Character> characters)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            whitelist.Add(characters[i]);
        }  
    }

    private void Start()
    {
        SubscribeToEvents();

        if (runLevelHandler.CurrentLevelInstance != null)
        {
            spawnpoints = new List<Spawnpoint>(runLevelHandler.CurrentLevelInstance.Spawnpoints);
            spawn = true;
        }

        enemyRegistry.FilterCharacters(characters, whitelist, EnemyRegistry.Filter.Whitelist);
        currentPoints = startingPoints;
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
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
        runLevelHandler.OnLevelStart += OnLevelStart;
        runLevelHandler.OnUnloadLevel += OnUnloadLevel;
    }

    private void UnsubscribeFromEvents()
    {
        if (runLevelHandler != null)
        {
            runLevelHandler.OnLevelEnd -= OnLevelEnd;
            runLevelHandler.OnLevelStart -= OnLevelStart;
            runLevelHandler.OnUnloadLevel -= OnUnloadLevel;
        }
    }

    private void OnLevelEnd(RunLevelHandler.LevelEndEvent @event)
    {
        spawn = false;
    }

    private void OnLevelStart(RunLevelHandler.LevelStartEvent @event)
    {
        spawnpoints = new List<Spawnpoint>(runLevelHandler.CurrentLevelInstance.Spawnpoints);
        cachedCharactersRef.Clear();
        cachedCharacters.Clear();
        spawn = true;
    }

    private void OnUnloadLevel(RunLevelHandler.LevelUnloadEvent @event)
    {
        DestroyAllSpawnedCharacters();
        spawn = false;
    }

    private void UpdatePoints()
    {
        float points = (basePointGeneration + pointGenerationDifficultyRatio * run.Difficulty) * Time.deltaTime;
        currentPoints += points;
    }

    private void UpdateSpawning()
    {
        if (processingSpawnpoints) return;
        if (aliveCharacters.Count >= maxAliveSpawnables) return;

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
        }
        else
        {
            spawnpoint.ProcessBlockedState((blocked) => OnSpawnPointProcessed(cachedCharacter, spawnpoint, blocked));
        }
    }

    private void OnSpawnPointProcessed(CachedCharacterData cachedCharacter, Spawnpoint spawnpoint, bool blocked)
    {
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
        GameObject characterInstance = spawnpoint.Spawn(cachedCharacter.Prefab, transform);

        if (!characterInstance.TryGetComponent(out DestroyEventTracker destroyEventTracker))
        {
            destroyEventTracker = characterInstance.AddComponent<DestroyEventTracker>();
        }

        destroyEventTracker.OnDestroyed += OnSpawnableDeath;
        aliveCharacters.Add(characterInstance);
        currentPoints -= cachedCharacter.Cost;

        GlobalEventBus.Invoke(new SpawnableSpawnedEvent(characterInstance));
    }

    private void OnSpawnableDeath(GameObject spawnableInstance)
    {
        aliveCharacters.Remove(spawnableInstance);
        GlobalEventBus.Invoke(new SpawnableDestroyEvent(spawnableInstance));
    }

    private void UpdateCachedCharactersByDifficulty()
    {
        for (int i = cachedCharacters.Count - 1; i >= 0; i--)
        {
            if (run.Difficulty > cachedCharacters[i].MaxDifficulty)
            {
                RemoveCachedCharacter(cachedCharacters[i]);
            }
        }

        int oldIndex = characters.Count;

        for (int i = 0; i < oldIndex; i++)
        {
            if (run.Difficulty >= characters[i].MinDifficulty && run.Difficulty < characters[i].MaxDifficulty)
            {
                if (!cachedCharactersRef.ContainsValue(characters[i]))
                {
                    CreateCachedCharacter(characters[i]);
                }
            }
        }
    }

    private void CreateCachedCharacter(Character character)
    {
        List<Spawnpoint> avaibleSpawnpoints = new List<Spawnpoint>();

        for (int i = 0; i < spawnpoints.Count; i++)
        {
            if (spawnpoints[i].Includes(character))
            {
                avaibleSpawnpoints.Add(spawnpoints[i]);
            }
        }

        if (avaibleSpawnpoints.Count <= 0)
        {
            CachedCharacterData cachedCharacter = new CachedCharacterData(character, avaibleSpawnpoints);
            cachedCharactersRef.Add(cachedCharacter, character);
            cachedCharacters.Add(cachedCharacter);
        }
        else
        {
            CachedCharacterData cachedCharacter = new CachedCharacterData(character, avaibleSpawnpoints);
            cachedCharactersRef.Add(cachedCharacter, character);
            cachedCharacters.Add(cachedCharacter);
        }
    }

    private void RemoveCachedCharacter(CachedCharacterData cachedSpawnable)
    {
        cachedCharactersRef.Remove(cachedSpawnable);
        cachedCharacters.Remove(cachedSpawnable);
    }

    private void DestroyAllSpawnedCharacters()
    {
        for (int i = aliveCharacters.Count - 1; i >= 0; i--)
        {
            Destroy(aliveCharacters[i]);
        }
    }

    private class CachedCharacterData : IWeighted
    {
        public IReadOnlyList<Spawnpoint> Spawnpoints => spawnpoints;
        public GameObject Prefab => character.Prefab;

        public int Weight => character.Weight;
        public int Cost => character.Cost;

        public float MinDifficulty => character.MinDifficulty;
        public float MaxDifficulty => character.MaxDifficulty;

        private readonly List<Spawnpoint> spawnpoints;

        private readonly int maxSpawnRollWeight;
        private readonly Character character;

        public CachedCharacterData(Character character, List<Spawnpoint> spawnpoints)
        {
            this.character = character;
            this.spawnpoints = spawnpoints;
            maxSpawnRollWeight = GetMaxSpawnpointRollWeight();
        }

        public Spawnpoint GetRandomSpawnpoint()
        {
            int randomWeight = Random.Range(0, maxSpawnRollWeight);

            for (int i = 0; i < spawnpoints.Count; i++)
            {
                if (spawnpoints[i].Weight > randomWeight)
                {
                    return spawnpoints[i];
                }
                else
                {
                    randomWeight -= spawnpoints[i].Weight;
                }
            }

            return null;
        }

        private int GetMaxSpawnpointRollWeight()
        {
            int maxWeight = 0;

            for (int i = 0; i < spawnpoints.Count; i++)
            {
                maxWeight += spawnpoints[i].Weight;
            }

            return maxWeight;
        }
    }
}