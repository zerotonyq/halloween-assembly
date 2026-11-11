using App.Services.Ghosts.Assembly;
using App.Services.Path.Views;
using App.Services.Tokens.Storage;
using UnityEngine;

namespace App.Core.SceneContainer
{
    public class SceneContainer : MonoBehaviour, ISceneContainer
    {
        [field: SerializeField] public Transform GraveStartPoint { get; private set; }
        [field: SerializeField] public TokenStorageView TokenStorageView { get; private set; }
        [field: SerializeField] public GhostAssemblyView GhostAssemblyMahcine { get; private set; }
        [field: SerializeField] public PathRootView PathRoot { get; private set; }
    }
}