using System;
using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Common.Features.Views
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class InteractionView : MonoBehaviour, IDraggable, IClickable
    {
        public Transform Transform => transform;
        public bool IsDragging { get; private set; }
        public event Action<Vector3> Dragged;
        public event Action StopDragged;

        public void StartDrag()
        {
            IsDragging = true;
        }

        public void StopDrag()
        {
            IsDragging = false;
            StopDragged?.Invoke();
            Transform.localPosition = Vector3.zero;
        }

        public void OnDrag() => Dragged?.Invoke(Transform.position);

        public void Click()
        {
         
        }
    }
}