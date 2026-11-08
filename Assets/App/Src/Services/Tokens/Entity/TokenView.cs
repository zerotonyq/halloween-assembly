using System;
using System.Linq;
using App.Common;
using App.Services.Ghosts.Assembly.Views;
using App.Services.Input.Mouse;
using PrimeTween;
using UnityEngine;

namespace App.Services.Tokens.Entity
{
    public class TokenView : MonoBehaviour, IClickable
    {
        public event Action Clicked;

        [SerializeField] private Transform gfx;
        [SerializeField] private SpriteRenderer partType;
        [SerializeField] private SpriteRenderer ghostType;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Collider2D coll;
        [SerializeField] private float sceneScale = 1f;
        [SerializeField] private float inventoryScale = 1f;
        [SerializeField] private SpriteRenderer mainSpriteRenderer;
        [SerializeField] private SpriteContainer sprites;
        private Tween _localMoveTween;
        private Tween _floatTween;
        private Vector3 _startPosition;
        private LayerMask _interactLayerMask;
        public float Width { get; private set; }


        public void Construct(Sprite partTypeSprite, Sprite ghostTypeSprite, LayerMask interactLayerMask)
        {
            partType.sprite = partTypeSprite;
            ghostType.sprite = ghostTypeSprite;
            _interactLayerMask = interactLayerMask;
            Width = mainSpriteRenderer.bounds.size.x;
        }

        public void Click()
        {
            Clicked?.Invoke();
            Debug.Log("Clicked");
        }

        public void Activate() => gameObject.SetActive(true);


        public void Deactivate()
        {
            StopFloating();
            DisablePhysics();
            gameObject.SetActive(false);
        }

        public void MakeStored()
        {
            Scale(ScaleType.Inventory);
            sprites.SetSortingLayer(Constants.InventorySortingLayerId);
            DisablePhysics();
            DisableCollider();
        }

        public void PlaceToScene(Vector2? position)
        {
            _localMoveTween.Stop();
            if (position != null)
                transform.position = position.Value;

            sprites.SetSortingLayer(Constants.InteractablesSortingLayerId);
            Scale(ScaleType.Scene);
            StartFloating();
            EnablePhysics();
            EnableCollider();
        }

        private void EnableCollider() => coll.enabled = true;
        private void DisableCollider() => coll.enabled = false;

        public void SetSortingOrder(int sortingOrder) => sprites.SetSortingOrder(sortingOrder);


        private void StartFloating()
        {
            StopFloating();

            _startPosition = gfx.localPosition;
            _floatTween = Tween.LocalPositionY(
                target: gfx,
                endValue: _startPosition.y + 0.1f,
                duration: 1f,
                ease: Ease.InOutSine,
                cycles: -1,
                cycleMode: CycleMode.Yoyo);
        }

        private void StopFloating()
        {
            _floatTween.Stop();

            if (gfx)
                gfx.localPosition = _startPosition;
        }

        private void EnablePhysics() => rb.bodyType = RigidbodyType2D.Dynamic;


        private void DisablePhysics()
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = 0;
            rb.bodyType = RigidbodyType2D.Static;
        }

        public void Scale(ScaleType type)
        {
            switch (type)
            {
                case ScaleType.Scene:
                    transform.localScale = Vector3.one * sceneScale;
                    break;
                case ScaleType.Inventory:
                    transform.localScale = Vector3.one * inventoryScale;
                    break;
            }

            Width = mainSpriteRenderer.bounds.size.x;
        }

        public void MoveLocally(Vector2 destination, float time)
        {
            _localMoveTween.Stop();
            _localMoveTween = Tween.LocalPosition(transform, destination, time);
        }

        public TokenConsumePlace TryFindConsumePlace()
        {
            var candidate = Physics2D
                .OverlapCircleAll(transform.position, Width / 2f, _interactLayerMask)
                .FirstOrDefault(c => c && c.GetComponent<TokenConsumePlace>());
           
            return !candidate ? null : candidate.gameObject.GetComponent<TokenConsumePlace>();
        }
    }

    public enum ScaleType
    {
        Scene,
        Inventory
    }
}