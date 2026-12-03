using System.Collections.Generic;
using UnityEngine;

public class LevelRegistry : MonoBehaviour
{
    private readonly Dictionary<string, GameLevel> gameLevels = new Dictionary<string, GameLevel>();
    private readonly List<string> startLevels = new List<string>();

    public IReadOnlyDictionary<string, GameLevel> GameLevels => gameLevels;
    public IReadOnlyList<string> StartLevels => startLevels;

    public GameLevel GetRandomStartLevel()
    {
        if (startLevels.Count == 0)
        {
            throw new System.Exception("No start levels loaded.");
        }
        else
        {
            string randomStartLevelID = startLevels[Random.Range(0, startLevels.Count)];
            return gameLevels[randomStartLevelID];
        }
    }

    public GameLevel GetLevel(string id)
    {
        if (!gameLevels.TryGetValue(id, out GameLevel gameLevel))
        {
            throw new System.Exception($"{id} is not registered in {nameof(gameLevels)}.");
        }
        else
        {
            return gameLevel;
        }
    }

    public void AddLevel(GameLevel level)
    {
        if (level.StartLevel) startLevels.Add(level.ID);
        gameLevels.Add(level.ID, level);
    }

    public void AddLevels(List<GameLevel> levels)
    {
        for (int i = 0; i < levels.Count; i++)
        {
            AddLevel(levels[i]);
        }
    }

    public void RemoveLevel(GameLevel level)
    {
        if (level.StartLevel) startLevels.Remove(level.ID);
        gameLevels.Remove(level.ID);
    }

    public void RemoveLevels(List<GameLevel> levels)
    {
        for (int i = 0; i < levels.Count; i++)
        {
            RemoveLevel(levels[i]);
        }
    }
}