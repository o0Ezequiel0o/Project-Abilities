using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zeke.TeamSystem
{
    public class TeamManager : MonoBehaviour
    {
        [Header("Spatial Grid"), Tooltip("Used to find closest enemies quickly.")]
        [SerializeField] private float gridCellSize = 10f;
        [SerializeField] private int gridThreshold = 32; // Below this count, a direct loop is faster than a grid

        [Header("Debug Gizmos")]
        [SerializeField] private bool drawGridGizmos = true;
        [SerializeField] private Teams gizmoTeamToDraw;

        private readonly Dictionary<GameObject, TeamIdentifier> entitiesWithTeam = new Dictionary<GameObject, TeamIdentifier>();
        private readonly Dictionary<Teams, List<TeamSpatialItem>> membersByTeam = new Dictionary<Teams, List<TeamSpatialItem>>();
        private readonly Dictionary<Teams, SpatialGrid2D<TeamSpatialItem>> gridsByTeam = new Dictionary<Teams, SpatialGrid2D<TeamSpatialItem>>();

        private readonly Teams[] teams = (Teams[])Enum.GetValues(typeof(Teams));
        private int currentRebuildTeamIndex;

        public readonly struct TeamSpatialItem : ISpatialItem
        {
            public readonly GameObject gameObject;
            public readonly Transform transform;

            public Transform Transform => transform;
            public bool IsValid => gameObject != null && gameObject.activeInHierarchy;

            public TeamSpatialItem(GameObject gameObject, Transform transform)
            {
                this.gameObject = gameObject;
                this.transform = transform;
            }
        }

        private readonly struct IgnoreSelfFilter : ISpatialFilter<TeamSpatialItem>
        {
            private readonly GameObject ignoreObj;

            public IgnoreSelfFilter(GameObject ignoreObj)
            {
                this.ignoreObj = ignoreObj;
            }

            public bool Matches(TeamSpatialItem item)
            {
                return item.gameObject != ignoreObj;
            }
        }

        private void Awake()
        {
            for (int i = 0; i < teams.Length; i++)
            {
                Teams team = teams[i];
                membersByTeam[team] = new List<TeamSpatialItem>(64);
                gridsByTeam[team] = new SpatialGrid2D<TeamSpatialItem>(gridCellSize);
            }
        }

        private void Update()
        {
            if (teams.Length == 0) return;

            Teams teamToRebuild = teams[currentRebuildTeamIndex];
            currentRebuildTeamIndex = (currentRebuildTeamIndex + 1) % teams.Length;

            List<TeamSpatialItem> members = membersByTeam[teamToRebuild];
            if (members.Count >= gridThreshold)
            {
                gridsByTeam[teamToRebuild].Rebuild(members);
            }
        }

        private static bool AreTeamsHostile(Teams sourceTeam, Teams candidateTeam)
        {
            return sourceTeam == Teams.IgnoreTeam || candidateTeam == Teams.IgnoreTeam || sourceTeam != candidateTeam;
        }

        public TeamIdentifier GetIdentifier(GameObject obj)
        {
            if (obj != null && entitiesWithTeam.TryGetValue(obj, out TeamIdentifier teamIdentifier))
            {
                return teamIdentifier;
            }

            return null;
        }

        public void Add(GameObject obj, TeamIdentifier identifier)
        {
            if (obj == null || identifier == null || entitiesWithTeam.ContainsKey(obj)) return;

            entitiesWithTeam.Add(obj, identifier);
            membersByTeam[identifier.Team].Add(new TeamSpatialItem(obj, obj.transform));
        }

        public void Remove(GameObject obj, TeamIdentifier identifier)
        {
            if (obj == null || !entitiesWithTeam.TryGetValue(obj, out TeamIdentifier stored)) return;

            entitiesWithTeam.Remove(obj);
            Teams teamToRemoveFrom = identifier != null ? identifier.Team : stored.Team;
            RemoveFromListSwapBack(membersByTeam[teamToRemoveFrom], obj);
        }

        private static void RemoveFromListSwapBack(List<TeamSpatialItem> list, GameObject obj)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].gameObject == obj)
                {
                    int lastIndex = list.Count - 1;
                    list[i] = list[lastIndex];
                    list.RemoveAt(lastIndex);
                    return;
                }
            }
        }

        public GameObject GetRandomEnemy(GameObject obj)
        {
            return GetRandomEnemy(GetTeam(obj), obj);
        }

        public GameObject GetRandomEnemy(Teams team, GameObject ignoreObj = null)
        {
            int totalCount = 0;

            for (int i = 0; i < teams.Length; i++)
            {
                Teams candidateTeam = teams[i];
                if (!AreTeamsHostile(team, candidateTeam)) continue;

                totalCount += membersByTeam[candidateTeam].Count;
            }

            if (totalCount == 0)
            {
                return null;
            }

            int startOffset = UnityEngine.Random.Range(0, totalCount);

            for (int step = 0; step < totalCount; step++)
            {
                int targetIndex = (startOffset + step) % totalCount;

                for (int i = 0; i < teams.Length; i++)
                {
                    Teams candidateTeam = teams[i];
                    if (!AreTeamsHostile(team, candidateTeam)) continue;

                    List<TeamSpatialItem> members = membersByTeam[candidateTeam];
                    if (targetIndex < members.Count)
                    {
                        TeamSpatialItem candidate = members[targetIndex];
                        if (candidate.IsValid && candidate.gameObject != ignoreObj)
                        {
                            return candidate.gameObject;
                        }

                        break;
                    }

                    targetIndex -= members.Count;
                }
            }

            return null;
        }
        public GameObject GetClosestEnemy(GameObject obj, float maxRange)
        {
            return GetClosestEnemy(obj.transform.position, GetTeam(obj), maxRange, obj);
        }

        public GameObject GetClosestEnemy(Vector2 position, Teams team, float maxRange, GameObject ignoreObj = null)
        {
            GameObject bestTarget = null;
            float bestDist = maxRange;
            float bestDistSqr = maxRange == float.MaxValue ? float.MaxValue : maxRange * maxRange;
            IgnoreSelfFilter filter = new IgnoreSelfFilter(ignoreObj);

            for (int i = 0; i < teams.Length; i++)
            {
                Teams candidateTeam = teams[i];
                if (!AreTeamsHostile(team, candidateTeam)) continue;

                List<TeamSpatialItem> members = membersByTeam[candidateTeam];
                if (members.Count == 0) continue;

                if (members.Count < gridThreshold)
                {
                    GameObject candidate = FindClosestLinear(members, position, bestDistSqr, ignoreObj, out float foundDistSqr);
                    if (candidate != null)
                    {
                        bestTarget = candidate;
                        bestDistSqr = foundDistSqr;
                        bestDist = Mathf.Sqrt(foundDistSqr);
                    }

                    continue;
                }

                bool found = bestDist == float.MaxValue
                    ? gridsByTeam[candidateTeam].TryFindClosest(position, filter, out TeamSpatialItem closest)
                    : gridsByTeam[candidateTeam].TryFindClosest(position, bestDist, filter, out closest);

                if (found)
                {
                    float distSqr = ((Vector2)closest.transform.position - position).sqrMagnitude;
                    if (distSqr <= bestDistSqr)
                    {
                        bestTarget = closest.gameObject;
                        bestDistSqr = distSqr;
                        bestDist = Mathf.Sqrt(distSqr);
                    }
                }
            }

            return bestTarget;
        }

        public GameObject GetClosestEnemy(GameObject obj)
        {
            return GetClosestEnemy(obj.transform.position, GetTeam(obj), obj);
        }

        public GameObject GetClosestEnemy(Vector2 position, Teams team, GameObject ignoreObj = null)
        {
            return GetClosestEnemy(position, team, float.MaxValue, ignoreObj);
        }

        private static GameObject FindClosestLinear(
            List<TeamSpatialItem> candidates,
            Vector2 position,
            float maxDistSqr,
            GameObject ignoreObj,
            out float bestDistSqr)
        {
            GameObject bestTarget = null;
            bestDistSqr = maxDistSqr;

            for (int i = 0; i < candidates.Count; i++)
            {
                TeamSpatialItem candidate = candidates[i];
                if (!candidate.IsValid || candidate.gameObject == ignoreObj) continue;

                float distSqr = ((Vector2)candidate.transform.position - position).sqrMagnitude;
                if (distSqr <= bestDistSqr)
                {
                    bestDistSqr = distSqr;
                    bestTarget = candidate.gameObject;
                }
            }

            return bestTarget;
        }

        public Teams GetTeam(GameObject obj)
        {
            if (obj != null && entitiesWithTeam.TryGetValue(obj, out TeamIdentifier identifier))
            {
                return identifier.Team;
            }

            return Teams.IgnoreTeam;
        }

        public bool IsEnemy(GameObject obj1, GameObject obj2)
        {
            if (obj1 == null || obj2 == null) return false;

            if (!entitiesWithTeam.TryGetValue(obj1, out TeamIdentifier id1) || !entitiesWithTeam.TryGetValue(obj2, out TeamIdentifier id2))
            {
                return false;
            }

            if (id1.Team == Teams.IgnoreTeam || id2.Team == Teams.IgnoreTeam)
            {
                return obj1 != obj2;
            }

            return id1.Team != id2.Team;
        }

        public bool IsEnemy(Teams team, GameObject obj1) => IsEnemy(obj1, team);

        public bool IsEnemy(GameObject obj1, Teams team)
        {
            if (obj1 == null || !entitiesWithTeam.TryGetValue(obj1, out TeamIdentifier id1))
            {
                return false;
            }

            if (id1.Team == Teams.IgnoreTeam || team == Teams.IgnoreTeam)
            {
                return true;
            }

            return id1.Team != team;
        }

        public bool IsAlly(GameObject obj1, GameObject obj2)
        {
            if (obj1 == null || obj2 == null) return false;

            if (entitiesWithTeam.TryGetValue(obj1, out TeamIdentifier sourceTeam) && entitiesWithTeam.TryGetValue(obj2, out TeamIdentifier receiverTeam))
            {
                if (sourceTeam.Team == Teams.IgnoreTeam || receiverTeam.Team == Teams.IgnoreTeam)
                {
                    return false;
                }

                return sourceTeam.Team == receiverTeam.Team;
            }

            return false;
        }

        public bool IsAlly(Teams team, GameObject obj1) => IsAlly(obj1, team);

        public bool IsAlly(GameObject obj1, Teams team)
        {
            if (obj1 == null || team == Teams.IgnoreTeam) return false;

            if (entitiesWithTeam.TryGetValue(obj1, out TeamIdentifier sourceTeam))
            {
                if (sourceTeam.Team == Teams.IgnoreTeam) return false;
                return sourceTeam.Team == team;
            }

            return false;
        }

        private void OnDrawGizmos()
        {
            if (!drawGridGizmos || gridsByTeam == null) return;

            if (gridsByTeam.TryGetValue(gizmoTeamToDraw, out SpatialGrid2D<TeamSpatialItem> grid))
            {
                grid.DrawGizmos(new Color(0f, 1f, 0.5f, 0.35f));
            }
        }
    }
}