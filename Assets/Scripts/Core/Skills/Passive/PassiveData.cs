using UnityEngine;
using UnityEngine.Localization;

public abstract class PassiveData : ScriptableObject
{
    [field: Header("Display")]
    [field: SerializeField] public Sprite Icon { get; private set; }
    [SerializeField] protected LocalizedString passiveName;
    [SerializeField] protected LocalizedString description;

    public string Name => passiveName.GetLocalizedString();
    public abstract string Description { get; }

    public abstract IPassive CreatePassive(GameObject source, PassiveController passiveController);
}