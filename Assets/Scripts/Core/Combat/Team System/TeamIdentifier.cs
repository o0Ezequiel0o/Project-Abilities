using System;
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

        public event Action<TeamIdentifier> OnTeamChanged;
        public event Action<TeamIdentifier> OnRemoved;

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

        public void ChangeTeams(GameObject targetObj)
        {
            ChangeTeams(teamManager.GetTeam(targetObj));
        }

        public void ChangeTeams(Teams newTeam)
        {
            if (Team == newTeam) return;

            teamManager.Remove(gameObject, this);
            Team = newTeam;
            teamManager.Add(gameObject, this);

            OnTeamChanged?.Invoke(this);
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
                OnRemoved?.Invoke(this);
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