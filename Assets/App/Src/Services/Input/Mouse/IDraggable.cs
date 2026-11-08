using UnityEngine;

namespace App.Services.Input.Mouse
{
    public interface IDraggable
    {
        Transform Transform { get; }
        bool IsDragging { get; }

        void StartDrag();
        void StopDrag();
        void OnDrag();
    }
}