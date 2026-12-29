using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

[CreateAssetMenu(fileName = "Health Steal", menuName = "ScriptableObjects/Passives/Health Steal", order = 1)]
public class HealthStealData : PassiveData
{
    [field: SerializeField] public HealthType TargetLayer { get; private set; }
    [SerializeField] private StatConfig stealRatio;

    [field: Space]

    [field: SerializeField] public float ProcCoefficient { get; private set; }
    [SerializeField] private List<Tag> tags = new List<Tag>();

    public IReadOnlyList<Tag> Tags => tags;

    public override string Description
    {
        get
        {
            return description.GetLocalizedString(new
            {
                targetLayer = TargetLayer,
                stealRatio
            });
        }
    }

    public override IPassive CreatePassive(GameObject source, PassiveController passiveController)
    {
        return new HealthSteal(source, passiveController, this, stealRatio.Create());
    }
}