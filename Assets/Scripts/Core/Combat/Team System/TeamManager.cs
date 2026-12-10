using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.TeamSystem
{
    public class TeamManager : MonoBehaviour
    {
        [Header("Spatial Grid"), Tooltip("Used to find closest enemies quickly.")]
        [SerializeField] private float gridCellSize = 10f;
        [SerializeField] private float gridRebuildInterval = 0.1f;

        [Header("Debug Gizmos")]
        [SerializeField] private bool drawGridGizmos = true;

        private readonly Dictionary<GameObject, TeamIdentifier> entitiesWithTeam = new Dictionary<GameObject, TeamIdentifier>();
        private readonly List<TeamSpatialItem> gridItems = new List<TeamSpatialItem>();
        private readonly Dictionary<GameObject, int> gridItemIndices = new Dictionary<GameObject, int>();

        private SpatialGrid2D<TeamSpatialItem> grid;
        private float nextGridRebuildTime = 0f;

        public readonly struct TeamSpatialItem : ISpatialItem
        {
            public readonly GameObject gameObject;
            public readonly Transform transform;
            public readonly Teams team;

            public Transform Transform => transform;

            public bool IsValid => gameObject != null && gameObject.activeInHierarchy;

            public TeamSpatialItem(GameObject gameObject, Transform transform, Teams team)
            {
                this.gameObject = gameObject;
                this.transform = transform;
                this.team = team;
            }
        }

        public readonly struct EnemyFilter : ISpatialFilter<TeamSpatialItem>
        {
            private readonly Teams seekerTeam;
            private readonly bool seekerIsIgnoreTeam;
            private readonly GameObject ignoreObj;

            public EnemyFilter(Teams seekerTeam, GameObject ignoreObj = null)
            {
                this.seekerTeam = seekerTeam;
                seekerIsIgnoreTeam = seekerTeam == Teams.IgnoreTeam;
                this.ignoreObj = ignoreObj;
            }

            public bool Matches(TeamSpatialItem candidate)
            {
                if (candidate.gameObject == ignoreObj) return false;
                return seekerIsIgnoreTeam || candidate.team == Teams.IgnoreTeam || candidate.team != seekerTeam;
            }
        }

        private void Awake()
        {
            grid = new SpatialGrid2D<TeamSpatialItem>(gridCellSize);
        }

        private void Update()
        {
            if (Time.time >= nextGridRebuildTime)
            {
                nextGridRebuildTime = Time.time + gridRebuildInterval;
                grid.Rebuild(gridItems);
            }
        }

        public void Add(GameObject obj, TeamIdentifier identifier)
        {
            if (entitiesWithTeam.ContainsKey(obj)) return;

            entitiesWithTeam.Add(obj, identifier);
            gridItemIndices[obj] = gridItems.Count;
            gridItems.Add(new TeamSpatialItem(obj, obj.transform, identifier.Team));
        }

        public void Remove(GameObject obj, TeamIdentifier identifier)
        {
            entitiesWithTeam.Remove(obj);

            if (gridItemIndices.TryGetValue(obj, out int index))
            {
                int lastIndex = gridItems.Count - 1;
                if (index != lastIndex)
                {
                    TeamSpatialItem lastItem = gridItems[lastIndex];
                    gridItems[index] = lastItem;
                    gridItemIndices[lastItem.gameObject] = index;
                }

                gridItems.RemoveAt(lastIndex);
                gridItemIndices.Remove(obj);
            }
        }

        public void ChangeTeams(GameObject obj, GameObject targetObj)
        {
            ChangeTeams(obj, GetTeam(targetObj));
        }

        public void ChangeTeams(GameObject obj, Teams newTeam)
        {
            if (!obj.TryGetComponent(out TeamIdentifier identifier)) return;
            identifier.Team = newTeam;

            if (gridItemIndices.TryGetValue(obj, out int index))
            {
                TeamSpatialItem existing = gridItems[index];
                gridItems[index] = new TeamSpatialItem(existing.gameObject, existing.transform, newTeam);
            }
        }

        [Obsolete("Use " + nameof(GetClosestEnemy) + "instead")]
        public GameObject GetRandomEnemy(GameObject obj) => GetClosestEnemy(obj);

        public GameObject GetClosestEnemy(GameObject obj, float maxRange) => GetClosestEnemy(obj.transform.position, GetTeam(obj), maxRange, obj);

        public GameObject GetClosestEnemy(Vector2 position, Teams myTeam, float maxRange, GameObject ignoreObj = null)
        {
            EnemyFilter filter = new EnemyFilter(myTeam, ignoreObj);

            if (grid.TryFindClosest(position, maxRange, filter, out TeamSpatialItem closest))
            {
                return closest.gameObject;
            }

            return null;
        }

        public GameObject GetClosestEnemy(GameObject obj) => GetClosestEnemy(obj.transform.position, GetTeam(obj), obj);

        public GameObject GetClosestEnemy(Vector2 position, Teams myTeam, GameObject ignoreObj = null)
        {
            EnemyFilter filter = new EnemyFilter(myTeam, ignoreObj);

            if (grid.TryFindClosest(position, filter, out TeamSpatialItem closest))
            {
                return closest.gameObject;
            }

            return null;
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
            if (!drawGridGizmos || grid == null) return;
            grid.DrawGizmos(new Color(0f, 1f, 0.5f, 0.35f));
        }
    }
}