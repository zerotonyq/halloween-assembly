using System;
using UnityEngine;

namespace App.Services.Graph
{
    [Serializable]
    public class Edge
    {
        public Node neighbor;
        public float distance;

        public void RecalculateDistance(Node node) =>
            distance = Vector3.Distance(node.transform.position, neighbor.transform.position);
    }
}