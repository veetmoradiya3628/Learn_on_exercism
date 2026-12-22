public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        var stones = dominoes.ToList();
        if(stones.Count == 0) return true;
        
        var adj = new Dictionary<int, List<int>>();
        foreach(var (left, right) in stones) {
            if(!adj.ContainsKey(left)) adj[left]= new List<int>();
            if(!adj.ContainsKey(right)) adj[right] = new List<int>();

            adj[left].Add(right);
            adj[right].Add(left);
        }

        foreach (var neighbors in adj.Values)
        {
            if (neighbors.Count % 2 != 0)
            {
                return false;
            }
        }

        var visited = new HashSet<int>();
        var stack = new Stack<int>();

        int start = stones[0].Item1;
        stack.Push(start);
        visited.Add(start);

        while (stack.Count > 0)
        {
            int current = stack.Pop();
            foreach (int next in adj[current])
            {
                if (visited.Add(next))
                {
                    stack.Push(next);
                }
            }
        }

        return visited.Count == adj.Count;
    }
}