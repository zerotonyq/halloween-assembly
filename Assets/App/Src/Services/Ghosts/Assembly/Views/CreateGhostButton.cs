using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Services.Ghosts.Assembly.Views
{
    [RequireComponent(typeof(Collider2D))]
    public class CreateGhostButton : MonoBehaviour, IClickable
    {
        private GhostAssemblyView _ghostsAssemblyView;
        public void Construct(GhostAssemblyView ghostsAssemblyView) => _ghostsAssemblyView = ghostsAssemblyView;
        public void Click() => _ghostsAssemblyView.TryCreate();
    }
}