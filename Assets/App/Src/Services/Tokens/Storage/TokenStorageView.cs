using System.Collections.Generic;
using App.Services.Tokens.Entity;
using UnityEngine;

namespace App.Services.Tokens.Storage
{
    public class TokenStorageView : MonoBehaviour
    {
        private List<TokenStorageCellView> _cells = new();
        [SerializeField] private RectTransform screenAnchor;
        [SerializeField] private Transform anchor;
        [SerializeField] private RectTransform leftSide;
        [SerializeField] private RectTransform rightSide;
        private float _width;
        private int _startSortingOrder = 100;
        private int _sortingOrderGap = 20;
        private TokenStorageCellView _currentCell;
        private Vector3 _startDragPosition;
        private TokenStorage _storage;

        public void Construct(TokenStorage storage)
        {
            _storage = storage;
            var cam = Camera.main!;
            anchor.transform.localPosition = cam.transform.InverseTransformPoint(screenAnchor.position);
            var leftLocalPoint = anchor.InverseTransformPoint(leftSide.position);
            var rightLocalPoint = anchor.InverseTransformPoint(rightSide.position);
            _width = Mathf.Abs(rightLocalPoint.x - leftLocalPoint.x);
        }

        public void AddCell(TokenStorageCellView cellView)
        {
            cellView.transform.SetParent(anchor);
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
            var start = anchor.InverseTransformPoint(anchor.transform.position -
                                                     Vector3.right * (_cells.Count - 1) * spacing / 2f);

            for (var i = 0; i < _cells.Count; i++)
            {
                _cells[i].MoveLocally(start + Vector3.right * spacing * i);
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
            
            var overlapLength = _cells[0].Token.View.Width - GetSpacing();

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

        public void OnDrag() =>
            _currentCell.Token.View.Scale(IsFarFromStartDragPoint() ? ScaleType.Scene : ScaleType.Inventory);

        private bool IsFarFromStartDragPoint() =>
            (_currentCell.transform.position - _startDragPosition).sqrMagnitude > 1;
    }
}