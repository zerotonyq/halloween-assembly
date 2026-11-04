using App.Services.Graveyard.Entity;

namespace App.Services.Graveyard
{
    public interface IGraveyardService
    {
        void DigGrave(IGraveView grave);
    }
}