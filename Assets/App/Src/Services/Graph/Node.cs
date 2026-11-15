using UnityEngine;

namespace App.Services.Graph
{
    public class Node : MonoBehaviour
    {
        public Edge[] edges;
        public bool Visited { get; private set; }

        public void Visit() => Visited = true;

        [ContextMenu("ResetVisited")]
        public void ResetVisited()
        {
            if (!Visited)
                return;
            
            Visited = false;
            
            foreach (var edge in edges) 
                edge.neighbor.ResetVisited();
        }

        [ContextMenu("RecalculateDistances")]
        public void RecalculateDistances()
        {
            if (Visited)
                return;

            Visited = true;
            
            foreach (var edge in edges)
            {
                edge.RecalculateDistance(this);
                edge.neighbor.RecalculateDistances();
            }
        }

        private void OnDrawGizmosSelected()
        {
            foreach (var edge in edges)
            {
                Gizmos.DrawLine(transform.position, edge.neighbor.transform.position);
            }
        }
    }
}