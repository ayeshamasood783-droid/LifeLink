
namespace LifeLink.Api.Algorithms;

public static class DijkstraAlgorithm
{
    public static Dictionary<string, double> FindShortestPaths(
        LocationGraph graph,
        string start)
    {
        Dictionary<string, double> distances = new();

        MinHeap<string> priorityQueue = new();

        distances[start] = 0;
        priorityQueue.Insert(start, 0);

        while (priorityQueue.Count > 0)
        {
            string current = priorityQueue.RemoveMin();

            double currentDistance = distances[current];

            foreach (var edge in graph.GetConnections(current))
            {
                double newDistance =
                    currentDistance + edge.Distance;

                if (!distances.ContainsKey(edge.Destination) ||
                    newDistance < distances[edge.Destination])
                {
                    distances[edge.Destination] = newDistance;

                    priorityQueue.Insert(
                        edge.Destination,
                        newDistance);
                }
            }
        }

        return distances;
    }
}
