using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

[CreateAssetMenu(fileName = "Heal On Kill", menuName = "ScriptableObjects/Passives/HealOnKill", order = 1)]
public class HealOnKillSkillData : PassiveData
{
    [field: SerializeField] public HealthType HealthType { get; private set; }
    [SerializeField] private StatConfig healAmount;
    [field: SerializeField] public float ProcCoefficient { get; private set; }  = 1f;

    private Stat HealAmount => healAmount.Create();

    public override string Description
    {
        get
        {
            return description.GetLocalizedString(new
            {
                healAmount = HealAmount,
                procCoefficient = ProcCoefficient
            });
        }
    }

    public override IPassive CreatePassive(GameObject source, PassiveController passiveController)
    {
        return new HealOnKillSkill(source, passiveController, this, HealAmount);
    }
}