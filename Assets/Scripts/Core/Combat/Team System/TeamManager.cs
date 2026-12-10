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
        private readonly Dictionary<Teams, List<TeamSpatialItem>> targeteables = new Dictionary<Teams, List<TeamSpatialItem>>();
        private readonly Dictionary<Teams, SpatialGrid2D<TeamSpatialItem>> grids = new Dictionary<Teams, SpatialGrid2D<TeamSpatialItem>>();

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
                targeteables[team] = new List<TeamSpatialItem>(64);
                grids[team] = new SpatialGrid2D<TeamSpatialItem>(gridCellSize);
            }
        }

        private void Update()
        {
            if (teams.Length == 0) return;

            Teams teamToRebuild = teams[currentRebuildTeamIndex];
            currentRebuildTeamIndex = (currentRebuildTeamIndex + 1) % teams.Length;

            List<TeamSpatialItem> enemies = targeteables[teamToRebuild];

            //TODO: Uncomment
            //if (enemies.Count >= gridThreshold)
            //{
            //    grids[teamToRebuild].Rebuild(enemies);
            //}

            grids[teamToRebuild].Rebuild(enemies); //delete this when i uncomment top
        }

        public void Add(GameObject obj, TeamIdentifier identifier)
        {
            if (entitiesWithTeam.ContainsKey(obj)) return;

            entitiesWithTeam.Add(obj, identifier);
            TeamSpatialItem item = new TeamSpatialItem(obj, obj.transform);

            for (int i = 0; i < teams.Length; i++)
            {
                Teams team = teams[i];

                if (identifier.Team == Teams.IgnoreTeam || team == Teams.IgnoreTeam || team != identifier.Team)
                {
                    targeteables[team].Add(item);
                }
            }
        }

        public void Remove(GameObject obj, TeamIdentifier identifier)
        {
            if (!entitiesWithTeam.Remove(obj)) return;

            for (int i = 0; i < teams.Length; i++)
            {
                Teams team = teams[i];
                if (identifier.Team == Teams.IgnoreTeam || team == Teams.IgnoreTeam || team != identifier.Team)
                {
                    RemoveFromListSwapBack(targeteables[team], obj);
                }
            }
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

        public void ChangeTeams(GameObject obj, GameObject targetObj)
        {
            ChangeTeams(obj, GetTeam(targetObj));
        }

        public void ChangeTeams(GameObject obj, Teams newTeam)
        {
            if (!entitiesWithTeam.TryGetValue(obj, out TeamIdentifier identifier)) return;
            if (identifier.Team == newTeam) return;

            Remove(obj, identifier);
            identifier.Team = newTeam;
            Add(obj, identifier);
        }

        public GameObject GetRandomEnemy(GameObject obj)
        {
            return GetRandomEnemy(GetTeam(obj), obj);
        }

        public GameObject GetRandomEnemy(Teams team, GameObject ignoreObj = null)
        {
            if (!targeteables.TryGetValue(team, out List<TeamSpatialItem> enemies) || enemies.Count == 0)
            {
                return null;
            }

            int count = enemies.Count;
            int startIndex = UnityEngine.Random.Range(0, count);

            for (int i = 0; i < count; i++)
            {
                TeamSpatialItem candidate = enemies[(startIndex + i) % count];
                if (candidate.IsValid && candidate.gameObject != ignoreObj)
                {
                    return candidate.gameObject;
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
            if (!targeteables.TryGetValue(team, out List<TeamSpatialItem> enemies) || enemies.Count == 0)
            {
                return null;
            }

            // Fast path: direct loop when there are very few targets (e.g., 1,000 enemies targeting 1 player) TODO: Uncomment
            //if (enemies.Count < gridThreshold)
            //{
            //    return FindClosestLinear(enemies, position, maxRange * maxRange, ignoreObj);
            //}

            // Spatial grid path: when there are many targets (e.g., player/turrets targeting 1,000 enemies)
            IgnoreSelfFilter filter = new IgnoreSelfFilter(ignoreObj);
            if (grids[team].TryFindClosest(position, maxRange, filter, out TeamSpatialItem closest))
            {
                return closest.gameObject;
            }

            return null;
        }

        public GameObject GetClosestEnemy(GameObject obj)
        {
            return GetClosestEnemy(obj.transform.position, GetTeam(obj), obj);
        }

        public GameObject GetClosestEnemy(Vector2 position, Teams team, GameObject ignoreObj = null)
        {
            if (!targeteables.TryGetValue(team, out List<TeamSpatialItem> enemies) || enemies.Count == 0)
            {
                return null;
            }

            if (enemies.Count < gridThreshold)
            {
                return FindClosestLinear(enemies, position, float.MaxValue, ignoreObj);
            }

            IgnoreSelfFilter filter = new IgnoreSelfFilter(ignoreObj);

            if (grids[team].TryFindClosest(position, filter, out TeamSpatialItem closest))
            {
                return closest.gameObject;
            }

            return null;
        }

        private static GameObject FindClosestLinear(List<TeamSpatialItem> candidates, Vector2 position, float maxDistSqr, GameObject ignoreObj)
        {
            GameObject bestTarget = null;
            float bestDistSqr = maxDistSqr;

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
            if (entitiesWithTeam.TryGetValue(obj, out TeamIdentifier identifier))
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
            if (!drawGridGizmos || grids == null) return;

            if (grids.TryGetValue(gizmoTeamToDraw, out SpatialGrid2D<TeamSpatialItem> grid))
            {
                grid.DrawGizmos(new Color(0f, 1f, 0.5f, 0.35f));
            }
        }
    }
}