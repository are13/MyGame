
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class AStarPathFinder
{

    private static int[,] dir = new int[4, 2] { { 0, -1 }, { 1, 0 }, { 0, 1 }, { -1, 0 } };
    private class Node
    {
        public Vector3Int pos;
        // public bool walkable;
        public int g, h;
        public int f => g + h;
        public Node parent;

        public Node(Vector3Int pos, Node par = null, bool walkable = true)
        {
            this.pos = pos;
            parent = par;
            // this.walkable = walkable;
        }
    }
    public static List<Vector3Int> find(Vector3Int start, Vector3Int target, Tilemap grounds, Tilemap obstacles)
    {
        if(start == target) return new List<Vector3Int>();
        if (!isValidCell(target, grounds, obstacles)) return null;

        Node s = new Node(start);
        Node e = new Node(target);

        var open = new PriorityQuene<Node>(100, Comparer<Node>.Create((a, b) => a.f - b.f));
        var closed = new HashSet<Vector3Int>();
        open.add(s);

        while (open.size() > 0)
        {

            var temp = open.pop();
            for (int i = 0; i < 4; i++)
            {
                Vector3Int next = new Vector3Int(temp.pos.x + dir[i, 0], temp.pos.y + dir[i, 1], temp.pos.z);

                if (next == target)
                {
                    e.parent = temp;
                    return RetracePath(s, e);
                }
                if (!closed.Contains(next) && !open.exists(n => n.pos == next) && isValidCell(next, grounds, obstacles))
                {
                    var n = new Node(next,temp);
                    n.h = getDistance(n,e);
                    n.g = temp.g + 1;
                    open.add(n);
                }
            }
            closed.Add(temp.pos);
        }
        return null;
    }

    private static List<Vector3Int> RetracePath(Node startNode, Node endNode)
    {
        List<Vector3Int> path = new List<Vector3Int>();
        Node currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode.pos);
            currentNode = currentNode.parent;
        }
        path.Add(currentNode.pos);
        path.Reverse();
        Console.WriteLine(path.Count);
        return path;
    }

    static bool isValidCell(Vector3Int pos, Tilemap grounds, Tilemap obstacles) => !obstacles.HasTile(pos) && grounds.HasTile(pos);
    static int getDistance(Node start, Node target) => Mathf.Abs(target.pos.x - start.pos.x) + Mathf.Abs(target.pos.y - start.pos.y);
}