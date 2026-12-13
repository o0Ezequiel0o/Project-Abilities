using System.Collections.Generic;
using UnityEngine;

public interface ISpatialItem
{
    Transform Transform { get; }
    bool IsValid { get; }
}

public interface ISpatialFilter<T>
{
    bool Matches(T item);
}

public readonly struct PassAllFilter<T> : ISpatialFilter<T>
{
    public bool Matches(T item) => true;
}

public class SpatialGrid2D<T> where T : ISpatialItem
{
    private readonly float cellSize;
    private readonly Dictionary<Vector2Int, List<T>> cells = new();
    private readonly Stack<List<T>> listPool = new();

    private Vector2Int minCell;
    private Vector2Int maxCell;
    private bool hasItems;

    public SpatialGrid2D(float cellSize)
    {
        this.cellSize = cellSize;
    }

    public Vector2Int WorldToCell(Vector2 pos)
    {
        return new Vector2Int(Mathf.FloorToInt(pos.x / cellSize), Mathf.FloorToInt(pos.y / cellSize));
    }

    public void Rebuild(IReadOnlyList<T> items)
    {
        foreach (List<T> list in cells.Values)
        {
            list.Clear();
            listPool.Push(list);
        }

        cells.Clear();

        hasItems = false;
        minCell = new Vector2Int(int.MaxValue, int.MaxValue);
        maxCell = new Vector2Int(int.MinValue, int.MinValue);

        for (int i = items.Count - 1; i >= 0; i--)
        {
            T item = items[i];

            if (!item.IsValid) continue;

            Vector2Int cell = WorldToCell(item.Transform.position);

            if (!cells.TryGetValue(cell, out List<T> list))
            {
                list = listPool.Count > 0 ? listPool.Pop() : new List<T>(8);
                cells[cell] = list;
            }
            list.Add(item);

            hasItems = true;

            if (minCell.x > cell.x) minCell.x = cell.x;
            if (minCell.y > cell.y) minCell.y = cell.y;
            if (cell.x > maxCell.x) maxCell.x = cell.x;
            if (cell.y > maxCell.y) maxCell.y = cell.y;
        }
    }

    public bool TryFindClosest<TFilter>(Vector2 position, TFilter filter, out T closest) where TFilter : struct, ISpatialFilter<T>
    {
        closest = default;
        if (!hasItems) return false;

        Vector2Int center = WorldToCell(position);

        int maxRingX = Mathf.Max(Mathf.Abs(center.x - minCell.x), Mathf.Abs(maxCell.x - center.x));
        int maxRingY = Mathf.Max(Mathf.Abs(center.y - minCell.y), Mathf.Abs(maxCell.y - center.y));
        int maxRingRadius = Mathf.Max(maxRingX, maxRingY);

        return TryFindClosestInternal(center, maxRingRadius, position, float.MaxValue, filter, out closest);
    }

    public bool TryFindClosest<TFilter>(Vector2 position, float maxRange, TFilter filter, out T closest) where TFilter : struct, ISpatialFilter<T>
    {
        closest = default;
        if (!hasItems) return false;

        Vector2Int center = WorldToCell(position);
        int maxRingRadius = Mathf.CeilToInt(maxRange / cellSize);

        return TryFindClosestInternal(center, maxRingRadius, position, maxRange * maxRange, filter, out closest);
    }

    private bool TryFindClosestInternal<TFilter>(Vector2Int center, int maxRingRadius, Vector2 position, float initialBestDistSqr, TFilter filter, out T closest) where TFilter : struct, ISpatialFilter<T>
    {
        closest = default;
        bool found = false;

        float bestDistSqr = initialBestDistSqr;

        for (int r = 0; maxRingRadius >= r; r++)
        {
            if (found)
            {
                float minPossibleDist = (r - 1) * cellSize;
                if (minPossibleDist * minPossibleDist > bestDistSqr)
                {
                    return true;
                }
            }

            for (int x = -r; r >= x; x++)
            {
                for (int y = -r; r >= y; y++)
                {
                    if (r > Mathf.Abs(x) && r > Mathf.Abs(y)) continue;

                    Vector2Int checkCell = new Vector2Int(center.x + x, center.y + y);

                    if (!cells.TryGetValue(checkCell, out List<T> candidates)) continue;

                    for (int i = 0; candidates.Count > i; i++)
                    {
                        T candidate = candidates[i];

                        if (!candidate.IsValid || !filter.Matches(candidate)) continue;

                        float distSqr = ((Vector2)candidate.Transform.position - position).sqrMagnitude;

                        if (bestDistSqr >= distSqr)
                        {
                            bestDistSqr = distSqr;
                            closest = candidate;
                            found = true;
                        }
                    }
                }
            }
        }

        return found;
    }

    public void DrawGizmos(Color color)
    {
        Gizmos.color = color;
        Vector3 boxSize = new Vector3(cellSize, cellSize, 0.1f);

        foreach (KeyValuePair<Vector2Int, List<T>> kvp in cells)
        {
            if (kvp.Value.Count == 0) continue;

            Vector3 cellCenter = new Vector3(
                (kvp.Key.x + 0.5f) * cellSize,
                (kvp.Key.y + 0.5f) * cellSize,
                0f
            );

            Gizmos.DrawWireCube(cellCenter, boxSize);
        }
    }
}