using App.Core.Entities;
using App.Services.Path.Views;
using UnityEngine;

namespace App.Services.Path.Features
{
    public class CreatePathFeature : IActivatable 
    {
        private PathMarkerView _end;
        private readonly PathService _pathService;

        public CreatePathFeature(PathMarkerView end, PathService pathService)
        {
            _end = end;
            _pathService = pathService;
        }

        public void UpdatePath(Vector3 position) => _end.transform.position = _pathService.GetClosestPoint(position);

        public void ResetPosition() => _end.transform.localPosition = Vector3.zero;

        public void AssignParent(Transform view) => _end.transform.SetParent(view);
        
        public void Activate() => _end.gameObject.SetActive(true);

        public void Deactivate() => _end.gameObject.SetActive(false);
    }
}