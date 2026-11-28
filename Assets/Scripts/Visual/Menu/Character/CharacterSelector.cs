using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Zeke.UI;
using System;

public class CharacterSelector : MonoBehaviour
{
    [Tooltip("Where the selected character will be saved (for persistent data)")]
    [SerializeField] private Character selectedSave;

    [Space]

    [SerializeField] private UIWindow optionPrefab;
    [SerializeField] private RectTransform root;

    [Space]

    [SerializeField] private List<Character> characters;

    public Character SelectedCharacter { get; private set; }

    public Action<Character> onCharacterSelected;

    private void Awake()
    {
        for (int i = 0; i < characters.Count; i++)
        {
            UIWindow window = Instantiate(optionPrefab, root);

            Character character = characters[i];
            window.TryGetElement<Button>("Button").onClick.AddListener(() => OnCharacterSelected(character));
        }
    }

    private void Start()
    {
        if (SelectedCharacter == null && characters.Count > 0)
        {
            OnCharacterSelected(characters[0]);
        }
    }

    private void OnCharacterSelected(Character character)
    {
        SelectedCharacter = character;
        selectedSave.LoadSpawnable(character);
        onCharacterSelected?.Invoke(character);
    }
}