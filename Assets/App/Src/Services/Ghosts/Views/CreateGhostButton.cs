using App.Services.Ghosts.Assembly;
using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Services.Ghosts.Views
{
    [RequireComponent(typeof(Collider2D))]
    public class CreateGhostButton : MonoBehaviour, IClickable
    {
        private GhostAssemblyMachineView _ghostsAssemblyMachineView;
        public void Construct(GhostAssemblyMachineView ghostsAssemblyMachineView) => _ghostsAssemblyMachineView = ghostsAssemblyMachineView;
        public void Click() => _ghostsAssemblyMachineView.TryCreate();
    }
}