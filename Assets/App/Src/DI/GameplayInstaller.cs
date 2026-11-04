using App.Common.AssetLoader;
using App.Services;
using App.Services.DayNightCycle;
using App.Services.Ghosts.Assembly;
using App.Services.Pause;
using App.Services.Tokens;
using Zenject;

namespace App.DI
{
    public class GameplayInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            DontDestroyOnLoad(this);
            Container.BindInterfacesAndSelfTo<GhostAssemblyService>().AsSingle();
            Container.BindInterfacesAndSelfTo<TokenService>().AsSingle();
            Container.BindInterfacesAndSelfTo<DayNightCycleService>().AsSingle();
            Container.BindInterfacesAndSelfTo<PauseService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<Startup>().AsSingle().NonLazy();
            Container.Bind<IAssetLoader>().To<AssetLoader>().AsTransient();
        }
    }
}