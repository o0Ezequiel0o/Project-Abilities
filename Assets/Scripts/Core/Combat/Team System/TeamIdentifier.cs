using UnityEngine;
using VContainer;

namespace Zeke.TeamSystem
{
    [DisallowMultipleComponent]
    public class TeamIdentifier : MonoBehaviour
    {
        [SerializeField] private Teams team;

        public Teams Team
        {
            get => team;
            set => team = value;
        }

        private TeamManager teamManager;
        private bool registered = false;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;

            if (isActiveAndEnabled)
            {
                teamManager.Add(gameObject, this);
                registered = true;
            }
        }

        public void ChangeTeam(Teams team)
        {
            teamManager.ChangeTeams(gameObject, team);
            this.team = team;
        }

        private void OnEnable()
        {
            if (!registered && teamManager != null)
            {
                teamManager.Add(gameObject, this);
                registered = true;
            }
        }

        private void OnDisable()
        {
            if (registered && teamManager != null)
            {
                teamManager.Remove(gameObject, this);
                registered = false;
            }
        }
    }

    public enum Teams
    {
        Team1,
        Team2,
        Team3,
        Team4,
        Team5,
        Team6,
        Team7,
        Team8,
        IgnoreTeam,
    }
}