using App.Core.Features;
using UnityEngine;

namespace App.Services.Movement.Features
{
    public class TargetMovementFeature : IFeature
    {
        private readonly Transform _target;
        private Vector3 _position;
        public float speed = 3f;
        public bool Reached = true;
        public TargetMovementFeature(Transform target) => _target = target;

        public void SetPosition(Vector3 position)
        {
            _position = position;
            Reached =  false;
        }

        public void UpdateMovement()
        {
            if (Reached)
                return;
            
            _target.position = Vector3.MoveTowards(_target.position, _position, speed * Time.deltaTime);
            
            if(Vector3.Distance(_position, _target.position) <= 0.1f)
                Reached = true;
        }
    }
}