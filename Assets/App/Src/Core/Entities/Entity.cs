using App.Core.Features;
using App.Services.Update;

namespace App.Core.Entities
{
    public abstract class Entity<T> : IEntity, IActivatable, IResetable, IDependTickable where T : IView
    {
        public T View { get; }
        public FeatureContainer Features { get; }
        

        protected Entity(T view, FeatureContainer features = null)
        {
            View = view;
            
            if(features != null)
                Features = features;

            Features = new FeatureContainer();
        }

        public virtual void Activate() => View.Activate();

        public virtual void Deactivate() => View.Deactivate();

        public virtual void ToDefaults()
        {
            View.ToDefaults();
        }

        public void Tick() => Features.Tick();
    }
}