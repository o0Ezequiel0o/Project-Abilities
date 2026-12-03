using UnityEngine;
using VContainer;

namespace Zeke.TeamSystem
{
    [DisallowMultipleComponent]
    public class TeamIdentifier : MonoBehaviour
    {
        [SerializeField] private Teams team;

        public Teams Team => team;

        private TeamManager teamManager;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public void ChangeTeam(Teams team)
        {
            teamManager.ChangeTeams(gameObject, team);
            this.team = team;
        }

        private void Start()
        {
            teamManager.Add(gameObject, this);
        }

        private void OnEnable()
        {
            if (didStart)
            {
                teamManager.Add(gameObject, this);
            }
        }

        private void OnDisable()
        {
            teamManager.Remove(gameObject, this);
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