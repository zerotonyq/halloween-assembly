using App.Common;
using App.Common.AssetLoader;
using App.Common.SceneContainer;
using App.Services;
using App.Services.DayNightCycle;
using App.Services.Ghosts.Assembly;
using App.Services.Graveyard;
using App.Services.Input;
using App.Services.Pause;
using App.Services.Souls;
using App.Services.Tokens;
using App.Services.UI.Hud;
using UnityEngine;
using Zenject;

namespace App.DI
{
    public class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private SceneContainer sceneContainer;
        
        public override void InstallBindings()
        {
            DontDestroyOnLoad(this);
            Container.BindInterfacesAndSelfTo<ISceneContainer>().FromInstance(sceneContainer).AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerInputService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SoulService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<GhostAssemblyService>().AsSingle();
            Container.BindInterfacesAndSelfTo<TokenService>().AsSingle();
            Container.BindInterfacesAndSelfTo<DayNightCycleService>().AsSingle();
            Container.BindInterfacesAndSelfTo<PauseService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<Startup>().AsSingle().NonLazy();
            Container.Bind<IAssetLoader>().To<AssetLoader>().AsTransient();
            Container.BindInterfacesAndSelfTo<GraveyardService>().AsSingle();
            Container.BindInterfacesAndSelfTo<HudService>().AsSingle();
        }
    }
}