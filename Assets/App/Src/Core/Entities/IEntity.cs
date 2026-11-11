using App.Core.Features;

namespace App.Core.Entities
{
    public interface IEntity
    {
        FeatureContainer Features { get; }   
    }
}