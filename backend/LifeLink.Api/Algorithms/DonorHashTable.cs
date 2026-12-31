
namespace LifeLink.Api.Algorithms;

public class DonorHashTable<T>
{
    private class Node
    {
        public string Key;
        public T Value;
        public Node? Next;

        public Node(string key, T value)
        {
            Key = key;
            Value = value;
        }
    }

    private Node?[] table;
    private int size;

    public DonorHashTable(int capacity = 16)
    {
        table = new Node[capacity];
        size = capacity;
    }

    private int GetIndex(string key)
    {
        int hash = 0;

        foreach (char c in key)
            hash = (hash * 31 + c) & 0x7fffffff;

        return hash % size;
    }

    public void Insert(string key, T value)
    {
        int index = GetIndex(key);

        Node? current = table[index];

        while (current != null)
        {
            if (current.Key == key)
            {
                current.Value = value;
                return;
            }

            current = current.Next;
        }

        Node newNode = new Node(key, value);
        newNode.Next = table[index];
        table[index] = newNode;
    }

    public bool Search(string key, out T value)
    {
        int index = GetIndex(key);

        Node? current = table[index];

        while (current != null)
        {
            if (current.Key == key)
            {
                value = current.Value;
                return true;
            }

            current = current.Next;
        }

        value = default!;
        return false;
    }
}
