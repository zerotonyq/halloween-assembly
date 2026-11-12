using App.Services.DayNightCycle;
using App.Services.Ghosts.Assembly;
using App.Services.Ghosts.Factory;
using App.Services.Ghosts.Parts;
using App.Services.Graveyard;
using App.Services.Input.Mouse;
using App.Services.Path;
using App.Services.Tokens.Config;
using App.Services.Tokens.Storage;
using App.Services.UI.Hud;
using UnityEngine;
using Zenject;

namespace App.DI
{
    [CreateAssetMenu(fileName = "GameConfigInstaller", menuName = "DI/" + nameof(GameConfigInstaller))]
    public class GameConfigInstaller : ScriptableObjectInstaller
    {
        [SerializeField] private TokenServiceConfig tokenServiceConfig;
        [SerializeField] private DayNightCycleServiceConfig dayNightCycleServiceConfig;
        [SerializeField] private GraveyardServiceConfig graveyardServiceConfig;
        [SerializeField] private HudServiceConfig hudServiceConfig;
        [SerializeField] private TokenStorageConfig tokenStorageConfig;
        [SerializeField] private InputMouseServiceConfig inputMouseServiceConfig;
        [SerializeField] private GhostFactoryConfig ghostFactoryConfig;
        [SerializeField] private GhostPartFactoryConfig ghostPartFactoryConfig;
        [SerializeField] private PathServiceConfig pathServiceConfig;
        [SerializeField] private CameraMouseInputServiceConfig cameraMouseInputServiceConfig;
        public override void InstallBindings() 
            => Container.BindInstances(
                tokenServiceConfig, 
                dayNightCycleServiceConfig,
                graveyardServiceConfig,
                hudServiceConfig,
                tokenStorageConfig,
                inputMouseServiceConfig,
                ghostFactoryConfig,
                ghostPartFactoryConfig,
                pathServiceConfig,
                cameraMouseInputServiceConfig);
    }
}