using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Common.Features.Views
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class InteractionView : MonoBehaviour, IDraggable, IClickable
    {
        public Transform Transform => transform;
        public bool IsDragging { get; private set; }
        
        public void StartDrag()
        {
            IsDragging = true;
        }

        public void StopDrag()
        {
            IsDragging = false;
        }

        public void OnDrag()
        {
        }

        public void Click()
        {
         
        }
    }
}