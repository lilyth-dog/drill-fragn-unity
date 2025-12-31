using UnityEngine;
using System.Collections.Generic;
using DrillFragn.World;

namespace DrillFragn.Systems
{
    public class Node
    {
        public int x, y;
        public float g, h;
        public Node parent;
        public float f => g + h;

        public Node(int x, int y) { this.x = x; this.y = y; }
    }

    public class Pathfinding
    {
        private MapManager map;

        public Pathfinding(MapManager mapInstance)
        {
            this.map = mapInstance;
        }

        public List<Vector2Int> FindPath(Vector2Int start, Vector2Int end)
        {
            // Simple bound check (assuming MapManager has width/height)
            if (map.GetTile(end.x, end.y).type == TileType.Solid) return null;

            List<Node> openList = new List<Node>();
            HashSet<int> closedList = new HashSet<int>();

            Node startNode = new Node(start.x, start.y);
            openList.Add(startNode);

            int width = 64; // Should get from MapManager

            int iterations = 0;
            while (openList.Count > 0)
            {
                if (iterations++ > 1000) return null;

                openList.Sort((a, b) => a.f.CompareTo(b.f));
                Node current = openList[0];
                openList.RemoveAt(0);

                if (current.x == end.x && current.y == end.y)
                {
                    return ReconstructPath(current);
                }

                closedList.Add(current.y * width + current.x);

                foreach (var neighborPos in GetNeighbors(current))
                {
                    if (closedList.Contains(neighborPos.y * width + neighborPos.x)) continue;
                    if (map.GetTile(neighborPos.x, neighborPos.y).type == TileType.Solid) continue;

                    float moveCost = 1f;
                    // Check Ladder if implemented

                    float newG = current.g + moveCost;
                    Node neighbor = openList.Find(n => n.x == neighborPos.x && n.y == neighborPos.y);

                    if (neighbor == null)
                    {
                        neighbor = new Node(neighborPos.x, neighborPos.y);
                        openList.Add(neighbor);
                    }
                    else if (newG >= neighbor.g)
                    {
                        continue;
                    }

                    neighbor.parent = current;
                    neighbor.g = newG;
                    neighbor.h = Mathf.Abs(neighborPos.x - end.x) + Mathf.Abs(neighborPos.y - end.y);
                }
            }

            return null;
        }

        private List<Vector2Int> ReconstructPath(Node node)
        {
            List<Vector2Int> path = new List<Vector2Int>();
            while (node != null)
            {
                path.Add(new Vector2Int(node.x, node.y));
                node = node.parent;
            }
            path.Reverse();
            return path;
        }

        private List<Vector2Int> GetNeighbors(Node node)
        {
            var list = new List<Vector2Int>();
            list.Add(new Vector2Int(node.x, node.y + 1));
            list.Add(new Vector2Int(node.x, node.y - 1));
            list.Add(new Vector2Int(node.x + 1, node.y));
            list.Add(new Vector2Int(node.x - 1, node.y));
            return list;
        }
    }
}
