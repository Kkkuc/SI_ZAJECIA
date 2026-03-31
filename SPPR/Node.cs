namespace zaj2_CLI;

internal class Node(string? name)
{
    public int Index { get; set; }
    public string? Name { get; set; } = name;
    public double Heuristic { get; set; }
}