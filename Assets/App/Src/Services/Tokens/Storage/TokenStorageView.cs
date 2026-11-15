using System.Collections.Generic;
using App.Services.Tokens.Entity;
using UnityEngine;

namespace App.Services.Tokens.Storage
{
    public class TokenStorageView : MonoBehaviour
    {
        [SerializeField] private RectTransform screenAnchor;
        [SerializeField] private Transform anchor;
        [SerializeField] private RectTransform leftSide;
        [SerializeField] private RectTransform rightSide;
        [SerializeField] private float cellScale;
        
        private TokenStorage _storage;
        private readonly List<TokenStorageCellView> _cells = new();
        private TokenStorageCellView _currentCell;
        
        private readonly int _startSortingOrder = 100;
        private readonly int _sortingOrderGap = 20;
        private Vector3 _startDragPosition;
        private float _width;
        private float _startSize;
        private Camera _camera;

        public void Construct(TokenStorage storage)
        {
            _camera =  Camera.main!;
            _storage = storage;
            _startSize = _camera.orthographicSize; 
            _width = Mathf.Abs(anchor.transform.InverseTransformPoint(leftSide.transform.position).x - anchor.transform.InverseTransformPoint(rightSide.transform.position).x);
        }

        public void UpdateAnchor()
        {
            anchor.transform.localPosition = _camera.transform.InverseTransformPoint(screenAnchor.transform.position);
            anchor.transform.localScale = Vector3.one * (_camera.orthographicSize / _startSize);
        }

        public void AddCell(TokenStorageCellView cellView)
        {
            cellView.transform.SetParent(anchor);
            cellView.transform.localScale = Vector3.one * cellScale;
            cellView.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            _cells.Add(cellView);
            UpdateTransforms();
            UpdateCellColliders();
            UpdateSortingOrders();
        }

        public void TryRemoveCell(TokenStorageCellView cellView)
        {
            if (!cellView.Token.TryUse())
                return;
            
            _storage.RemoveToken(cellView);
            _cells.Remove(cellView);
            UpdateTransforms();
            UpdateCellColliders();
            UpdateSortingOrders();
        }
        
        public void UpdateTransforms()
        {
            if (_cells.Count == 0)
                return;

            var spacing = GetSpacing();
            var start = -Vector3.right * ((_cells.Count - 1) * spacing) / 2f;

            for (var i = 0; i < _cells.Count; i++)
            {
                _cells[i].MoveLocally(start + Vector3.right * (spacing * i));
                _cells[i].Token.View.SetSortingOrder(_startSortingOrder - i * _sortingOrderGap);
            }
        }

        private void UpdateSortingOrders()
        {
            if (_cells.Count == 0)
                return;
            
            for (var i = 0; i < _cells.Count; i++)
            {
                if (_currentCell == _cells[i])
                    continue;

                SetCellSortingOrder(_cells[i], -i);
            }
        }

        private void SetCellSortingOrder(TokenStorageCellView cell, int order) =>
            cell.Token.View.SetSortingOrder(_startSortingOrder + order * _sortingOrderGap);

        private void UpdateCellColliders()
        {
            if (_cells.Count == 0)
                return;
            
            var overlapLength = _cells[0].Token.View.Width * cellScale - GetSpacing();
            if (overlapLength < 0)
                overlapLength = 0;

            foreach (var t in _cells)
                t.AdjustSize(overlapLength);

            _cells[^1].AdjustSize(0);
        }

        private float GetSpacing() => _cells.Count == 0 ? 0 : _width / _cells.Count;

        public void CancelCellHighlight()
        {
            if (!_currentCell || _currentCell.IsDragging)
                return;

            SetCellSortingOrder(_currentCell, -_cells.IndexOf(_currentCell));
            _currentCell.LiftView(false);
            _currentCell = null;
        }

        public void HighlightCell(TokenStorageCellView view)
        {
            if (_currentCell && _currentCell.IsDragging)
                return;

            CancelCellHighlight();
            _currentCell = view;
            _currentCell.LiftView(true);
            SetCellSortingOrder(_currentCell, _cells.Count);
        }

        public void StartDrag(TokenStorageCellView view)
        {
            if (_currentCell != view)
                CancelCellHighlight();

            _currentCell = view;
            _currentCell.DisableCollider();
            _currentCell.LiftView(false);
            _startDragPosition = _currentCell.transform.position;
        }

        public void StopDrag()
        {
            if (!_currentCell)
                return;

            if (IsFarFromStartDragPoint()) 
                TryRemoveCell(_currentCell);
            
            _currentCell.Token?.View.Scale(ScaleType.Inventory);
            _currentCell.EnableCollider();
            UpdateTransforms();
            _currentCell = null;
        }

        public void OnDrag()
        {
            _currentCell.Token.View.Scale(IsFarFromStartDragPoint() ? ScaleType.Scene : ScaleType.Inventory);
            _currentCell.transform.localScale = (IsFarFromStartDragPoint() ? Vector3.one : Vector3.one * cellScale);
        }

        private bool IsFarFromStartDragPoint() =>
            (_currentCell.transform.position - _startDragPosition).sqrMagnitude > 1;
    }
}