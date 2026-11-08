using App.Services.Ghosts.Assembly;

namespace App.Services.Ghosts.Entity
{
    public class Ghost
    {
        private readonly GhostView _view;

        public Ghost(GhostView view) => _view = view;

        public void Deactivate() => _view.Deactivate();

        public void Reset()
        {
            //implement
        }

        public void Activate() => _view.Activate();

        public void AddPart(GhostPartView part) => _view.AddPart(part);
    }
}