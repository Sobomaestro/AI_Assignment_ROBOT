using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PriorityQueue
{
    public SortedDictionary<float, List<Vector2Int>> pq;
    public int Count { get => pq.Count; }
    public PriorityQueue()
    {
        this.pq = new SortedDictionary<float, List<Vector2Int>>();
    }
    public void Push(float priority, Vector2Int node)
    {
        if (pq.ContainsKey(priority))
        {
            pq[priority].Add(node);
        }
        else
        {
            pq.Add(priority, new List<Vector2Int>());
            pq[priority].Add(node);
        }
    }
    public Vector2Int Pop()
    {
        Vector2Int ret;
        float p = Mathf.Infinity;
        foreach (float priority in pq.Keys)
        {
            if (priority < p)
            {
                p = priority;
            }
        }
        bool success = pq.TryGetValue(p, out List<Vector2Int> neighbors);
        if (neighbors.Count > 1 && success)
        {
            ret = neighbors[0];
            neighbors.RemoveAt(0);
        }
        else
        {
            ret = neighbors[0];
            pq.Remove(p);
        }
        if (!success) return default(Vector2Int);
        return ret;
    }

    public float PeekDistance()
    {
        float p =  Mathf.Infinity;
        foreach (float priority in pq.Keys)
        {
            if (priority < p)
            {
                p = priority;
            }
        }
        return p;
    }
    
    public Vector2Int Peek()
    {
        float p =  Mathf.Infinity;
        foreach (float priority in pq.Keys)
        {
            if (priority < p)
            {
                p = priority;
            }
        }
        Vector2Int ret = pq.TryGetValue(p, out List<Vector2Int> neighbors) ? neighbors[0] : new Vector2Int();
        return ret;
    }

    public bool FindValue(Vector2Int search)
    {
        foreach (float priority in pq.Keys)
        {
            if (pq[priority].Contains(search))
            {
                return true;
            }
        }
        return false;
    }
}