using System;
using UnityEngine;
using Zeke.Collections;
using Zeke.Stats;

namespace Zeke.UpgradeSystem
{
    public class LevelHandler : MonoBehaviour
    {
        [field: SerializeField] public Stat ExperienceMultiplier { get; private set; }

        public int Level { get; private set; } = 1;

        public int Experience => experience;
        public int ExperienceRequired => experienceRequired;

        public readonly OrderedAction<LevelUpInfo> onLevelUp = new OrderedAction<LevelUpInfo>();
        public readonly OrderedAction<ExperienceUpdate> onReceiveExperience = new OrderedAction<ExperienceUpdate>();
        public readonly OrderedAction<ExperienceUpdate> onReceivedExperience = new OrderedAction<ExperienceUpdate>();

        private int experience = 0;
        private int experienceRequired = 0;

        private IUpgradable[] upgradableComponents;

        public readonly struct ExperienceUpdate
        {
            public readonly int change;
            public readonly int rawChanged;

            public readonly int experience;
            public readonly int experienceRequired;

            public ExperienceUpdate(int changed, int rawChanged, int experience, int experienceRequired)
            {
                this.change = changed;
                this.rawChanged = rawChanged;
                this.experience = experience;
                this.experienceRequired = experienceRequired;
            }
        }

        public readonly struct LevelUpInfo
        {
            public readonly int oldLevel;
            public readonly int newLevel;

            public readonly int levels;

            public LevelUpInfo(int oldLevel, int newLevel, int levels)
            {
                this.oldLevel = oldLevel;
                this.newLevel = newLevel;
                this.levels = levels;
            }
        }

        public void GiveExperience(int experienceGained)
        {
            int rawChanged = Mathf.Max(0, experienceGained);
            int experienceReceived = Mathf.FloorToInt(rawChanged * ExperienceMultiplier.Value);

            if (experienceReceived <= 0 && rawChanged > 0 && ExperienceMultiplier.Value > 0)
            {
                experienceReceived = 1;
            }

            experience += experienceReceived;
            onReceiveExperience?.Invoke(new ExperienceUpdate(experienceReceived, rawChanged, experience, experienceRequired));

            int levelsToGain = CalculateLevelsToGain();

            if (levelsToGain > 0)
            {
                experience -= CalculateExperienceForLevels(levelsToGain);
                IncreaseLevel(levelsToGain);
            }

            onReceivedExperience?.Invoke(new ExperienceUpdate(experienceReceived, rawChanged, experience, experienceRequired));
        }

        private int CalculateLevelsToGain()
        {
            double a = 75.0;
            double b = 150.0 * Level - 125.0;
            double c = -experience;

            double discriminant = (b * b) - (4.0 * a * c);
            if (discriminant < 0) return 0;

            double k = (-b + Math.Sqrt(discriminant)) / (2.0 * a);
            return Mathf.FloorToInt((float)k);
        }

        private int CalculateExperienceForLevels(int k)
        {
            long totalXP = 75L * k * k + (150L * Level - 125L) * k;
            return (int)totalXP;
        }

        public void IncreaseLevel(int levels)
        {
            Level += levels;

            CalculateNextLevelExperience();
            UpgradeComponents(levels);

            int previousLevel = Level - levels;

            onLevelUp?.Invoke(new LevelUpInfo(previousLevel, Level, levels));
        }

        private void Awake()
        {
            upgradableComponents = GetComponentsInChildren<IUpgradable>();
            CalculateNextLevelExperience();
        }

        private void UpgradeComponents(int levels)
        {
            for (int i = 0; i < upgradableComponents.Length; i++)
            {
                upgradableComponents[i].Upgrade(levels);
            }
        }

        private void CalculateNextLevelExperience()
        {
            experienceRequired = (150 * Level) - 50;
        }
    }
}