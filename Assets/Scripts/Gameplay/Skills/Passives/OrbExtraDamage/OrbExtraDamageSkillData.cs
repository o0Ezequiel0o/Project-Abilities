using UnityEngine;
using Zeke.Stats;
using Zeke.Tags;

[CreateAssetMenu(fileName = "Orb Extra Damage", menuName = "ScriptableObjects/Passives/OrbExtraDamage", order = 1)]
public class OrbExtraDamageSkillData : PassiveData
{
    [field: Space]

    [field: SerializeField] public Tag OrbTag { get; private set; }
    [SerializeField] private StatConfig extraDamage;
    [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
    [field: SerializeField] public float ProcCoefficient { get; private set; } = 0f;

    private Stat ExtraDamage => extraDamage.Create();

    public override string Description
    {
        get
        {
            return description.GetLocalizedString(new
            {
                extraDamage = ExtraDamage,
                armorPenetration = ArmorPenetration,
                procCoefficient = ProcCoefficient
            });
        }
    }

    public override IPassive CreatePassive(GameObject source, PassiveController passiveController)
    {
        return new OrbExtraDamageSkill(source, passiveController, this, ExtraDamage);
    }
}