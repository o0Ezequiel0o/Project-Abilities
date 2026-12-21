using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using VContainer;
using Zeke.Graph;

public class MapSpawnpoint : Spawnpoint
{
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private float minDistanceFromPlayer = 5f;

    [Header("Performance")]
    [SerializeField] private float msFrameBudget = 1f;

    private readonly List<Node> avaibleNodes = new List<Node>(128);
    private readonly Stack<Node> blockedNodesNow = new Stack<Node>(128);
    private readonly List<Node> blockedNodesStored = new List<Node>(128);

    private Node selectedNode = null;

    private IPlayerProvider playerProvider;

    [Inject]
    public void Construct(IPlayerProvider playerProvider)
    {
        this.playerProvider = playerProvider;
    }

    private void Awake()
    {
        if (mapGenerator == null) return;

        if (mapGenerator.LootGenerated)
        {
            OnLootGenerated();
        }
        else
        {
            mapGenerator.OnLootGenerated += OnLootGenerated;
        }
    }

    private void OnLootGenerated()
    {
        mapGenerator.Graph.GetValidNodes(avaibleNodes);
    }

    protected override bool TryGetSpawnPositionImmediately(out Vector3 position, ContactFilter2D contactFilter)
    {
        bool validSpawn = false;
        position = Vector3.zero;

        float sqrMinDistance = minDistanceFromPlayer * minDistanceFromPlayer;

        while (!validSpawn)
        {
            if (avaibleNodes.Count == 0 && blockedNodesStored.Count > 0)
            {
                avaibleNodes.AddRange(blockedNodesStored);
                blockedNodesStored.Clear();
            }

            if (avaibleNodes.Count == 0)
            {
                avaibleNodes.AddRange(blockedNodesNow);
                blockedNodesStored.AddRange(blockedNodesNow);
                blockedNodesNow.Clear();

                return false;
            }

            int randomIndex = UnityEngine.Random.Range(0, avaibleNodes.Count);
            Node randomNode = avaibleNodes[randomIndex];

            validSpawn = !InPlayerRange(randomNode, sqrMinDistance);

            if (!validSpawn)
            {
                avaibleNodes[randomIndex] = avaibleNodes[^1];
                avaibleNodes.RemoveAt(avaibleNodes.Count - 1);
                blockedNodesNow.Push(randomNode);
            }
            else
            {
                selectedNode = randomNode;
            }
        }

        position = selectedNode.position;
        return true;
    }

    public override GameObject Spawn(GameObject prefab)
    {
        return Spawn(prefab);
    }

    public override GameObject Spawn(GameObject prefab, Transform parent)
    {
        if (selectedNode == null)
        {
            UnityEngine.Debug.LogWarning($"{nameof(selectedNode)} is null, node should have been assigned before calling spawn.", this);
        }

        return Spawn(prefab, selectedNode.position, Quaternion.identity, parent);
    }

    protected override void ProcessBlockState(Action<bool> onFinishedProcessing, ContactFilter2D contactFilter)
    {
        StartCoroutine(ProcessBlockStateRoutine(onFinishedProcessing, contactFilter));
    }

    private IEnumerator ProcessBlockStateRoutine(Action<bool> onFinishedProcessing, ContactFilter2D contactFilter)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        bool validSpawn = false;

        float sqrMinDistance = minDistanceFromPlayer * minDistanceFromPlayer;

        while (!validSpawn)
        {
            if (avaibleNodes.Count == 0 && blockedNodesStored.Count > 0)
            {
                avaibleNodes.AddRange(blockedNodesStored);
                blockedNodesStored.Clear();
            }

            if (avaibleNodes.Count == 0)
            {
                avaibleNodes.AddRange(blockedNodesNow);
                blockedNodesStored.AddRange(blockedNodesNow);
                blockedNodesNow.Clear();

                onFinishedProcessing?.Invoke(true);
                yield break;
            }

            int randomIndex = UnityEngine.Random.Range(0, avaibleNodes.Count);
            Node randomNode = avaibleNodes[randomIndex];

            validSpawn = !InPlayerRange(randomNode, sqrMinDistance);

            if (!validSpawn)
            {
                avaibleNodes[randomIndex] = avaibleNodes[^1];
                avaibleNodes.RemoveAt(avaibleNodes.Count - 1);
                blockedNodesNow.Push(randomNode);
            }
            else
            {
                selectedNode = randomNode;
            }

            if (stopwatch.Elapsed.TotalMilliseconds >= msFrameBudget)
            {
                yield return null;
                stopwatch.Restart();
                UnityEngine.Debug.LogWarning("mapSpawnpoint processing frame budget reached");
            }
        }

        stopwatch.Stop();
        onFinishedProcessing?.Invoke(false);
    }

    private bool InPlayerRange(Node node, float sqrMinDistance)
    {
        if (playerProvider.LocalPlayer == null) return false;
        return (node.position - (Vector2)playerProvider.LocalPlayer.transform.position).sqrMagnitude < sqrMinDistance;
    }
}