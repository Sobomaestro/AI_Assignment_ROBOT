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
            controller.SetMoveBuffer(_BFs((transform.position)));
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
            controller.SetMoveBuffer(_BFs(player.transform.position));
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
    
    List<Vector2Int> _BFs(Vector3 Lick)
    {
        Queue<Vector2Int> unVisited = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> mapBoi = new Dictionary<Vector2Int, Vector2Int>();
        List<Vector2Int> visited = new List<Vector2Int>();
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int goAL = controller.GetPosition(Lick);
        Vector2Int sTart;
        recentPos = player.transform.position;
        
        sTart = controller.GetPosition(transform.position);
        goAL = controller.GetPosition(player.transform.position);
        unVisited.Enqueue(sTart);
        Vector2Int current = sTart;
        while(unVisited.Count > 0)
        {
            current = unVisited.Dequeue();
            foreach (Vector2Int neighbor in controller.GetNeighbors(current))
            {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(current, neighbor)) continue;
                visited.Add(neighbor);
                mapBoi[neighbor] = current;
                unVisited.Enqueue(neighbor);
            }
            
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

    List<Vector2Int> Dijkstra(Vector3 Lick)
    {
        PriorityQueue unvisited = new PriorityQueue();
        Dictionary<Vector2Int, Vector2Int> mapBoi = new Dictionary<Vector2Int, Vector2Int>();
        List<Vector2Int> visited = new List<Vector2Int>();
        List<Vector2Int> path = new List<Vector2Int>();
        float[] distances = new float[5000];
        Vector2Int goAL = controller.GetPosition(Lick);
        Vector2Int sTart;
        recentPos = player.transform.position;
        
        sTart = controller.GetPosition(transform.position);
        goAL = controller.GetPosition(player.transform.position);
        unvisited.Push(sTart, 0);
        Vector2Int current = sTart;
        while(unvisited.Count > 0)
        {
            current = unvisited.Pop();
            foreach (Vector2Int neighbor in controller.GetNeighbors(current))
            {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(current, neighbor)) continue;
                
                unvisited.Push(neighbor, float.MaxValue);
                visited.Add(neighbor);
            }

            for (int i = unvisited.Count - 1; i >= 0; i--)
            {
                float distance = unvisited.PeekDistance();
                Vector2Int neighbor = unvisited.Pop();
                if (Vector2Int.Distance(current, neighbor) > distance)
                {
                    continue;
                }
            }
            
            foreach (Vector2Int neighbor in controller.GetNeighbors(current))
            {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(current, neighbor)) continue;
                visited.Add(neighbor);
                mapBoi[neighbor] = current;
                float distance = Vector2Int.Distance(current, neighbor);
                unvisited.Push(neighbor, distance);
            }
            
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
    

    // public List<Vector2Int> GetPath(Vector3 aGoal)
    // {
    //     List<Node> path = new List<Node>();
    //
    //     // In the beginning for your djikstra you might want a start and goal position in gridspace!
    //     // GetPosition will return a world pos converted to gridspace
    //     // (it will always return the closest tile to the position you gave)
    //
    //     Node start = new Node();
    //     start.position = controller.GetPosition(transform.position);
    //
    //
    //     Node goal = new Node();
    //     goal.position = controller.GetPosition(aGoal);
    //
    //
    //     // you can check if a point is even walkable
    //     if (!controller.IsWalkable(start.position) || !controller.IsWalkable(goal.position))
    //     {
    //         return path;
    //     }
    //
    //     // you can get the 8 neighbors of a tile
    //     List<Node> neighbors = controller.GetNeighbors(start.position);
    //
    //     // This current acts as a marker for where i currently am in the algorithm
    //     Node current = start;
    //
    //     for (int i = 0; i < neighbors.Count; i++)
    //     {
    //         // can step will see if you can actually walk to this tile FROM x to y
    //         // if the tile you want to walk to is too far away it won't work
    //         // CanStep will also do a IsWalkable check for you.
    //         if (controller.CanStep(current.position, neighbors[i].position))
    //         {
    //             current = neighbors[i];
    //             path.Add(current);
    //         }
    //     }
    //
    //     // The following code is just filling the path with more tiles going positive in x.
    //     // if at any point i reach a tile that i can't step on, i break the for loop.
    //     for (int i = 0; i < 100; i++)
    //     {
    //         if (controller.CanStep(current.position, current.position + new Vector2Int(1, 0)))
    //         {
    //             current.position = current.position + new Vector2Int(1, 0);
    //             path.Add(current);
    //         }
    //         else
    //         {
    //             break;
    //         }
    //     }
    //
    //     // You can also try to shoot at a position! like the player >:)
    //     // Adding multiple at the same time means that the enemy will
    //     // stop moving and shoot until it's shoot buffer is empty
    //
    //     // Remember! The shoot buffer is not part of the grid positions,
    //     // It only lives in world position.
    //     controller.AddShootBuffer(transform.position + new Vector3(10, 0, 0));
    //     controller.AddShootBuffer(transform.position + new Vector3(-10, 0, 0));
    //     controller.AddShootBuffer(transform.position + new Vector3(0, 0, 10));
    //     controller.AddShootBuffer(transform.position + new Vector3(0, 0, -10));
    //
    //     return path;
    // }
}
