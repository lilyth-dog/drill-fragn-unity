using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DrillFragn.Systems;

namespace DrillFragn.Agents
{
    public enum AgentState
    {
        Idle,
        Moving,
        Working,
        Sleeping
    }

    public class Agent : MonoBehaviour
    {
        public float moveSpeed = 2f;
        public AgentState state = AgentState.Idle;
        
        protected List<Vector2Int> path;
        protected Pathfinding pathfinding;

        protected virtual void Start()
        {
            // Find Pathfinding System (Assume Single Instance on GameManager)
            // In a real app, use Dependency Injection or Singleton
            pathfinding = new Pathfinding(FindObjectOfType<DrillFragn.World.MapManager>());
        }

        protected virtual void Update()
        {
            if (state == AgentState.Moving)
            {
                MoveAlongPath();
            }
        }

        public void MoveTo(Vector2Int target)
        {
            Vector2Int start = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
            path = pathfinding.FindPath(start, target);
            
            if (path != null && path.Count > 0)
            {
                state = AgentState.Moving;
            }
        }

        private void MoveAlongPath()
        {
            if (path == null || path.Count == 0)
            {
                state = AgentState.Idle;
                return;
            }

            Vector2Int nextNode = path[0];
            Vector3 targetPos = new Vector3(nextNode.x, nextNode.y, 0);
            
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                path.RemoveAt(0);
            }
        }
    }
}
