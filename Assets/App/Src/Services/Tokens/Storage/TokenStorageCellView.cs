using App.Services.Input.Mouse;
using App.Services.Tokens.Entity;
using PrimeTween;
using UnityEngine;

namespace App.Services.Tokens.Storage
{
    public class TokenStorageCellView : MonoBehaviour, IHoverable, IDraggable
    {
        public Transform Transform => transform;
        public bool IsDragging { get; private set; }
        public TokenRuntime Token { get; private set; }
        [SerializeField] private BoxCollider2D boundBox;
        [SerializeField] private float highlightYOffset;
        [SerializeField] private float highlightTransitionTime;
        private float _startWidth;
        private TokenStorageView _storageView;
        private Tween _localMoveTween;


        public void Construct(TokenStorageView storageView)
        {
            _storageView = storageView;
            _startWidth = boundBox.size.x;
        }

        public void AttachToken(TokenRuntime token)
        {
            Token = token;
            Token.View.transform.SetParent(transform);
            Token.View.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        public TokenRuntime DetachToken()
        {
            var token = Token;
            Token.View.transform.SetParent(null);
            Token.View.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
            Token = null;
            return token;
        }

        public void AdjustSize(float overlapLength)
        {
            boundBox.size = new Vector2(_startWidth - overlapLength / transform.localScale.x, boundBox.size.y);
            boundBox.offset = new Vector2(-overlapLength / transform.localScale.x / 2f, 0f);
        }

        public void EnterHover() => _storageView.HighlightCell(this);

        public void ExitHover() => _storageView.CancelCellHighlight();

        public void StartDrag()
        {
            _storageView.StartDrag(this);
            IsDragging = true;
        }

        public void StopDrag()
        {
            _storageView.StopDrag();
            IsDragging = false;
        }

        public void OnDrag() => _storageView.OnDrag();

        public void MoveLocally(Vector2 destination)
        {
            _localMoveTween.Stop();
            _localMoveTween = Tween.LocalPosition(transform, destination, highlightTransitionTime);
        }

        public void LiftView(bool up) =>
            Token.View.MoveLocally(up ? Vector2.up * highlightYOffset : Vector2.zero, highlightTransitionTime);

        public void DisableCollider() => boundBox.enabled = false;
        public void EnableCollider() => boundBox.enabled = true;
    }
}