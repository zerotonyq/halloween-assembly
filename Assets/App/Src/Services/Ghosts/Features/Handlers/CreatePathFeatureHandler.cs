using App.Common.Features.Views;
using App.Core.Features;
using App.Services.Path.Features;

namespace App.Services.Ghosts.Features.Handlers
{
    public class CreatePathFeatureHandler : IFeatureHandler
    {
        private readonly InteractionView _view;
        private readonly CreatePathFeature _createPathFeature;

        public CreatePathFeatureHandler(
            InteractionView view,
            CreatePathFeature createPathFeature)
        {
            _view = view;
            _createPathFeature = createPathFeature;

            _createPathFeature.AssignParent(_view.transform);
            _view.Dragged += _createPathFeature.UpdatePath;
            _view.StopDragged += _createPathFeature.ResetPosition;
        }
    }
}