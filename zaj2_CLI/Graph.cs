namespace zaj2_CLI;

internal class Graph
{
    public readonly List<Node> Nodes = [];
    public readonly List<List<(int destination, double cost)>> AdjacencyList = [];
    public int StartIndex = 0;
    public int EndIndex = -1;
    private bool _endAlgorithm;
    
    public void AddEdge(int source, int destination, double cost)
    {
        AdjacencyList[source].Add((destination, cost));
        //AdjacencyList[destination].Add(source);
    }
    
    private void DfsRec(bool[] visited, int nodeIndex, List<(int index, double cost)> res, double currentCost = 0)
    {
        //Console.WriteLine($"Node: {Nodes[nodeIndex].Index}");
        if (_endAlgorithm)
        {
            return;
        }
        
        visited[nodeIndex] = true;
        res.Add((nodeIndex, currentCost));
        if (nodeIndex == EndIndex)
        {
            _endAlgorithm = true;
            return;
        }

        foreach (var (neighbor, edgeCost) in AdjacencyList[nodeIndex])
        {
            if (!visited[neighbor])
            {
                DfsRec(visited, neighbor, res, currentCost + edgeCost);
            }
        }
    }
    
    public List<(int index, double cost)> Dfs(int start = -1)
    {
        if (start == -1)
        {
            start = StartIndex;
        }
        
        var visited = new bool[Nodes.Count];
        var res = new List<(int index, double cost)>();
        _endAlgorithm = false;
        DfsRec(visited, start, res);
        _endAlgorithm = false;
        return res;
    }
    
    public List<(int index, double cost)> Bfs(int start = -1)
    {
        if (start == -1)
        {
            start = StartIndex;
        }

        var visited = new bool[Nodes.Count];
        var parent = new int[Nodes.Count];
        var cost = new double[Nodes.Count];

        for (var i = 0; i < Nodes.Count; i++)
        {
            parent[i] = -1;
        }

        var queue = new Queue<int>();
        queue.Enqueue(start);
        visited[start] = true;
        cost[start] = 0;

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == EndIndex)
                break;

            foreach (var (neighbor, edgeCost) in AdjacencyList[current])
            {
                if (visited[neighbor])
                {
                    continue;
                }
                visited[neighbor] = true;
                parent[neighbor] = current;
                cost[neighbor] = cost[current] + edgeCost;

                queue.Enqueue(neighbor);
            }
        }
        
        var path = new List<(int index, double cost)>();

        if (!visited[EndIndex])
        {
            Console.WriteLine("Nie znaleziono konca");
            return path;
        }

        var node = EndIndex;
        while (node != -1)
        {
            path.Add((node, cost[node]));
            node = parent[node];
        }

        path.Reverse();
        return path;
    }
    
    public List<(int index, double cost)>? Dijkstra(int start = -1)
    {
        if (start == -1)
        {
            start = StartIndex;
        }
        
        var priorityQueue = new PriorityQueue<int, double>(); 
        var costs = new Dictionary<int, double>();
        var parent = new Dictionary<int, int>();

        foreach (var node in Nodes)
        {
            costs[node.Index] = double.PositiveInfinity;
        }

        costs[start] = 0;
        priorityQueue.Enqueue(start, 0);

        while (priorityQueue.Count > 0)
        {
            var current = priorityQueue.Dequeue();

            if (current == EndIndex)
                return ReconstructPathDijkstra(parent, costs, start, EndIndex);

            foreach (var (neighbor, cost) in AdjacencyList[current])
            {
                var newCost = costs[current] + cost;

                if (!(newCost < costs[neighbor]))
                {
                    continue;
                }
                costs[neighbor] = newCost;
                parent[neighbor] = current;
                priorityQueue.Enqueue(neighbor, newCost);
            }
        }

        return null;
    }
    
    private static List<(int index, double cost)> ReconstructPathDijkstra(
        Dictionary<int, int> parent,
        Dictionary<int, double> costs,
        int start,
        int goal)
    {
        var path = new List<(int, double)>();
        var current = goal;

        while (current != start)
        {
            path.Add((current, costs[current]));
            current = parent[current];
        }

        path.Add((start, costs[start]));
        path.Reverse();

        return path;
    }
    
    public List<(int index, double cost)>? BestFirstSearch(int start = -1)
    {
        if (start == -1)
            start = StartIndex;

        var priorityQueue = new PriorityQueue<int, double>(); 
        var visited = new bool[Nodes.Count];
        var parent = new Dictionary<int, int>();
        var cost = new Dictionary<int, double>();

        priorityQueue.Enqueue(start, Nodes[start].Heuristic);
        cost[start] = 0;

        while (priorityQueue.Count > 0)
        {
            var current = priorityQueue.Dequeue();

            if (visited[current])
                continue;

            visited[current] = true;

            if (current == EndIndex)
                return ReconstructPathDijkstra(parent, cost, start, EndIndex);

            foreach (var (neighbor, edgeCost) in AdjacencyList[current])
            {
                if (visited[neighbor])
                    continue;

                parent[neighbor] = current;
                cost[neighbor] = cost[current] + edgeCost;
                
                priorityQueue.Enqueue(neighbor, Nodes[neighbor].Heuristic);
            }
        }

        return null;
    }
    
    public List<(int index, double cost)>? HeuristicBfs(int start = -1)
    {
        if (start == -1)
            start = StartIndex;

        var priorityQueue = new PriorityQueue<int, double>(); // priorytet = h(n)
        var visited = new bool[Nodes.Count];
        var parent = new int[Nodes.Count];
        var cost = new double[Nodes.Count];

        for (var i = 0; i < Nodes.Count; i++)
            parent[i] = -1;

        priorityQueue.Enqueue(start, Nodes[start].Heuristic);
        visited[start] = true;
        cost[start] = 0;

        while (priorityQueue.Count > 0)
        {
            var current = priorityQueue.Dequeue();

            if (current == EndIndex)
                break;

            foreach (var (neighbor, edgeCost) in AdjacencyList[current])
            {
                if (visited[neighbor])
                    continue;

                visited[neighbor] = true;
                parent[neighbor] = current;
                cost[neighbor] = cost[current] + edgeCost;
                
                priorityQueue.Enqueue(neighbor, Nodes[neighbor].Heuristic);
            }
        }
        
        var path = new List<(int index, double cost)>();

        if (!visited[EndIndex])
        {
            Console.WriteLine("Nie znaleziono ścieżki");
            return path;
        }

        var node = EndIndex;
        while (node != -1)
        {
            path.Add((node, cost[node]));
            node = parent[node];
        }

        path.Reverse();
        return path;
    }

    public List<(int index, double cost)>? AStar(int start = -1)
    {
        if (start == -1)
            start = StartIndex;

        var priorityQueue = new PriorityQueue<int, double>(); // (node, priority = f(n))
        var gCost = new Dictionary<int, double>();
        var parent = new Dictionary<int, int>();

        foreach (var node in Nodes)
            gCost[node.Index] = double.PositiveInfinity;

        gCost[start] = 0;
        
        priorityQueue.Enqueue(start, Nodes[start].Heuristic);

        while (priorityQueue.Count > 0)
        {
            var current = priorityQueue.Dequeue();

            if (current == EndIndex)
                return ReconstructPathDijkstra(parent, gCost, start, EndIndex);

            foreach (var (neighbor, edgeCost) in AdjacencyList[current])
            {
                var tentativeG = gCost[current] + edgeCost;

                if (!(tentativeG < gCost[neighbor]))
                {
                    continue;
                }
                gCost[neighbor] = tentativeG;
                parent[neighbor] = current;

                var f = tentativeG + Nodes[neighbor].Heuristic;

                priorityQueue.Enqueue(neighbor, f);
            }
        }

        return null;
    }
}