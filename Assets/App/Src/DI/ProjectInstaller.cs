using PrimeTween;
using Zenject;

namespace App.DI
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;
        }
    }
}