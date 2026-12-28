using System.Collections.Generic;
using UnityEngine;

public class PriorityQueue : MonoBehaviour
{

    public SortedList<float, Vector2Int> pq;

    public int Count { get => pq.Count; }
    
    public PriorityQueue()
    {
        this.pq = new SortedList<float, Vector2Int>();
    }
    
    public void Push(Vector2Int node, float priority)
    {
        pq.Add(priority, node);
    }

    public Vector2Int Pop()
    {
        Vector2Int ret = pq.Values[0];
        pq.RemoveAt(0);
        return ret;
    }

    public float PeekDistance()
    {
        float ret = pq.Keys[0];
        return ret;
    }
    
    public Vector2Int Peek()
    {
        return pq.Values[0];
    }
}
