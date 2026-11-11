using App.Services.Path.Views;
using UnityEngine;

namespace App.Services.Path.Features
{
    public class CreatePathFeature
    {
        private PathMarkerView _end;

        public CreatePathFeature(PathMarkerView end) => _end = end;

        public void UpdatePath(Vector3 position) => _end.transform.position = position;

        public void ResetPosition() => _end.transform.localPosition = Vector3.zero;

        public void AssignParent(Transform view) => _end.transform.SetParent(view);
    }
}