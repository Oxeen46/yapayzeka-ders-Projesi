using System.Collections.Generic;

public static class GoapPlanner
{
    class SearchNode
    {
        public WorldState state;
        public float cost;
        public GoapAction action;
        public SearchNode parent;
    }

    public static List<GoapAction> Plan(WorldState start, Fact goal, IReadOnlyList<GoapAction> actions)
    {
        var open = new List<SearchNode> { new SearchNode { state = start } };
        var closed = new HashSet<WorldState>();

        while (open.Count > 0)
        {
            // ÇALIŞ: en ucuz düğümü açma (Dijkstra)
            SearchNode current = TakeCheapest(open);
            if (current.state.Is(goal)) return BuildPlan(current);
            // ÇALIŞ: ziyaret edilen durumlar
            if (!closed.Add(current.state)) continue;

            foreach (GoapAction action in actions)
            {
                if (!action.CanRun(current.state)) continue;
                WorldState next = action.Apply(current.state);
                if (closed.Contains(next)) continue;
                open.Add(new SearchNode
                {
                    state = next,
                    // ÇALIŞ: toplam maliyet
                    cost = current.cost + action.TotalCost,
                    action = action,
                    parent = current
                });
            }
        }
        return null;
    }

    static SearchNode TakeCheapest(List<SearchNode> open)
    {
        int best = 0;
        for (int i = 1; i < open.Count; i++)
            if (open[i].cost < open[best].cost) best = i;
        SearchNode node = open[best];
        open.RemoveAt(best);
        return node;
    }

    static List<GoapAction> BuildPlan(SearchNode node)
    {
        var plan = new List<GoapAction>();
        for (; node.action != null; node = node.parent) plan.Add(node.action);
        // ÇALIŞ: planı geriye doğru kurma
        plan.Reverse();
        return plan;
    }
}
