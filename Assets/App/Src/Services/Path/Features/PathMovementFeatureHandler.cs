using System.Collections.Generic;
using App.Core.Features;
using App.Services.Graph;
using App.Services.Movement.Features;
using App.Services.Update;
using UnityEngine;

namespace App.Services.Path.Features
{
    public class PathMovementFeatureHandler : IFeatureHandler, IDependTickable
    {
        private readonly TargetMovementFeature _targetMovementFeature;
        private Stack<Vector3> _currentPath;
        private bool _pathChanged;

        public PathMovementFeatureHandler(TargetMovementFeature targetMovementFeature)
        {
            _targetMovementFeature = targetMovementFeature;
        }
        
        public void Tick()
        {
            if (_currentPath == null)
                return;

            if ((_targetMovementFeature.Reached || _pathChanged) && _currentPath.TryPop(out var position))
            {
                _targetMovementFeature.SetPosition(position);
                _pathChanged = false;   
            }
            
            _targetMovementFeature.UpdateMovement();
        }

        public void SetPath(Stack<Vector3> path)
        {
            var dub = new  Stack<Vector3>(path);
            while(dub.TryPop(out var position))
                Debug.Log(position);
            _currentPath = path;
            _pathChanged = true;
        }
    }
}