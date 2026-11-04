using DG.Tweening;
using UnityEngine;

namespace App.Services.Tokens.Entity
{
    public class TokenView : MonoBehaviour
    {
        [SerializeField] private Transform gfx;
        [SerializeField] private SpriteRenderer partType;
        [SerializeField] private SpriteRenderer ghostType;
        
        private Tween _floatTween;
        private Vector3 _startPosition;

        public void Construct(Sprite partTypeSprite, Sprite ghostTypeSprite, Vector2 position)
        {
            transform.position = position;
            partType.sprite = partTypeSprite;
            ghostType.sprite = ghostTypeSprite;
        }

        public void StartFloating()
        {
            StopFloating();

            _startPosition = gfx.localPosition;

            _floatTween = gfx
                .DOLocalMoveY(_startPosition.y + 0.5f, 1f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        public void StopFloating()
        {
            _floatTween?.Kill();
            _floatTween = null;

            if (gfx)
                gfx.localPosition = _startPosition;
        }

        private void OnDisable()
        {
            StopFloating();
        }
    }
}