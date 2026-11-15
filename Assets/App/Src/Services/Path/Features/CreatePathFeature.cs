using System.Collections.Generic;
using App.Core.Entities;
using App.Services.Graph;
using App.Services.Path.Views;
using UnityEngine;

namespace App.Services.Path.Features
{
    public class CreatePathFeature : IActivatable
    {
        private readonly PathTargetMarkerView _end;
        private readonly PathService _pathService;

        public CreatePathFeature(
            PathTargetMarkerView end,
            PathService pathService)
        {
            _end = end;
            _pathService = pathService;
        }

        public void UpdatePath(Vector3 position) =>
            _end.transform.position = _pathService.GetClosestPositionOnGraph(position);

        public void Activate() => _end.gameObject.SetActive(true);

        public void Deactivate() => _end.gameObject.SetActive(false);

        public Stack<Vector3> FindPath(Vector3 currentPosition) =>
            _pathService.FindPath(currentPosition, _end.transform.position);
    }
}