namespace App.Services.Pause
{
    public interface IPausableService
    {
        bool Paused { get; }

        void Pause();
        void Resume();
    }
}