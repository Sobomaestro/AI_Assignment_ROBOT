using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using System;
using UnityEngine.Rendering;

public enum EnemyState
{
    IdleState,
    WalkState,
    AlertState,
    CombatState
}

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    private ThirdPersonMovement player;
    EnemyController controller;
    private Vector3 playerPos;
    private Vector3 myPos;
    private Vector3 recentPos;
    private List<Node> updatePath;
    private Rigidbody rb;

    
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
        player = FindAnyObjectByType<ThirdPersonMovement>();

    }

    private void Start()
    {
        controller.InitializeController();
        updatePath = new List<Node>();
        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Node> path = new List<Node>();
        if (path.Count > 0)
        {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(Dijkstra(player.transform.position));
        }
    }
    private void Update()
    {
        playerPos = player.transform.position;
        float deltaDistance = Vector3.Distance(recentPos, playerPos);
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();
        // // Maybe update your statemachine here? ;)
        
        if (controller.moveBuffer.Count == 0 || deltaDistance > 3 )
        {
            if (controller.moveBuffer.Count > 0) controller.moveBuffer.Clear();
            controller.SetMoveBuffer(Dijkstra(player.transform.position));
        }
        
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    public class Node
    {
        public Vector2Int position;
        public Node parent = null;
    }
    
    #region Dijkstra
    List<Vector2Int> Dijkstra(Vector3 Lick)
    {
        PriorityQueue unvisited = new PriorityQueue();
        Dictionary<Vector2Int, Vector2Int> mapBoi = new Dictionary<Vector2Int, Vector2Int>();
        Dictionary<Vector2Int, float> mapDist = new Dictionary<Vector2Int, float>();
        List<Vector2Int> visited = new List<Vector2Int>();
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int goAL = controller.GetPosition(Lick);
        Vector2Int sTart;
        recentPos = player.transform.position;
        
        sTart = controller.GetPosition(transform.position);
        goAL = controller.GetPosition(player.transform.position);
        unvisited.Push(0, sTart);
        mapDist.Add(sTart, 0);
        Vector2Int current = sTart;
        while(unvisited.Count > 0)
        {
            current = unvisited.Pop();
            if (visited.Contains(current)) continue;
            foreach (Vector2Int neighbor in controller.GetNeighbors(current))
            {
                if (!controller.CanStep(current, neighbor)) continue;
                if (!unvisited.FindValue(neighbor))
                { unvisited.Push(Mathf.Infinity, neighbor); } 
                float distance = unvisited.PeekDistance();
                float deltaDistance = Vector2Int.Distance(current, neighbor);
                if (deltaDistance > distance) continue; 
                else
                {
                    if (mapBoi.ContainsKey(neighbor))
                    {
                        if (mapDist[neighbor] > deltaDistance + mapDist[current])
                        {
                            mapDist[neighbor] = deltaDistance + mapDist[current];
                            mapBoi[neighbor] = current;
                        }
                    }
                    else
                    {
                        mapBoi.TryAdd(neighbor, current);
                        mapDist.TryAdd(neighbor, distance);
                    }
                    unvisited.Push(deltaDistance, neighbor);
                }
            }
            visited.Add(current);
            if (current == goAL) break;
        }
        if (!visited.Contains(goAL)) return path;
        Vector2Int bigPathPosBoi = goAL;
        while (bigPathPosBoi != sTart)
        {
            path.Add(bigPathPosBoi);
            bigPathPosBoi = mapBoi[bigPathPosBoi];
        }
        path.Reverse();
        return path;
    }
    #endregion
    
    #region lavaflow
    // #region BFS
    // List<Vector2Int> _BFs(Vector3 Lick)
    // {
    //     Queue<Vector2Int> unVisited = new Queue<Vector2Int>();
    //     Dictionary<Vector2Int, Vector2Int> mapBoi = new Dictionary<Vector2Int, Vector2Int>();
    //     List<Vector2Int> visited = new List<Vector2Int>();
    //     List<Vector2Int> path = new List<Vector2Int>();
    //     Vector2Int goAL = controller.GetPosition(Lick);
    //     Vector2Int sTart;
    //     recentPos = player.transform.position;
    //     
    //     sTart = controller.GetPosition(transform.position);
    //     goAL = controller.GetPosition(player.transform.position);
    //     unVisited.Enqueue(sTart);
    //     Vector2Int current = sTart;
    //     while(unVisited.Count > 0)
    //     {
    //         current = unVisited.Dequeue();
    //         foreach (Vector2Int neighbor in controller.GetNeighbors(current))
    //         {
    //             if (visited.Contains(neighbor)) continue;
    //             if (!controller.CanStep(current, neighbor)) continue;
    //             visited.Add(neighbor);
    //             mapBoi[neighbor] = current;
    //             unVisited.Enqueue(neighbor);
    //         }
    //         
    //     }
    //
    //     if (!visited.Contains(goAL)) return path;
    //
    //     Vector2Int bigPathPosBoi = goAL;
    //     while (bigPathPosBoi != sTart)
    //     {
    //         path.Add(bigPathPosBoi);
    //         bigPathPosBoi = mapBoi[bigPathPosBoi];
    //     }
    //     path.Reverse();
    //     return path;
    // }
    // #endregion
    #endregion
    
}
