using App.Core.Features;
using UnityEngine;

namespace App.Services.Movement.Features
{
    public class MovementFeatureHandler : IFeatureHandler
    {
        private readonly Transform _transform;

        public MovementFeatureHandler(Transform transform) => _transform = transform;
        
        public void Move(Vector3 position) => _transform.position = position; 
    }
}