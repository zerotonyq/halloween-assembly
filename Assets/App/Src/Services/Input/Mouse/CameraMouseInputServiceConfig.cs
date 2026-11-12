using UnityEngine;

namespace App.Services.Input.Mouse
{
    [CreateAssetMenu(fileName = nameof(CameraMouseInputServiceConfig), menuName = "Configs/Services/" + nameof(CameraMouseInputServiceConfig))]
    public class CameraMouseInputServiceConfig : ScriptableObject
    {
        public float zoomSensitivity = 0.1f;
        public float moveSensitivity = 0.1f;
        public float minZoom = 0.1f;
        public float maxZoom = 0.1f;
        public float zoomDuration = 0.5f;
    }
}