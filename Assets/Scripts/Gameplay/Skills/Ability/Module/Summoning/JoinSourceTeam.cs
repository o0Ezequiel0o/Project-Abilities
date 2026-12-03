using UnityEngine;
using VContainer;
using Zeke.TeamSystem;

namespace Zeke.Abilities.Modules.Summoning
{
    public class JoinSourceTeam : SummonModule
    {
        private readonly JoinSourceTeamData data;
        
        private TeamManager teamManager;

        public JoinSourceTeam(JoinSourceTeamData data)
        {
            this.data = data;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void OnSummonSpawn(GameObject summon, GameObject source)
        {
            teamManager.ChangeTeams(summon, source);
        }

        public override void OnDestroy(GameObject summon, GameObject source) { }
    }
}