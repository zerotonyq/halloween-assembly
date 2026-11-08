using System;
using System.Collections.Generic;
using UnityEngine;

namespace App.Common
{
    public class SpriteContainer : MonoBehaviour
    {
        [SerializeField] private List<SpritePartSettings> renderers = new();

        public void SetSortingLayer(int sortingLayerId)
        {
            foreach (var r in renderers)
                r.spriteRenderer.sortingLayerID = sortingLayerId;
        }

        public void SetSortingOrder(int sortingOrder)
        {
            foreach (var r in renderers)
                r.spriteRenderer.sortingOrder = r.sortingOrder + sortingOrder;
        }

        [ContextMenu("AssignSpriteRenderers")]
        public void AssignSpriteRenderers()
        {
            foreach (var spriteRenderer in GetComponentsInChildren<SpriteRenderer>())
            {
                renderers.Add(new SpritePartSettings
                {
                    spriteRenderer = spriteRenderer,
                    sortingOrder = spriteRenderer.sortingOrder
                });
            }
            
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        }
    }

    [Serializable]
    public class SpritePartSettings
    {
        public SpriteRenderer spriteRenderer;
        public int sortingOrder;
    }
}