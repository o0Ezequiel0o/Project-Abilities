using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

[CreateAssetMenu(fileName = "Shield Steal", menuName = "ScriptableObjects/Passives/Shield Steal", order = 1)]
public class HealthStealData : PassiveData
{
    [field: SerializeField] public HealthType TargetLayer { get; private set; }
    [field: SerializeField] public IStackStat StealRatio { get; private set; }

    [field: Space]

    [field: SerializeField] public float ProcCoefficient { get; private set; }
    [SerializeField] private List<Tag> tags = new List<Tag>();

    public IReadOnlyList<Tag> Tags => tags;

    public override string Description => description.GetLocalizedString();

    public override IPassive CreatePassive(GameObject source, PassiveController passiveController)
    {
        return new HealthSteal(source, passiveController, this);
    }
}