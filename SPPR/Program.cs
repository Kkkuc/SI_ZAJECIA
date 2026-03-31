namespace zaj2_CLI;

internal static class Program
{
    private static void Main()
    {
        var graph = XmlGraphLoader.LoadFromFile(@"D:\studia\semestr IV\SI\zaj2\cyclic5.xml");

        var dfsResult = graph.Dfs();
        var bfsResult = graph.Bfs();
        var dijkstraResult  = graph.Dijkstra();
        var bestFirstSearchResult = graph.BestFirstSearch();
        var heuristicBfsResult = graph.HeuristicBfs();
        var aStarResult = graph.AStar();

        
        Console.WriteLine("DFS odwiedzone węzły wg indeksów:");
        foreach (var item in dfsResult)
        {
            Console.WriteLine($"{item.index} ({graph.Nodes[item.index].Name}) cost: {item.cost}");
        }
        
        Console.WriteLine("BFS odwiedzone węzły wg indeksów:");
        foreach (var item in bfsResult)
        {
            Console.WriteLine($"{item.index} ({graph.Nodes[item.index].Name}) cost: {item.cost}");
        }
        
        Console.WriteLine("Dijkstra (Lowest Cost Search) odwiedzone węzły wg indeksów:");
        foreach (var item in dijkstraResult)
        {
            Console.WriteLine($"{item.index} ({graph.Nodes[item.index].Name}) cost: {item.cost}");
        }
        
        Console.WriteLine("Best First Search odwiedzone węzły wg indeksów:");
        foreach (var item in bestFirstSearchResult)
        {
            Console.WriteLine($"{item.index} ({graph.Nodes[item.index].Name}) cost: {item.cost}");
        }
        
        
        Console.WriteLine("Heuristic Depth Search odwiedzone węzły wg indeksów:");
        foreach (var item in heuristicBfsResult)
        {
            Console.WriteLine($"{item.index} ({graph.Nodes[item.index].Name}) cost: {item.cost}");
        }
        
        Console.WriteLine("A* odwiedzone węzły wg indeksów:");
        foreach (var item in aStarResult)
        {
            Console.WriteLine($"{item.index} ({graph.Nodes[item.index].Name}) cost: {item.cost}");
        }
    }
}