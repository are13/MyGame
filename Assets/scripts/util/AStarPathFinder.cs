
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
        // Debug.Log($"Start: {start} (Grounds: {grounds.HasTile(start)}, Obstacles: {obstacles.HasTile(start)})");
        // Debug.Log($"Target: {target} (Grounds: {grounds.HasTile(target)}, Obstacles: {obstacles.HasTile(target)})");
        //******changed******* 起点与终点同格时直接返回空路径（调用方靠空路径判断已到达），否则会白跑一遍搜索并返回 null
        if (start == target) return new List<Vector3Int>();
        if (!isValidCell(target, grounds, obstacles)) return null;


        Node s = new Node(start);
        Node e = new Node(target);

        var open = new PriorityQuene<Node>(100, Comparer<Node>.Create((a, b) => a.f - b.f));
        var closed = new HashSet<Vector3Int>();
        //******changed******* 记录每格当前已知的最小 g，用来判断新路径是否更短（原来一旦入过队就不再更新，可能返回非最短路）
        var bestG = new Dictionary<Vector3Int, int>();
        bestG[start] = 0;
        open.add(s);

        while (open.size() > 0)
        {

            var temp = open.pop();
            //******changed******* 跳过已关闭的格子，以及 g 已被更短路径取代的过期节点（同一格可能多次入队，出队时惰性删除）
            if (closed.Contains(temp.pos) || temp.g > bestG[temp.pos]) continue;
            for (int i = 0; i < 4; i++)
            {
                Vector3Int next = new Vector3Int(temp.pos.x + dir[i, 0], temp.pos.y + dir[i, 1], temp.pos.z);

                if (next == target)
                {
                    e.parent = temp;
                    return RetracePath(s, e);
                }
                if (!closed.Contains(next) && isValidCell(next, grounds, obstacles))
                {
                    //******changed******* 原条件是 !open.exists(...)：已在 open 里的格子即使发现更短的 g 也被丢弃；改为"算出更短的 g 才更新并重新入队"
                    int ng = temp.g + 1;
                    if (!bestG.TryGetValue(next, out int oldG) || ng < oldG)
                    {
                        var n = new Node(next, temp);
                        n.h = getDistance(n, e);
                        //******changed******* 原来没有给 g 赋值（恒为 0），f 退化成 h、搜索变成纯贪心，这里补上一步的代价
                        n.g = ng;
                        bestG[next] = ng;
                        open.add(n);
                    }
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

    public static bool isValidCell(Vector3Int pos, Tilemap grounds, Tilemap obstacles) => !obstacles.HasTile(pos) && grounds.HasTile(pos);
    //******changed******* 曼哈顿距离应为 |dx| + |dy|，原来写成减号，|dy|>|dx| 时会算出负的 h
    static int getDistance(Node start, Node target) => Mathf.Abs(target.pos.x - start.pos.x) + Mathf.Abs(target.pos.y - start.pos.y);
}