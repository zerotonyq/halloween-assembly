using UnityEngine;

namespace App.Services.Input.Mouse
{
    [CreateAssetMenu(fileName = nameof(InputMouseServiceConfig), menuName = "Configs/Services/" + nameof(InputMouseServiceConfig))]
    public class InputMouseServiceConfig : ScriptableObject
    {
        public LayerMask hoverableLayerMask;
        public LayerMask clickableLayerMask;
        public float minDragDistanceSqrMagnitude;
    }
}
