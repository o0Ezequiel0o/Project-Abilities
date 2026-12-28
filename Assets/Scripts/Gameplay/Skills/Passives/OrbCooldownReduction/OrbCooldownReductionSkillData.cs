using UnityEngine;
using Zeke.Stats;
using Zeke.Tags;

[CreateAssetMenu(fileName = "Orb Cooldown Reduction", menuName = "ScriptableObjects/Passives/OrbCooldownReduction", order = 1)]
public class OrbCooldownReductionSkillData : PassiveData
{
    [field: Space]

    [field: SerializeField] public Tag OrbTag { get; private set; }
    [SerializeField] private StatConfig flatCooldownReduction;

    private Stat FlatCooldownReduction => flatCooldownReduction.Create();

    public override string Description
    {
        get
        {
            return description.GetLocalizedString(new
            {
                flatCooldownReduction = FlatCooldownReduction
            });
        }
    }

    public override IPassive CreatePassive(GameObject source, PassiveController passiveController)
    {
        return new OrbCooldownReductionSkill(source, passiveController, this, FlatCooldownReduction);
    }
}