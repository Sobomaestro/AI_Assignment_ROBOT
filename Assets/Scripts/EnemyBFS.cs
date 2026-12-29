using UnityEngine;

public class EnemyBFS : MonoBehaviour
{
    public class Node
    {
        public Node(int aX, int aY) { x = aX; y = aY; }
        public Node parent = null;
        public int x, y;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
