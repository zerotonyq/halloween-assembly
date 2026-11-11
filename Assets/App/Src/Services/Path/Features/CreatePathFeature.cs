using App.Services.Path.Views;

namespace App.Services.Path.Features
{
    public class CreatePathFeature
    {
        private PathMarkerView _end;

        public CreatePathFeature(PathMarkerView end) => _end = end;
    }
}