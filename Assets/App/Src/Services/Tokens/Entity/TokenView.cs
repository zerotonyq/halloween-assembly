using UnityEngine;
using UnityEngine.UI;

namespace App.Services.Tokens._Base
{
    public class TokenView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer partType;
        [SerializeField] private SpriteRenderer ghostType;

        public void Construct(Sprite partTypeSprite, Sprite ghostTypeSprite)
        {
            partType.sprite = partTypeSprite;
            ghostType.sprite = ghostTypeSprite;
        }
    }
}