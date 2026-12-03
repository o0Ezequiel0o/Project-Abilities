using System.Collections.Generic;
using UnityEngine;

public class EnemyRegistry : MonoBehaviour
{
    private readonly List<Character> registeredCharacters = new List<Character>();

    public void FilterCharacters(List<Character> characters, List<Character> filter, Filter filterType)
    {
        characters.Clear();

        for (int i = 0; i < registeredCharacters.Count; i++)
        {
            switch (filterType)
            {
                case Filter.Blacklist:
                    if (!filter.Contains(registeredCharacters[i])) characters.Add(registeredCharacters[i]);
                    break;

                case Filter.Whitelist:
                    if (filter.Contains(registeredCharacters[i])) characters.Add(registeredCharacters[i]);
                    break;
            }
        }
    }

    public List<Character> FilterCharacters(List<Character> filter, Filter filterType)
    {
        List<Character> characters = new List<Character>();
        FilterCharacters(characters, filter, filterType);
        return characters;
    }

    public void Add(List<Character> characters)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            Add(characters[i]);
        }
    }

    public void Add(Character character)
    {
        if (character == null)
        {
            throw new System.Exception("Character cannot be null");
        }

        registeredCharacters.Add(character);
    }

    public void Remove(Character character)
    {
        if (character == null)
        {
            throw new System.Exception("Character cannot be null");
        }

        registeredCharacters.Remove(character);
    }

    public enum Filter
    {
        Blacklist,
        Whitelist
    }
}