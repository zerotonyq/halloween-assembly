using App.Common.Features.Views;
using App.Core.Features;
using UnityEngine;

namespace App.Services.Path.Features
{
    public class CreatePathFeatureHandler : IFeatureHandler
    {
        private readonly InteractionView _view;
        private readonly CreatePathFeature _createPathFeature;
        private readonly PathMovementFeatureHandler _pathMovement;

        public CreatePathFeatureHandler(
            InteractionView view,
            CreatePathFeature createPathFeature,
            PathMovementFeatureHandler pathMovement)
        {
            _view = view;
            _createPathFeature = createPathFeature;
            _pathMovement = pathMovement;
            _view.Dragged += _createPathFeature.UpdatePath;
            _view.StopDragged += OnStopDragged;
        }

        private void OnStopDragged()
        {
            _pathMovement.SetPath( _createPathFeature.FindPath(_view.transform.position));
        }
    }
}