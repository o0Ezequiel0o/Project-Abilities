using UnityEngine;
using Zeke.Stats;

[CreateAssetMenu(fileName = "Thorns", menuName = "ScriptableObjects/Passives/Thorns", order = 1)]
public class ThornsSkillData : PassiveData
{
    [SerializeField] private StatConfig damagePerArmor;
    [field: SerializeField] public float MaxRange { get; private set; } = 2f;

    [field: Space]

    [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
    [field: SerializeField] public float ProcCoefficient { get; private set; } = 0f;

    public override string Description
    {
        get
        {
            return description.GetLocalizedString(new
            {
                damagePerArmor,
                maxRange = MaxRange,
                armorPenetration = ArmorPenetration,
                procCoefficient = ProcCoefficient
            });
        }
    }

    public override IPassive CreatePassive(GameObject source, PassiveController passiveController)
    {
        return new ThornsSkill(source, passiveController, this, damagePerArmor.Create());
    }
}