using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Services.Path.Views
{
    public class PathMarkerView : MonoBehaviour, IDraggable
    {
        public Transform Transform  =>  transform;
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

        public void Reset() => transform.localPosition = Vector3.zero;
    }
}