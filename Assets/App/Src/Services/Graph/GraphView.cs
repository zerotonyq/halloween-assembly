using UnityEngine;

namespace App.Services.Graph
{
    public class GraphView : MonoBehaviour
    {
        [field: SerializeField] public Node[] Nodes { get; private set; }
    }
}