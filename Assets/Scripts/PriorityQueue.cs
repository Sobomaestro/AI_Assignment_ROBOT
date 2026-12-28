using System.Collections.Generic;
using UnityEngine;

public class PriorityQueue : MonoBehaviour
{

    public SortedList<Vector2Int, float> pq;

    public PriorityQueue()
    {
        this.pq = new SortedList<Vector2Int, float>();
    }

    public void Push(Vector2Int node, float distance)
    {
        pq.Add(node, distance);
    }

    public Vector2Int Pop()
    {
        Vector2Int ret = pq.Keys[0];
        pq.RemoveAt(0);
        return ret;
    }
    
    public Vector2Int Peek()
    {
        return pq.Keys[0];
    }
}
