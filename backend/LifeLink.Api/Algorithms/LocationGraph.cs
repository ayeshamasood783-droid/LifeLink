
namespace LifeLink.Api.Algorithms;

public class LocationGraph
{
    public class Edge
    {
        public string Destination { get; set; } = "";
        public double Distance { get; set; }
    }

    private readonly Dictionary<string, List<Edge>> graph = new();

    public void AddLocation(string location)
    {
        if (!graph.ContainsKey(location))
            graph[location] = new List<Edge>();
    }

    public void AddConnection(
        string first,
        string second,
        double distance)
    {
        AddLocation(first);
        AddLocation(second);

        graph[first].Add(new Edge
        {
            Destination = second,
            Distance = distance
        });

        graph[second].Add(new Edge
        {
            Destination = first,
            Distance = distance
        });
    }

    public List<Edge> GetConnections(string location)
    {
        if (graph.ContainsKey(location))
            return graph[location];

        return new List<Edge>();
    }
}
