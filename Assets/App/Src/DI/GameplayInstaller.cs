using App.Core.AssetLoader;
using App.Core.Pool;
using App.Core.SceneContainer;
using App.Services;
using App.Services.DayNightCycle;
using App.Services.Ghosts.Factory;
using App.Services.Ghosts.Parts;
using App.Services.Graveyard;
using App.Services.Input;
using App.Services.Input.Mouse;
using App.Services.Path;
using App.Services.Pause;
using App.Services.Souls;
using App.Services.Tokens.Factory;
using App.Services.Tokens.Storage;
using App.Services.UI.Hud;
using App.Services.Update;
using PrimeTween;
using UnityEngine;
using Zenject;

namespace App.DI
{
    public class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private SceneContainer sceneContainer;
        
        public override void InstallBindings()
        { 
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;
            DontDestroyOnLoad(this);
            Container.BindInterfacesAndSelfTo<ISceneContainer>().FromInstance(sceneContainer).AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerInputService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SoulService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<GhostFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<TokenFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<DayNightCycleService>().AsSingle();
            Container.BindInterfacesAndSelfTo<PauseService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<Startup>().AsSingle().NonLazy();
            Container.Bind<IAssetLoader>().To<AssetLoader>().AsTransient();
            Container.BindInterfacesAndSelfTo<GraveyardService>().AsSingle();
            Container.BindInterfacesAndSelfTo<HudService>().AsSingle();
            Container.BindInterfacesAndSelfTo<TokenStorage>().AsSingle();
            Container.BindInterfacesAndSelfTo<InputMouseService>().AsSingle();
            Container.BindInterfacesAndSelfTo<GhostPartFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<PathService>().AsSingle();
            Container.BindInterfacesAndSelfTo<CameraMouseInputService>().AsSingle();
            Container.BindInterfacesAndSelfTo<UpdateService>().AsSingle();
            Container.Bind(typeof(Pool<>)).AsSingle();
            Container.Bind(typeof(KeyedPool<,>)).AsSingle();
        }
    }
}