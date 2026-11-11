using App.Core.Features;

namespace App.Core.Entities
{
    public abstract class Entity<T> : IEntity, IActivatable, IResetable where T : IView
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

        public virtual void ToDefaults() => View.ToDefaults();
    }
}