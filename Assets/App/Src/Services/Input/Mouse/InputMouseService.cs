using App.Services._Base;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace App.Services.Input.Mouse
{
    //можно декомпозировать
    public class InputMouseService : IGameService, ITickable
    {
        private readonly PlayerInputService _playerInputService;
        private readonly InputMouseServiceConfig _config;
        private readonly Camera _camera;
        private Collider2D _lastHoveredCollider;
        private IDraggable _currentDraggable;
        private Vector3 _dragOffset;
        private Vector3 _startPosition;

        [Inject]
        public InputMouseService(
            PlayerInputService playerInputService,
            InputMouseServiceConfig config)
        {
            _config = config;
            _camera = Camera.main;
            _playerInputService = playerInputService;
            _playerInputService.PlayerInputActions.Player.Click.performed += TryClick;
            _playerInputService.PlayerInputActions.Player.Drag.performed += StartDrag;
            _playerInputService.PlayerInputActions.Player.Drag.canceled += EndDrag;
        }

        public void Tick()
        {
            TryHover();
            TryDrag();
        }

        private void StartDrag(InputAction.CallbackContext obj)
        {
            var mousePosition =
                _camera.ScreenToWorldPoint(_playerInputService.PlayerInputActions.Player.Hover.ReadValue<Vector2>());

            var candidate = Physics2D.OverlapPoint(
                mousePosition,
                _config.clickableLayerMask);

            if (!candidate)
                return;

            if (!candidate.TryGetComponent<IDraggable>(out var draggable))
                return;

            _startPosition = draggable.Transform.position;
            _dragOffset = draggable.Transform.position - mousePosition;
            _currentDraggable = draggable;
            _currentDraggable.StartDrag();
        }

        private void EndDrag(InputAction.CallbackContext obj)
        {
            if (_currentDraggable == null)
                return;
            
            _currentDraggable.StopDrag();
            _currentDraggable = null;
        }

        private void TryDrag()
        {
            if (_currentDraggable == null)
                return;

            var mousePosition =
                _camera.ScreenToWorldPoint(_playerInputService.PlayerInputActions.Player.Hover.ReadValue<Vector2>());

            _currentDraggable.Transform.position =
                new Vector3(mousePosition.x, mousePosition.y, _currentDraggable.Transform.position.z) + new Vector3(_dragOffset.x, _dragOffset.y, 0);
            
            _currentDraggable.OnDrag();
        }

        private void TryClick(InputAction.CallbackContext obj)
        {
            var mousePosition = _playerInputService.PlayerInputActions.Player.Hover.ReadValue<Vector2>();

            var candidate = Physics2D.OverlapPoint(
                _camera.ScreenToWorldPoint(mousePosition),
                _config.clickableLayerMask);

            if (!candidate)
                return;

            if (!candidate.TryGetComponent<IClickable>(out var clickable))
                return;

            if (_currentDraggable != null &&
                (_currentDraggable.Transform.position - _startPosition).sqrMagnitude >= _config.minDragDistanceSqrMagnitude)
                return;

            clickable.Click();
        }

        private void TryHover()
        {
            var mousePosition = _playerInputService.PlayerInputActions.Player.Hover.ReadValue<Vector2>();

            //если будут баги - надо завести слой для hoverables
            var hovered = Physics2D.OverlapPoint(
                _camera.ScreenToWorldPoint(mousePosition),
                _config.hoverableLayerMask);

            if (_lastHoveredCollider == hovered)
                return;

            if (_lastHoveredCollider && _lastHoveredCollider.TryGetComponent<IHoverable>(out var hoverable))
                hoverable.ExitHover();

            if (hovered && hovered.TryGetComponent<IHoverable>(out var newHoverable))
                newHoverable.EnterHover();

            _lastHoveredCollider = hovered;
        }
    }
}