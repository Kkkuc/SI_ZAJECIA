using System.Globalization;
using System.Xml.Linq;

namespace zaj2_CLI;

internal abstract class XmlGraphLoader
{
    public static Graph LoadFromFile(string path)
    {
        var doc = XDocument.Load(path);
        var graph = new Graph();

        // Wczytanie NODE
        foreach (var n in doc.Descendants("NODE"))
        {
            if (!int.TryParse(n.Element("INDEX")?.Value, out int index))
            {
                Console.WriteLine("Błąd: brak lub niepoprawny INDEX w NODE");
                continue; // pomijamy węzeł
            }

            var node = new Node(n.Element("NAME")?.Value)
            {
                Index = index,
                Heuristic = double.Parse(n.Element("HEURISTICVALUE")?.Value ?? "0", CultureInfo.InvariantCulture)
            };

            graph.Nodes.Add(node);
        }

        // Inicjalizacja list sąsiedztwa
        for (var i = 0; i < graph.Nodes.Count; i++)
        {
            graph.AdjacencyList.Add([]);
        }

        // Start – węzeł typu START
        var startNode = doc.Descendants("NODE").FirstOrDefault(n => n.Element("TYPE")?.Value == "START");
        if (startNode != null)
            graph.StartIndex = int.Parse(startNode.Element("INDEX")?.Value ?? "1");
        
        var goalNode = doc.Descendants("NODE").FirstOrDefault(n => n.Element("TYPE")?.Value == "GOAL");
        if (goalNode != null)
            graph.EndIndex = int.Parse(goalNode.Element("INDEX")?.Value ?? "-1");

        // Wczytanie EDGE (STARTINDEX / ENDINDEX)
        foreach (var e in doc.Descendants("EDGE"))
        {
            if (!int.TryParse(e.Element("STARTINDEX")?.Value, out var from)) continue;
            if (!int.TryParse(e.Element("ENDINDEX")?.Value, out var to)) continue;
            if (!double.TryParse(
                    e.Element("COST")?.Value,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out var cost))
                continue;

            graph.AddEdge(from, to, cost);
        }

        return graph;
    }
}
