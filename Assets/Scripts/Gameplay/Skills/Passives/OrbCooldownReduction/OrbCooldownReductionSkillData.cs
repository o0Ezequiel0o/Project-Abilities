using UnityEngine;
using Zeke.Stats;

[CreateAssetMenu(fileName = "Orb Cooldown Reduction", menuName = "ScriptableObjects/Passives/OrbCooldownReduction", order = 1)]
public class OrbCooldownReductionSkillData : PassiveData
{
    [Space]

    [SerializeField] private Stat flatCooldownReduction;

    private Stat FlatCooldownReduction => flatCooldownReduction.DeepCopy();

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