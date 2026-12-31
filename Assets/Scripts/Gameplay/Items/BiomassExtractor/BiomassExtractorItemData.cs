using UnityEngine;
using UnityEngine.Search;
using Zeke.FloatingOrbs;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Biomass Extractor", menuName = "Item/Items/BiomassExtractor", order = 1)]
    public class BiomassExtractorItemData : ItemData
    {
        [field: Space]

        [field: SearchContext($"p: t:{nameof(FloatingOrb)}", "asset", SearchViewFlags.GridView)]
        [field: SerializeField] public FloatingOrb Prefab { get; private set; }
        [field: SerializeField] public float ProcChance { get; private set; }

        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Healing { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat TempHealth { get; private set; }
        [field: SerializeField] public float TempHealthDecay { get; private set; }
        [field: SerializeField] public float DecayTickDuration { get; private set; }

        [field: Space]

        [field: SerializeField] public float ProcCoefficient { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    procChance = ProcChance,
                    healing = Healing,
                    tempHealth = TempHealth,
                    tempHealthDecay = TempHealthDecay,
                    decayTickDuration = DecayTickDuration
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new BiomassExtractorItem(source, this);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return string.Empty;
        }
    }
}