using System;
using App.Core.SceneContainer;
using App.Services._Base;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace App.Services.Input.Mouse
{
    public class CameraMouseInputService : IGameService, ILateTickable
    {
        public event Action ZoomUpdated;
        private readonly CinemachineCamera _camera;
        private readonly PlayerInputActions _inputActions;
        private readonly CameraMouseInputServiceConfig _config;
        private readonly Transform _cameraTarget;
        private float _targetZoom;
        private float _startZoom;
        private float _elapsed;


        [Inject]
        public CameraMouseInputService(
            PlayerInputService playerInputService,
            CameraMouseInputServiceConfig config,
            ISceneContainer sceneContainer)
        {
            _camera = sceneContainer.Camera;
            _inputActions = playerInputService.PlayerInputActions;
            _inputActions.Camera.Move.performed += OnCameraMoved;
            _config = config;
            _cameraTarget = sceneContainer.CameraTarget;
            _targetZoom = _config.maxZoom;
        }

        private void OnCameraMoved(InputAction.CallbackContext ctx)
        {
            var delta = ctx.ReadValue<Vector2>();

            var unitsPerPixel =
                _camera.Lens.OrthographicSize * 2f / Screen.height;

            delta *= unitsPerPixel * _config.moveSensitivity;

            _cameraTarget.position -= new Vector3(delta.x, delta.y, 0f);
        }

        public void LateTick()
        {
            var scroll = _inputActions.Camera.Zoom.ReadValue<float>();

            if (scroll != 0f)
            {
                _startZoom = _camera.Lens.OrthographicSize;
                _targetZoom -= scroll * _config.zoomSensitivity;

                _targetZoom = Mathf.Clamp(
                    _targetZoom,
                    _config.minZoom,
                    _config.maxZoom
                );

                _elapsed = 0f;
            }

            _elapsed += Time.deltaTime;

            _camera.Lens.OrthographicSize = EaseZoom();
            ZoomUpdated?.Invoke();
        }

        private float EaseZoom()
        {
            var t = Mathf.Clamp01(_elapsed / _config.zoomDuration);
            var x = 1f - t;
            var eased = 1f - x * x * x;

            return _startZoom + (_targetZoom - _startZoom) * eased;
        }
    }
}