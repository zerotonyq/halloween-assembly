using System.Collections.Generic;
using System.Linq;
using App.Services.Graph;
using UnityEngine;

namespace App.Services.Path
{
    public class PathFinder
    {
        private HashSet<Node> _used = new();
        private Node[] _nodes;
        private Stack<Vector3> _path = new();
        private Dictionary<Node, float> _distances;

        public void Setup(Node[] graph) => _nodes = graph;

        public Stack<Vector3> FindPath(Vector3 startPosition, Vector3 endPosition)
        {
            var start = GetClosestEdge(startPosition);
            var end = GetClosestEdge(endPosition);

            _used.Clear();
            _path.Clear();

            if (!start.a || !end.a)
                return _path;

            _distances = _nodes.ToDictionary(
                k => k, _ => float.MaxValue);

            var previous = new Dictionary<Node, Node>();

            // Стартуем сразу с двух концов ребра
            _distances[start.a] = start.t * start.weight;
            _distances[start.b] = (1f - start.t) * start.weight;

            for (int index = 0; index < _nodes.Length; index++)
            {
                Node current = null;

                foreach (var candidate in _nodes)
                {
                    if (!_used.Contains(candidate) &&
                        (!current || _distances[current] > _distances[candidate]))
                    {
                        current = candidate;
                    }
                }

                if (!current || Mathf.Approximately(_distances[current], float.MaxValue))
                    break;

                _used.Add(current);

                foreach (var edge in current.edges)
                {
                    float newDistance =
                        _distances[current] + edge.distance;

                    if (newDistance < _distances[edge.neighbor])
                    {
                        _distances[edge.neighbor] = newDistance;
                        previous[edge.neighbor] = current;
                    }
                }
            }

            // Выбираем лучший конец финишного ребра
            float costA = _distances[end.a] + end.t * end.weight;
            float costB = _distances[end.b] + (1f - end.t) * end.weight;

            Node last = costA <= costB ? end.a : end.b;
            float bestCost = Mathf.Min(costA, costB);

            // Если обе точки на одном ребре,
            // проверяем прямой путь между ними
            bool sameEdge =
                (start.a == end.a && start.b == end.b) ||
                (start.a == end.b && start.b == end.a);

            if (sameEdge)
            {
                float endT = start.a == end.a
                    ? end.t
                    : 1f - end.t;

                float directCost =
                    Mathf.Abs(start.t - endT) * start.weight;

                if (directCost <= bestCost)
                {
                    _path.Push(endPosition);
                    _path.Push(startPosition);
                    return _path;
                }
            }

            if (Mathf.Approximately(_distances[last], float.MaxValue))
                return _path;

            // Восстанавливаем путь
            _path.Push(endPosition);

            Node node = last;

            while (node)
            {
                _path.Push(node.transform.position);

                if (!previous.TryGetValue(node, out node))
                    break;
            }

            _path.Push(startPosition);

            return _path;
        }

        public Vector3 GetClosestPositionOnGraph(Vector3 position)
        {
            float minDistSqr = float.MaxValue;
            Vector3 closestPosition = Vector3.zero;

            foreach (var node in _nodes)
            {
                Vector3 a = node.transform.position;

                // Учитываем и саму ноду
                float nodeDistSqr = (position - a).sqrMagnitude;

                if (nodeDistSqr < minDistSqr)
                {
                    minDistSqr = nodeDistSqr;
                    closestPosition = a;
                }

                foreach (var edge in node.edges)
                {
                    if (!edge.neighbor)
                        continue;

                    Vector3 b = edge.neighbor.transform.position;

                    Vector3 point = GetClosestPointOnEdge(
                        position, a, b);

                    float distSqr = (position - point).sqrMagnitude;

                    if (distSqr >= minDistSqr)
                        continue;

                    minDistSqr = distSqr;
                    closestPosition = point;
                }
            }

            return closestPosition;
        }

        private (Node a, Node b, float t, float weight) GetClosestEdge(Vector3 position)
        {
            float minDistSqr = float.MaxValue;
            var result = (a: (Node)null, b: (Node)null,
                t: 0f, weight: 0f);

            foreach (var node in _nodes)
            {
                foreach (var edge in node.edges)
                {
                    if (!edge.neighbor)
                        continue;

                    var a = node.transform.position;
                    var ab = edge.neighbor.transform.position - a;

                    if (ab.sqrMagnitude < 0.000001f)
                        continue;

                    float t = Mathf.Clamp01(
                        Vector3.Dot(position - a, ab) / ab.sqrMagnitude);

                    var point = a + ab * t;
                    float dist = (position - point).sqrMagnitude;

                    if (dist >= minDistSqr)
                        continue;

                    minDistSqr = dist;
                    result = (node, edge.neighbor, t, edge.distance);
                }
            }

            return result;
        }

        private Vector3 GetClosestPointOnEdge(
            Vector3 position,
            Vector3 a,
            Vector3 b)
        {
            Vector3 ab = b - a;

            if (ab.sqrMagnitude < 0.000001f)
                return a;

            float t = Vector3.Dot(position - a, ab)
                      / ab.sqrMagnitude;

            t = Mathf.Clamp01(t);

            return a + ab * t;
        }

        private Stack<Vector3> DfsFind(Node current, Node target, Stack<Vector3> path, bool removeFirst = false)
        {
            path.Push(current.transform.position);

            if (removeFirst)
                path.Pop();

            _used.Add(current);

            if (current == target)
                return path;

            foreach (var edge in current.edges)
            {
                var next = edge.neighbor;

                if (_used.Contains(next))
                    continue;

                if (!Mathf.Approximately(
                        _distances[next] + edge.distance,
                        _distances[current]))
                    continue;

                return DfsFind(next, target, path);
            }

            path.Pop();
            return path;
        }

        private Node GetClosestNode(Vector3 position)
        {
            var minDistSqrMagnitude = float.MaxValue;
            Node closestCandidate = null;

            foreach (var node in _nodes)
            {
                if ((position - node.transform.position).sqrMagnitude > minDistSqrMagnitude)
                    continue;

                minDistSqrMagnitude = (position - node.transform.position).sqrMagnitude;

                closestCandidate = node;
            }

            return closestCandidate;
        }
    }
}