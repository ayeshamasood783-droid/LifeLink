
namespace LifeLink.Api.Algorithms;

public class MinHeap<T>
{
    private readonly List<(T Item, double Priority)> heap = new();

    public int Count => heap.Count;

    public void Insert(T item, double priority)
    {
        heap.Add((item, priority));

        int i = heap.Count - 1;

        while (i > 0)
        {
            int parent = (i - 1) / 2;

            if (heap[parent].Priority <= heap[i].Priority)
                break;

            Swap(parent, i);
            i = parent;
        }
    }

    public T RemoveMin()
    {
        if (heap.Count == 0)
            throw new InvalidOperationException("Heap is empty.");

        T result = heap[0].Item;

        heap[0] = heap[^1];
        heap.RemoveAt(heap.Count - 1);

        int i = 0;

        while (i < heap.Count)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int smallest = i;

            if (left < heap.Count &&
                heap[left].Priority < heap[smallest].Priority)
                smallest = left;

            if (right < heap.Count &&
                heap[right].Priority < heap[smallest].Priority)
                smallest = right;

            if (smallest == i)
                break;

            Swap(i, smallest);
            i = smallest;
        }

        return result;
    }

    private void Swap(int a, int b)
    {
        var temp = heap[a];
        heap[a] = heap[b];
        heap[b] = temp;
    }
}
