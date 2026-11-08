using App.Services.Ghosts.Assembly.Views;
using App.Services.Tokens.Storage;
using UnityEngine;

namespace App.Common.SceneContainer
{
    public interface ISceneContainer
    {
        Transform GraveStartPoint { get; }
        TokenStorageView TokenStorageView { get; }
        GhostAssemblyView GhostAssemblyMahcine { get; }
    }
}