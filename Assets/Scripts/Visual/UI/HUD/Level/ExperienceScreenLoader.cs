using TMPro;
using UnityEngine;
using VContainer;
using Zeke.UI;

namespace Zeke.UpgradeSystem.UI
{
    public class ExperienceScreenLoader : MonoBehaviour
    {
        [SerializeField] private UIWindow window;

        private IPlayerProvider playerProvider;

        [Inject]
        public void Construct(IPlayerProvider playerProvider)
        {
            this.playerProvider = playerProvider;
        }

        private void Start()
        {
            playerProvider.OnLocalPlayerSpawned += UpdateInterface;

            if (playerProvider.LocalPlayer != null)
            {
                UpdateInterface(playerProvider.LocalPlayer);
            }
        }

        private void UpdateInterface(LocalPlayer localPlayer)
        {
            LevelHandler handler = localPlayer.GetComponent<LevelHandler>();

            handler.onReceivedExperience.Subscribe(OnReceivedExperience);
            handler.onLevelUp.Subscribe(OnLevelUp);

            UpdateLevel(handler.Level);
            UpdateExperience(handler.Experience, handler.ExperienceRequired);

            window.TryGetElement<TextMeshProUGUI>("Level Text").SetText(GetLevelText(handler.Level));
            window.TryGetElement<StatusBar>("Bar").UpdateBar(handler.Experience / Mathf.Max(float.Epsilon, handler.ExperienceRequired));
        }

        private void OnReceivedExperience(LevelHandler.ExperienceUpdate experienceUpdate)
        {
            UpdateExperience(experienceUpdate.experience, experienceUpdate.experienceRequired);
        }

        private void OnLevelUp(LevelHandler.LevelUpInfo levelUpInfo)
        {
            UpdateLevel(levelUpInfo.newLevel);
        }

        private string GetLevelText(int level) => $"Level {level}";

        private void UpdateLevel(int level)
        {
            window.TryGetElement<TextMeshProUGUI>("Level Text").SetText(GetLevelText(level));
        }

        private void UpdateExperience(int current, int required)
        {
            window.TryGetElement<StatusBar>("Bar").UpdateBar((float)current / required);
        }
    }
}