using System.Collections.Generic;
using UnityEngine;

public class FlockGrid
{
    readonly Dictionary<Vector2Int, List<Vehicle>> cells = new();
    readonly List<Vehicle> all = new();
    readonly float cellSize;

    public bool useGrid = true;

    public FlockGrid(float cellSize)
    {
        this.cellSize = cellSize;
    }

    public void Rebuild(IEnumerable<Butterfly> butterflies)
    {
        foreach (List<Vehicle> cell in cells.Values) cell.Clear();
        all.Clear();
        foreach (Butterfly b in butterflies)
        {
            // ÇALIŞ: kelebeği ızgara hücresine yerleştirme
            Vector2Int key = CellOf(b.transform.position);
            if (!cells.TryGetValue(key, out List<Vehicle> cell)) cells[key] = cell = new List<Vehicle>();
            cell.Add(b.Vehicle);
            all.Add(b.Vehicle);
        }
    }

    public void FindNeighbours(Vehicle self, float radius, List<Vehicle> result)
    {
        result.Clear();
        if (!useGrid)
        {
            AddClose(self, all, radius, result);
            return;
        }

        Vector2Int center = CellOf(self.transform.position);
        // ÇALIŞ: komşu 9 hücreyi tarama
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                if (cells.TryGetValue(center + new Vector2Int(x, y), out List<Vehicle> cell))
                    AddClose(self, cell, radius, result);
    }

    static void AddClose(Vehicle self, List<Vehicle> candidates, float radius, List<Vehicle> result)
    {
        foreach (Vehicle other in candidates)
        {
            if (other == self) continue;
            Vector3 offset = SteeringBehaviors.Flat(other.transform.position - self.transform.position);
            if (offset.sqrMagnitude <= radius * radius) result.Add(other);
        }
    }

    Vector2Int CellOf(Vector3 position)
    {
        // ÇALIŞ: konumdan hücre bulma
        return new Vector2Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.z / cellSize));
    }
}
