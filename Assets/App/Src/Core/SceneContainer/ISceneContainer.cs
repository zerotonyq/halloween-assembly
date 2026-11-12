using App.Services.Ghosts.Assembly;
using App.Services.Path.Views;
using App.Services.Tokens.Storage;
using Unity.Cinemachine;
using UnityEngine;

namespace App.Core.SceneContainer
{
    public interface ISceneContainer
    {
        Transform GraveStartPoint { get; }
        TokenStorageView TokenStorageView { get; }
        GhostAssemblyMachineView GhostAssemblyMachine { get; }
        PathRootView PathRoot { get; }
        Transform CameraTarget { get; }
        CinemachineCamera Camera { get; }
    }
}