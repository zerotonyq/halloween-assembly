using App.Services.Ghosts.Assembly;
using App.Services.Graph;
using App.Services.Path.Views;
using App.Services.Tokens.Storage;
using Unity.Cinemachine;
using UnityEngine;

namespace App.Core.SceneContainer
{
    public class SceneContainer : MonoBehaviour, ISceneContainer
    {
        [field: SerializeField] public Transform GraveStartPoint { get; private set; }
        [field: SerializeField] public TokenStorageView TokenStorageView { get; private set; }
        [field: SerializeField] public GhostAssemblyMachineView GhostAssemblyMachine { get; private set; }
        [field: SerializeField] public GraphView Graph { get; private set; }
        [field: SerializeField] public Transform CameraTarget { get; private set; }
        [field: SerializeField] public CinemachineCamera Camera { get; private set; }
    }
}