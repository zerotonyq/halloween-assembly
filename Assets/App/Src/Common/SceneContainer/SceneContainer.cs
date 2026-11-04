using UnityEngine;

namespace App.Common.SceneContainer
{
    public class SceneContainer : MonoBehaviour, ISceneContainer
    {
        [field: SerializeField] public Transform GraveStartPoint { get; private set; }
    }
}