using App.Services.Ghosts.Assembly;
using App.Services.Path.Views;
using App.Services.Tokens.Storage;
using UnityEngine;

namespace App.Core.SceneContainer
{
    public interface ISceneContainer
    {
        Transform GraveStartPoint { get; }
        TokenStorageView TokenStorageView { get; }
        GhostAssemblyView GhostAssemblyMahcine { get; }
        PathRootView PathRoot { get; }
    }
}